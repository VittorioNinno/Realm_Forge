using System.Text.RegularExpressions;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	A Markdown text made fit to be read aloud: headings, emphasis, links, pictures and mentions turned into their plain
	///	words, so that the narrator does not spell out the marks.
	///	</summary>
	public static partial class NarrationText
	{
		//	The longest text read at a time
		public const int MaxLength = 20000;

		[GeneratedRegex(@"!\[[^\]]*\]\([^)]*\)")]
		private static partial Regex Image();

		[GeneratedRegex(@"\[([^\]]+)\]\([^)]*\)")]
		private static partial Regex Link();

		[GeneratedRegex(@"@\[([^\]]+)\]\([^)]*\)")]
		private static partial Regex Mention();

		[GeneratedRegex(@"(^|\n)\s{0,3}(#{1,6}|>|[-*+]|\d+\.)\s+")]
		private static partial Regex LineMark();

		[GeneratedRegex(@"[*_~`]+")]
		private static partial Regex Emphasis();

		///	<summary>The text without its Markdown, its paragraphs kept apart.</summary>
		public static string Of(string? markdown)
		{
			var text = markdown ?? string.Empty;
			text = Image().Replace(text, string.Empty);
			text = Mention().Replace(text, "$1");
			text = Link().Replace(text, "$1");
			text = LineMark().Replace(text, "$1");
			text = Emphasis().Replace(text, string.Empty);
			text = Regex.Replace(text, @"<[^>]+>", string.Empty);
			text = Regex.Replace(text, @"[ \t]+", " ");
			text = Regex.Replace(text, @"\n{3,}", "\n\n").Trim();
			return text.Length <= MaxLength ? text : text[..MaxLength];
		}
	}
}
