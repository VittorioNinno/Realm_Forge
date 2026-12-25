using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Markdig;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	The notes of an Obsidian vault as HTML: the properties at the top (front matter), [[links]] to other notes (with
	///	#heading and |alias), embedded notes and pictures (![[...]]), #tags, callouts (&gt; [!note]), relative Markdown links
	///	and pictures. Raw HTML in a note is shown as text, and no link runs script. Links to notes come out as #vault:path
	///	(#vault-missing:name when no note has that name) and tags as #tag:name, for the page to follow.
	///	</summary>
	public static partial class VaultMarkdown
	{
		private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().DisableHtml().Build();

		private static readonly HashSet<string> PictureExtensions = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".avif", ".bmp" };

		///	<summary>Whether a path is a picture.</summary>
		public static bool IsPicture(string path) => PictureExtensions.Contains(Path.GetExtension(path));

		///	<summary>What a note needs to be shown: the notes it embeds and the pictures it shows.</summary>
		public sealed record Rendered(string Html, List<(string Key, string Value)> Properties, List<string> Pictures, List<string> Embeds);

		///	<summary>Finds the files of the vault by the names the notes use, as Obsidian does (the nearest match).</summary>
		public sealed class Resolver
		{
			private readonly Dictionary<string, string> byName = new(StringComparer.OrdinalIgnoreCase);
			private readonly Dictionary<string, string> byPath = new(StringComparer.OrdinalIgnoreCase);

			public Resolver(IEnumerable<string> paths)
			{
				foreach (var path in paths.OrderBy(p => p.Count(c => c == '/')).ThenBy(p => p, StringComparer.OrdinalIgnoreCase))
				{
					var withoutMd = path.EndsWith(".md", StringComparison.OrdinalIgnoreCase) ? path[..^3] : path;
					byPath.TryAdd(path, path);
					byPath.TryAdd(withoutMd, path);
					byName.TryAdd(Path.GetFileName(path), path);
					byName.TryAdd(Path.GetFileName(withoutMd), path);
				}
			}

			///	<summary>The file a link means ("Strahd", "NPC/Strahd", "map.png"), or null.</summary>
			public string? Find(string name)
			{
				var target = WebUtility.UrlDecode(name.Trim()).TrimStart('/');
				if (target.Length == 0)
				{
					return null;
				}
				return byPath.TryGetValue(target, out var path) ? path
					: byName.TryGetValue(target, out path) ? path
					: byName.TryGetValue(Path.GetFileName(target), out path) ? path : null;
			}
		}

		///	<summary>The note as HTML. Pictures and embedded notes not given yet are left as placeholders to fill.</summary>
		public static Rendered Render(string text, Resolver files, Func<string, string?> picture, Func<string, string?> embedded, int depth = 0)
		{
			var (properties, body) = FrontMatter(text.Replace("\r", string.Empty));
			var pictures = new List<string>();
			var embeds = new List<string>();
			var prepared = Prepare(body, files, pictures, embeds);
			var html = Markdown.ToHtml(prepared, Pipeline);
			html = Callouts(html);
			html = Hrefs(html, files);
			html = Pictures().Replace(html, m =>
			{
				var path = WebUtility.HtmlDecode(WebUtility.UrlDecode(m.Groups["path"].Value));
				var resolved = files.Find(path) ?? path;
				if (!pictures.Contains(resolved))
				{
					pictures.Add(resolved);
				}
				var url = picture(resolved);
				return url is null
					? $"<img class=\"rf-vault-img loading\" data-vault-img=\"{WebUtility.HtmlEncode(resolved)}\" alt=\"{m.Groups["alt"].Value}\"{m.Groups["rest"].Value}"
					: $"<img class=\"rf-vault-img\" src=\"{url}\" alt=\"{m.Groups["alt"].Value}\"{m.Groups["rest"].Value}";
			});
			//	Embedded notes, one level deep inside an embedded note at most
			html = EmbedMark().Replace(html, m =>
			{
				var index = int.Parse(m.Groups[1].Value);
				var path = embeds[index];
				var inner = depth < 2 ? embedded(path) : null;
				var title = WebUtility.HtmlEncode(Path.GetFileNameWithoutExtension(path));
				if (inner is null)
				{
					return $"<div class=\"rf-vault-embed loading\"><a href=\"#vault:{Uri.EscapeDataString(path)}\">{title}</a></div>";
				}
				var rendered = Render(inner, files, picture, embedded, depth + 1);
				pictures.AddRange(rendered.Pictures.Except(pictures));
				return $"<div class=\"rf-vault-embed\"><a class=\"rf-vault-embed-title\" href=\"#vault:{Uri.EscapeDataString(path)}\">{title}</a>{rendered.Html}</div>";
			});
			return new Rendered(html, properties, pictures, embeds);
		}

		//	The properties of the note (YAML between --- at the top), as simple pairs
		private static (List<(string, string)>, string) FrontMatter(string text)
		{
			var properties = new List<(string, string)>();
			if (!text.StartsWith("---\n"))
			{
				return (properties, text);
			}
			var end = text.IndexOf("\n---", 4, StringComparison.Ordinal);
			if (end < 0)
			{
				return (properties, text);
			}
			string? key = null;
			var values = new List<string>();
			void Flush()
			{
				if (key is not null)
				{
					properties.Add((key, string.Join(", ", values.Where(v => v.Length > 0))));
				}
				values.Clear();
			}
			foreach (var line in text[4..end].Split('\n'))
			{
				if (line.TrimStart().StartsWith("- ") && key is not null)
				{
					values.Add(line.Trim()[2..].Trim().Trim('"', '\''));
				}
				else if (line.IndexOf(':') is > 0 and var colon && !char.IsWhiteSpace(line[0]))
				{
					Flush();
					key = line[..colon].Trim();
					var value = line[(colon + 1)..].Trim().Trim('[', ']');
					values.AddRange(value.Split(',').Select(v => v.Trim().Trim('"', '\'')));
				}
			}
			Flush();
			var rest = text[(end + 4)..];
			return (properties, rest.StartsWith('\n') ? rest[1..] : rest);
		}

		//	The Obsidian syntax turned into plain Markdown, outside code
		private static string Prepare(string body, Resolver files, List<string> pictures, List<string> embeds)
		{
			var output = new StringBuilder();
			var inFence = false;
			foreach (var line in body.Split('\n'))
			{
				var trimmed = line.TrimStart();
				if (trimmed.StartsWith("```") || trimmed.StartsWith("~~~"))
				{
					inFence = !inFence;
					output.Append(line).Append('\n');
					continue;
				}
				output.Append(inFence ? line : PrepareLine(line, files, embeds)).Append('\n');
			}
			return output.ToString();
		}

		private static string PrepareLine(string line, Resolver files, List<string> embeds)
		{
			//	Inline code stays as it is: the line is cut around it
			var parts = InlineCode().Split(line);
			var codes = InlineCode().Matches(line);
			var sb = new StringBuilder();
			for (var i = 0; i < parts.Length; i++)
			{
				sb.Append(PrepareText(parts[i], files, embeds));
				if (i < codes.Count)
				{
					sb.Append(codes[i].Value);
				}
			}
			return sb.ToString();
		}

		private static string PrepareText(string text, Resolver files, List<string> embeds)
		{
			//	![[picture.png|300]] and ![[Note]]
			text = Embed().Replace(text, m =>
			{
				var target = m.Groups["target"].Value.Split('#')[0];
				var path = files.Find(target);
				if (IsPicture(target) || (path is not null && IsPicture(path)))
				{
					var size = m.Groups["alias"].Value;
					return $"![{Path.GetFileNameWithoutExtension(target)}](<vaultimg:{path ?? target}>){(int.TryParse(size, out var width) ? $"{{width={width}}}" : string.Empty)}";
				}
				if (path is null)
				{
					return $"[{m.Groups["target"].Value}](<#vault-missing:{target}>)";
				}
				embeds.Add(path);
				return $"\n\nRFEMBED{embeds.Count - 1}\n\n";
			});
			//	[[Note#Heading|Alias]]
			text = WikiLink().Replace(text, m =>
			{
				var target = m.Groups["target"].Value;
				var name = target.Split('#')[0];
				var heading = target.Contains('#') ? target[(target.IndexOf('#') + 1)..] : null;
				var shown = m.Groups["alias"].Success && m.Groups["alias"].Value.Length > 0 ? m.Groups["alias"].Value : target.Replace("#", " › ");
				if (name.Length == 0 && heading is not null)
				{
					return $"[{Escape(shown)}](<#vault-heading:{heading}>)";
				}
				var path = files.Find(name);
				return path is null
					? $"[{Escape(shown)}](<#vault-missing:{name}>)"
					: $"[{Escape(shown)}](<#vault:{path}{(heading is null ? string.Empty : "#" + heading)}>)";
			});
			//	#tags (not headings, not inside links already made)
			text = Tag().Replace(text, m => $"{m.Groups["pre"].Value}[#{m.Groups["tag"].Value}](<#tag:{m.Groups["tag"].Value}>)");
			return text;
		}

		private static string Escape(string text) => text.Replace("[", "\\[").Replace("]", "\\]");

		//	> [!note] Title: a callout with its kind and title
		private static string Callouts(string html) => Callout().Replace(html, m =>
		{
			var kind = m.Groups["kind"].Value.ToLowerInvariant();
			var title = m.Groups["title"].Value.Trim();
			var head = $"<blockquote class=\"rf-callout\" data-callout=\"{WebUtility.HtmlEncode(kind)}\"><div class=\"rf-callout-title\">{(title.Length > 0 ? title : char.ToUpperInvariant(kind[0]) + kind[1..])}</div>";
			return m.Groups["end"].Value == "</p>" ? head : head + "<p>";
		});

		//	Links: to notes by a relative Markdown link, out of the site in a new tab, never to script
		private static string Hrefs(string html, Resolver files) => Href().Replace(html, m =>
		{
			var href = WebUtility.HtmlDecode(m.Groups["href"].Value);
			if (href.StartsWith('#'))
			{
				return m.Value;
			}
			if (href.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || href.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || href.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
			{
				return $"<a href=\"{m.Groups["href"].Value}\" target=\"_blank\" rel=\"noopener noreferrer\"";
			}
			if (!href.Contains(':') && files.Find(href.Split('#')[0]) is { } path)
			{
				return $"<a href=\"#vault:{Uri.EscapeDataString(path)}\"";
			}
			return "<a href=\"#\"";
		});

		[GeneratedRegex(@"`[^`]*`")]
		private static partial Regex InlineCode();

		[GeneratedRegex(@"!\[\[(?<target>[^\]\|]+?)(?:\|(?<alias>[^\]]*))?\]\]")]
		private static partial Regex Embed();

		[GeneratedRegex(@"(?<!!)\[\[(?<target>[^\]\|]+?)(?:\|(?<alias>[^\]]*))?\]\]")]
		private static partial Regex WikiLink();

		[GeneratedRegex(@"(?<pre>^|[\s(])#(?<tag>[\p{L}_][\p{L}\p{N}_/\-]*)")]
		private static partial Regex Tag();

		[GeneratedRegex(@"<blockquote>\s*<p>\[!(?<kind>[A-Za-z]+)\][+-]?[ ]?(?<title>[^\n<]*)(?<end>\n|</p>)")]
		private static partial Regex Callout();

		[GeneratedRegex(@"<a href=""(?<href>[^""]*)""")]
		private static partial Regex Href();

		//	Pictures of the vault: ![[...]] ones and those of relative Markdown paths (not the ones on the web)
		[GeneratedRegex(@"<img src=""(?!https?:|data:)(?:vaultimg:)?(?<path>[^""]*)"" alt=""(?<alt>[^""]*)""(?<rest>[^>]*>)")]
		private static partial Regex Pictures();

		[GeneratedRegex(@"<p>RFEMBED(\d+)</p>")]
		private static partial Regex EmbedMark();
	}
}
