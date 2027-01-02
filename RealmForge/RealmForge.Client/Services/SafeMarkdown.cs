using Markdig;
using Markdig.Extensions.GenericAttributes;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Markdown written by the people of the site as HTML that runs no script: raw HTML is shown as text, attributes in
	///	braces are not read, and links and pictures lead only to pages, files of the site and e-mail addresses.
	///	</summary>
	public static class SafeMarkdown
	{
		//	The addresses a link or a picture can have, besides the relative ones
		private static readonly HashSet<string> Schemes = new(StringComparer.OrdinalIgnoreCase) { "http", "https", "mailto", "tel" };

		//	Tables, lists, emphasis and the rest of the GitHub-flavoured syntax
		private static readonly MarkdownPipeline Pipeline = Build(sized: false);

		//	The same, with the width of a picture in braces
		private static readonly MarkdownPipeline SizedPipeline = Build(sized: true);

		private static MarkdownPipeline Build(bool sized)
		{
			var builder = new MarkdownPipelineBuilder().UseAdvancedExtensions().DisableHtml();
			if (!sized)
			{
				builder.Extensions.RemoveAll(e => e is GenericAttributesExtension);
			}
			return builder.Build();
		}

		///	<summary>Markdown as safe HTML.</summary>
		public static string ToHtml(string markdown) => Render(markdown, Pipeline, null);

		///	<summary>
		///	Markdown as safe HTML, where a picture can have a width ({width=300}) and an address with one more scheme, for
		///	the caller to replace.
		///	</summary>
		public static string ToSizedHtml(string markdown, string pictureScheme) => Render(markdown, SizedPipeline, pictureScheme);

		private static string Render(string markdown, MarkdownPipeline pipeline, string? pictureScheme)
		{
			var document = Markdown.Parse(markdown, pipeline);
			foreach (var item in document.Descendants())
			{
				if (pipeline == SizedPipeline && item.TryGetAttributes() is { } attributes)
				{
					attributes.Properties?.RemoveAll(p => p.Key != "width" || !int.TryParse(p.Value, out _));
				}
				switch (item)
				{
					case LinkInline link when !IsSafe(link.Url, link.IsImage ? pictureScheme : null):
						link.Url = "#";
						break;
					case AutolinkInline auto when !auto.IsEmail && !IsSafe(auto.Url, null):
						auto.Url = "#";
						break;
				}
			}
			return document.ToHtml(pipeline);
		}

		///	<summary>
		///	Whether an address is relative or has one of the schemes allowed. Spaces and control characters are left out
		///	first, as browsers do when they read it.
		///	</summary>
		public static bool IsSafe(string? url, string? extraScheme = null)
		{
			var address = new string((url ?? string.Empty).Where(c => c > ' ' && !char.IsControl(c)).ToArray());
			var end = address.IndexOfAny([':', '/', '?', '#']);
			if (end < 0 || address[end] != ':')
			{
				return true;
			}
			var scheme = address[..end];
			return Schemes.Contains(scheme) || string.Equals(scheme, extraScheme, StringComparison.OrdinalIgnoreCase);
		}
	}
}
