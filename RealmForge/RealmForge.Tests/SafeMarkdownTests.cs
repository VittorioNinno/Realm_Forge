using RealmForge.Client.Services;

namespace RealmForge.Tests;

///	<summary>Tests of the Markdown written by the people of the site: no script runs, the ordinary formatting stays.</summary>
public class SafeMarkdownTests
{
	///	<summary>Checks that no markup or address that runs script comes out.</summary>
	[Theory]
	[InlineData("<img src=\"x\" onerror=\"alert(1)\">")]
	[InlineData("<script>alert(1)</script>")]
	[InlineData("![a](x){onerror=alert(1)}")]
	[InlineData("**b**{onmouseover=alert(1)}")]
	[InlineData("# Title {onclick=alert(1)}")]
	[InlineData("[a](javascript:alert(1))")]
	[InlineData("[a](JaVaScRiPt:alert(1))")]
	[InlineData("[a](java&#10;script:alert(1))")]
	[InlineData("[a](&#1;javascript:alert(1))")]
	[InlineData("[a][r]\n\n[r]: javascript:alert(1)")]
	[InlineData("<javascript:alert(1)>")]
	[InlineData("[a](data:text/html,<b>x</b>)")]
	public void Nothing_runs_script(string markdown)
	{
		foreach (var html in new[] { SafeMarkdown.ToHtml(markdown), SafeMarkdown.ToSizedHtml(markdown, "vaultimg") })
		{
			Assert.DoesNotMatch("(?i)<script|<[^>]* on[a-z]+=|(href|src)=\"[^\"]*(script|data):", html);
		}
	}

	///	<summary>Checks that links, pictures, tables and lists are shown as before.</summary>
	[Fact]
	public void Ordinary_formatting_stays()
	{
		Assert.Contains("href=\"https://example.org/a?b=1\"", SafeMarkdown.ToHtml("[a](https://example.org/a?b=1)"));
		Assert.Contains("href=\"rules?id=1\"", SafeMarkdown.ToHtml("[a](rules?id=1)"));
		Assert.Contains("href=\"/feats\"", SafeMarkdown.ToHtml("[a](/feats)"));
		Assert.Contains("href=\"#top\"", SafeMarkdown.ToHtml("[a](#top)"));
		Assert.Contains("href=\"mailto:a@example.org\"", SafeMarkdown.ToHtml("<a@example.org>"));
		Assert.Contains("<table>", SafeMarkdown.ToHtml("| a | b |\n|---|---|\n| 1 | 2 |"));
		Assert.Contains("<strong>b</strong>", SafeMarkdown.ToHtml("**b**"));
	}

	///	<summary>Checks that a picture of a vault keeps its address and its width, and nothing else.</summary>
	[Fact]
	public void A_sized_picture_keeps_only_its_width()
	{
		var html = SafeMarkdown.ToSizedHtml("![m](<vaultimg:img/a b.png>){width=300 onerror=x}", "vaultimg");
		Assert.Contains("src=\"vaultimg:img/a%20b.png\"", html);
		Assert.Contains("width=\"300\"", html);
		Assert.DoesNotContain("onerror", html);
	}
}
