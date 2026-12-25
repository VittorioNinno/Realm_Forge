using System.Text;
using System.Text.RegularExpressions;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Campaigns
{
	///	<summary>
	///	"Nella puntata precedente…": a short narration to read at the start of a session, from the recap of the one before,
	///	in the voice of a series. The language model running in the browser writes it when it is there (the client's model);
	///	without it the rules pick the key moments of the recap and frame them with an opening and a closing line.
	///	</summary>
	public static partial class PreviouslyNarrator
	{
		//	Words that mark a moment worth telling (the rules prefer sentences that hold them)
		private static readonly string[] Strong =
		[
			"scopr", "trov", "combatt", "sconfitt", "uccis", "mort", "fugg", "tradi", "salv", "rapit", "segret", "attacc", "drago", "tesoro", "patto", "maledi",
			"discover", "found", "fought", "defeat", "kill", "dead", "died", "fled", "betray", "saved", "kidnap", "secret", "attack", "dragon", "treasure", "pact", "curse"
		];

		private static readonly string[] OpeningsIt =
		[
			"Nella puntata precedente di {c}…",
			"Nell'episodio precedente di {c}…",
			"Dove eravamo rimasti, in {c}…"
		];

		private static readonly string[] OpeningsEn =
		[
			"Previously, in {c}…",
			"Last time, in {c}…",
			"In the previous episode of {c}…"
		];

		private static readonly string[] ClosingsIt =
		[
			"Ma la strada è ancora lunga, e qualcuno li sta osservando.",
			"E ora, la storia continua.",
			"Nessuno di loro sa cosa li aspetta oltre la prossima porta.",
			"Il destino ha appena cominciato a tirare i suoi dadi."
		];

		private static readonly string[] ClosingsEn =
		[
			"But the road is still long, and someone is watching them.",
			"And now, the story continues.",
			"None of them knows what waits beyond the next door.",
			"Fate has only just begun to roll its dice."
		];

		///	<summary>The narration from the rules: an opening, up to five moments of the recap, a closing line.</summary>
		public static string Compose(string campaign, string recap, LanguageCode lang, Random? random = null)
		{
			random ??= Random.Shared;
			var it = lang == LanguageCode.It;
			var name = string.IsNullOrWhiteSpace(campaign) ? (it ? "questa campagna" : "this campaign") : campaign.Trim();
			var moments = Moments(recap);
			var text = new StringBuilder();
			text.Append(Pick(it ? OpeningsIt : OpeningsEn, random).Replace("{c}", name));
			foreach (var moment in moments)
			{
				text.Append(' ').Append(moment);
			}
			text.Append(' ').Append(Pick(it ? ClosingsIt : ClosingsEn, random));
			return text.ToString();
		}

		///	<summary>The key moments of a recap: the first sentence of each paragraph or bullet, the strongest first kept, in order.</summary>
		public static List<string> Moments(string recap, int max = 5)
		{
			var plain = Markdown().Replace(recap ?? string.Empty, m => m.Groups[1].Value + (m.Groups[3].Success ? m.Groups[3].Value : " "));
			var blocks = plain.Split('\n').Select(b => Spaces().Replace(b, " ").Trim()).Where(b => b.Length > 3).ToList();
			var sentences = blocks.Select(b => Sentence().Match(b) is { Success: true } m ? m.Value.Trim() : b)
				.Select(s => s.Length > 220 ? s[..217].TrimEnd() + "…" : s)
				.Select(s => s.EndsWith('.') || s.EndsWith('!') || s.EndsWith('?') || s.EndsWith('…') ? s : s + ".")
				.Distinct()
				.ToList();
			if (sentences.Count <= max)
			{
				return sentences;
			}
			var keep = sentences.Select((s, i) => (s, i, score: Strong.Count(w => s.Contains(w, StringComparison.OrdinalIgnoreCase))))
				.OrderByDescending(x => x.score).ThenBy(x => x.i).Take(max).OrderBy(x => x.i).Select(x => x.s).ToList();
			return keep;
		}

		///	<summary>What the language model reads: the rules of the narration and the recap.</summary>
		public static List<(string Role, string Content)> Messages(string campaign, string recap, LanguageCode lang)
		{
			var it = lang == LanguageCode.It;
			var system = it
				? $"Sei il narratore di una serie fantasy. Scrivi il riassunto «Nella puntata precedente…» della campagna «{campaign}», da leggere ad alta voce all'inizio della sessione. Regole: rispondi in italiano; tra 60 e 120 parole; comincia con «Nella puntata precedente di {campaign}…»; racconta al presente, con tono epico e ritmo da trailer; usa solo i fatti del resoconto, non inventare nomi né eventi; chiudi con una frase di suspense. Solo il testo, senza titoli né elenchi."
				: $"You are the narrator of a fantasy series. Write the \"Previously…\" recap of the campaign \"{campaign}\", to be read aloud at the start of the session. Rules: answer in English; between 60 and 120 words; begin with \"Previously, in {campaign}…\"; tell it in the present tense, with an epic tone and the rhythm of a trailer; use only the facts of the recap, never invent names or events; end with a line of suspense. Only the text, no titles or lists.";
			var cut = recap.Length > 3500 ? recap[..3500] : recap;
			return
			[
				("system", system),
				("user", (it ? "Resoconto della sessione precedente:\n" : "Recap of the previous session:\n") + cut)
			];
		}

		private static string Pick(string[] options, Random random) => options[random.Next(options.Length)];

		//	Markdown marks, links and headings: only the words stay
		[GeneratedRegex(@"(^|\n)\s*(#{1,6}|[-*+]|\d+\.)\s+|\*\*|__|[*_`>]|!\[[^\]]*\]\([^)]*\)|\[([^\]]*)\]\([^)]*\)")]
		private static partial Regex Markdown();

		[GeneratedRegex(@"[ \t\r]+")]
		private static partial Regex Spaces();

		[GeneratedRegex(@"^.+?[.!?…](?=\s|$)")]
		private static partial Regex Sentence();
	}
}
