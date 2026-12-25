using RealmForge.Shared.Tour;
using Xunit;

namespace RealmForge.Tests;

public class SiteTourPlanTests
{
	[Fact]
	public void Keys_AreUniqueAndNamed()
	{
		Assert.Equal(SiteTourPlan.All.Count, SiteTourPlan.All.Select(s => s.Key).Distinct().Count());
		Assert.All(SiteTourPlan.All, s =>
		{
			Assert.False(string.IsNullOrWhiteSpace(s.Key));
			Assert.False(string.IsNullOrWhiteSpace(s.Selector));
		});
	}

	[Fact]
	public void Visitor_NeverSeesAccountOnlySteps()
	{
		var steps = SiteTourPlan.For(signedIn: false);
		Assert.DoesNotContain(steps, s => s.Audience == SiteTourAudience.SignedIn);
		Assert.Contains(steps, s => s.Key == "search");
		Assert.Contains(steps, s => s.Key == "dice-roll");
		Assert.Contains(steps, s => s.Key == "spells");
		Assert.Contains(steps, s => s.Key == "account-visitor");
	}

	[Fact]
	public void SignedIn_NeverSeesVisitorNotes()
	{
		var steps = SiteTourPlan.For(signedIn: true);
		Assert.DoesNotContain(steps, s => s.Audience == SiteTourAudience.Visitor);
		Assert.Contains(steps, s => s.Key == "dice-sets");
		Assert.Contains(steps, s => s.Key == "wizard-import");
		Assert.Contains(steps, s => s.Key == "trophies");
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void Tour_StartsAtTheHomeAndEndsInTheCampaignsArea(bool signedIn)
	{
		var steps = SiteTourPlan.For(signedIn);
		Assert.Equal("welcome", steps[0].Key);
		Assert.Equal("", steps[0].Page);
		var last = steps[^1];
		Assert.StartsWith("campaigns", last.Key);
		//	A visitor's last note stays on the page it is on (the menu entry is lit), a signed-in user's is the campaigns page
		Assert.Equal(signedIn ? SiteTourPlan.CampaignsPage : "", last.Page);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void Sections_FollowTheAnnouncedOrder(bool signedIn)
	{
		var keys = SiteTourPlan.For(signedIn).Select(s => s.Key).ToList();
		var order = new[] { "welcome", "search", "dice-nav", "compendium", "monsters", "rules" };
		var at = order.Select(k => keys.IndexOf(k)).ToList();
		Assert.DoesNotContain(-1, at);
		Assert.Equal(at.OrderBy(i => i), at);
		Assert.True(keys.IndexOf("dice-nav") < keys.IndexOf("compendium"));
		Assert.True(keys.IndexOf("rules") < keys.FindIndex(k => k.StartsWith("campaigns")));
	}

	[Fact]
	public void SignedIn_HomebrewCharactersAndAccountComeInOrder()
	{
		var keys = SiteTourPlan.For(signedIn: true).Select(s => s.Key).ToList();
		var order = new[] { "tables", "homebrew", "collections", "modules", "trash", "characters", "wizard", "wizard-heroes", "wizard-import", "wizard-assistant", "sheet", "trophies", "offline", "campaigns" };
		var at = order.Select(k => keys.IndexOf(k)).ToList();
		Assert.DoesNotContain(-1, at);
		Assert.Equal(at.OrderBy(i => i), at);
	}

	[Fact]
	public void Wrapped_OnlyWhenTheAppShowsIt()
	{
		Assert.DoesNotContain(SiteTourPlan.For(signedIn: true, wrappedAvailable: false), s => s.Key == "wrapped");
		Assert.Contains(SiteTourPlan.For(signedIn: true, wrappedAvailable: true), s => s.Key == "wrapped");
		Assert.DoesNotContain(SiteTourPlan.For(signedIn: false, wrappedAvailable: true), s => s.Key == "wrapped");
	}

	[Fact]
	public void Pages_ListEachVisitInOrderWithoutRepeatsInARow()
	{
		var pages = SiteTourPlan.Pages(signedIn: true);
		for (var i = 1; i < pages.Count; i++)
		{
			Assert.NotEqual(pages[i - 1], pages[i]);
		}
		Assert.Equal("", pages[0]);
		Assert.Equal(SiteTourPlan.CampaignsPage, pages[^1]);
	}

	[Fact]
	public void Actions_AreKnown()
	{
		var known = new[] { "menu-open", "menu-close", "tools-open", "compendium-open", "wizard-top" };
		foreach (var step in SiteTourPlan.All.Where(s => s.Action is not null))
		{
			Assert.All(step.Action!.Split(','), a => Assert.Contains(a, known));
		}
	}
}
