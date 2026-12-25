using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace RealmForge.Shared.Text
{
	///	<summary>
	///	A rules term that can be linked: its glossary entry, the label and summary shown in the tooltip, and its forms.
	///	Forms are case-insensitive; "=Term" matches only with that exact case, "~regex" is a regular expression.
	///	</summary>
	public record GlossaryTerm(Guid Id, string Name, string Label, string Summary, IReadOnlyList<string> Aliases);

	///	<summary>
	///	Links the rules terms of one edition and language in rendered HTML: the first occurrence of each term becomes
	///	a link to its glossary entry, with the data of the tooltip. Text inside links, code, headings and italics is left alone, except an italic spell name, which links to the spell.
	///	</summary>
	public sealed class GlossaryLinker
	{
		//	The CSS class of a link to a glossary entry
		public const string CssClass = "rf-term";

		private const int CacheLimit = 400;

		//	Elements whose text is never linked
		private static readonly HashSet<string> SkippedElements = new(StringComparer.OrdinalIgnoreCase) { "a", "code", "pre", "em", "h1", "h2", "h3", "h4", "h5", "h6" };

		private static readonly Regex HtmlParts = new(@"(<[^>]*>)", RegexOptions.Compiled);
		private static readonly Regex TagName = new(@"^<(/?)([a-zA-Z0-9]+)", RegexOptions.Compiled);
		private static readonly Regex Apostrophes = new("['’]", RegexOptions.Compiled);

		private readonly Regex? _terms;
		private readonly GlossaryTerm[] _termOfGroup = Array.Empty<GlossaryTerm>();
		private readonly int[] _groupNumbers = Array.Empty<int>();
		private readonly Dictionary<string, string> _cache = new();

		//	Spell names (case-insensitive): an italic text that is exactly a spell name links to the spell
		private readonly Dictionary<string, Guid> _spells = new(StringComparer.OrdinalIgnoreCase);

		//	A linker for these terms and, optionally, these spell names.
		public GlossaryLinker(IEnumerable<GlossaryTerm> terms, IEnumerable<(string Name, Guid Id)>? spells = null)
		{
			foreach (var (name, id) in spells ?? Enumerable.Empty<(string, Guid)>())
			{
				if (!string.IsNullOrWhiteSpace(name))
				{
					_spells.TryAdd(SpellKey(name), id);
				}
			}

			//	Longer forms first, so "azione bonus" wins over a shorter form that starts at the same point
			var forms = terms
				.SelectMany(t => t.Aliases.Where(a => !string.IsNullOrWhiteSpace(a)).Select(a => (Term: t, Alias: a.Trim())))
				.OrderByDescending(f => f.Alias.TrimStart('=', '~').Length)
				.ToList();

			if (forms.Count == 0)
			{
				return;
			}

			_termOfGroup = forms.Select(f => f.Term).ToArray();
			var alternatives = string.Join("|", forms.Select((f, i) => $"(?<t{i}>{ToPattern(f.Alias)})"));

			//	Whole words only (letters, digits and underscore around the term are not allowed)
			_terms = new Regex($@"(?<![\p{{L}}\p{{N}}_])(?:{alternatives})(?![\p{{L}}\p{{N}}_])",
				RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

			_groupNumbers = Enumerable.Range(0, forms.Count).Select(i => _terms.GroupNumberFromName($"t{i}")).ToArray();
		}

		//	The same linker with the spells that a campaign's Homebrew replaces leading to the Homebrew (base id → its id)
		private GlossaryLinker(GlossaryLinker source, IReadOnlyDictionary<Guid, Guid> redirects)
		{
			_terms = source._terms;
			_termOfGroup = source._termOfGroup;
			_groupNumbers = source._groupNumbers;
			foreach (var (key, id) in source._spells)
			{
				_spells[key] = redirects.TryGetValue(id, out var to) ? to : id;
			}
		}

		///	<summary>
		///	The same linker with entries moved elsewhere (a Homebrew copy replacing a Base entry); itself when there
		///	is nothing to redirect.
		///	</summary>
		public GlossaryLinker WithRedirects(IReadOnlyDictionary<Guid, Guid>? redirects) =>
			redirects is { Count: > 0 } ? new GlossaryLinker(this, redirects) : this;

		//	Whether there is anything to link
		public bool HasTerms => _terms is not null || _spells.Count > 0;

		//	The CSS class of a link to a spell
		public const string SpellCssClass = "rf-spell-link";

		private static string SpellKey(string name) => Apostrophes.Replace(name.Trim(), "'");

		///	<summary>
		///	Returns the HTML with the terms linked; the entry <paramref name="exclude"/> (the one being shown) is never linked.
		///	</summary>
		public string Link(string html, Guid? exclude = null)
		{
			if (!HasTerms || string.IsNullOrEmpty(html))
			{
				return html;
			}

			var cacheKey = $"{exclude}|{html}";
			if (_cache.TryGetValue(cacheKey, out var cached))
			{
				return cached;
			}

			var linked = new HashSet<Guid>();
			if (exclude is { } excluded)
			{
				linked.Add(excluded);
			}

			var result = new StringBuilder(html.Length + 256);
			var skipDepth = 0;

			var parts = HtmlParts.Split(html).Where(p => p.Length > 0).ToArray();
			for (var i = 0; i < parts.Length; i++)
			{
				var part = parts[i];

				//	<em>Spell Name</em> → the spell, once per text
				if (skipDepth == 0 && _spells.Count > 0 && part.Equals("<em>", StringComparison.OrdinalIgnoreCase) && i + 2 < parts.Length
					&& parts[i + 2].Equals("</em>", StringComparison.OrdinalIgnoreCase) && parts[i + 1][0] != '<'
					&& _spells.TryGetValue(SpellKey(WebUtility.HtmlDecode(parts[i + 1])), out var spellId) && linked.Add(spellId))
				{
					result.Append($"<em><a class=\"{SpellCssClass}\" href=\"spells?id={spellId}\">{parts[i + 1]}</a></em>");
					i += 2;
					continue;
				}

				if (part[0] == '<')
				{
					var tag = TagName.Match(part);
					if (tag.Success && SkippedElements.Contains(tag.Groups[2].Value) && !part.EndsWith("/>", StringComparison.Ordinal))
					{
						skipDepth = tag.Groups[1].Value == "/" ? Math.Max(0, skipDepth - 1) : skipDepth + 1;
					}

					result.Append(part);
					continue;
				}

				result.Append(skipDepth > 0 || _terms is null ? part : _terms.Replace(part, match => Replace(match, linked)));
			}

			if (_cache.Count >= CacheLimit)
			{
				_cache.Clear();
			}

			var text = result.ToString();
			_cache[cacheKey] = text;
			return text;
		}

		private string Replace(Match match, HashSet<Guid> linked)
		{
			GlossaryTerm? term = null;
			for (var i = 0; i < _groupNumbers.Length; i++)
			{
				if (match.Groups[_groupNumbers[i]].Success)
				{
					term = _termOfGroup[i];
					break;
				}
			}

			//	Only the first occurrence of each term, so the text does not turn into a sea of links
			if (term is null || !linked.Add(term.Id))
			{
				return match.Value;
			}

			return $"<a class=\"{CssClass}\" href=\"rules?id={term.Id}\" data-term-name=\"{WebUtility.HtmlEncode(term.Name)}\" " +
				$"data-term-label=\"{WebUtility.HtmlEncode(term.Label)}\" data-term-tip=\"{WebUtility.HtmlEncode(term.Summary)}\">{match.Value}</a>";
		}

		private static string ToPattern(string alias)
		{
			if (alias.StartsWith('~'))
			{
				return $"(?:{alias[1..]})";
			}

			var exactCase = alias.StartsWith('=');
			var text = exactCase ? alias[1..] : alias;

			//	Spaces match any run of white space, straight and typographic apostrophes are interchangeable
			var pattern = Regex.Escape(text).Replace(@"\ ", @"\s+");
			pattern = Apostrophes.Replace(pattern, "['’]");

			return exactCase ? $"(?-i:{pattern})" : pattern;
		}
	}
}
