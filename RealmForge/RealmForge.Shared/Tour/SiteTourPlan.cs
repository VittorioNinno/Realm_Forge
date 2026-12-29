namespace RealmForge.Shared.Tour
{
	///	<summary>Who a step of the site tour is for.</summary>
	public enum SiteTourAudience
	{
		///	<summary>Everybody: visitors and signed-in users.</summary>
		Everyone,
		///	<summary>Pages and tools that need an account: skipped for a visitor.</summary>
		SignedIn,
		///	<summary>A short note with a sign-in hint, shown in place of the account-only steps.</summary>
		Visitor
	}

	///	<summary>
	///	One step of the site tour: the page it is shown on (the address without the site base), the element it lights up
	///	(CSS selectors, "a || b" for alternatives), what the page opens for it (comma-separated actions) and who sees it.
	///	</summary>
	public sealed record SiteTourStep(string Key, string Page, string Selector, string? Action, SiteTourAudience Audience, bool NeedsWrapped = false);

	///	<summary>The route of the site tour: which steps a visitor and a signed-in user walk, in order. Texts live in the client.</summary>
	public static class SiteTourPlan
	{
		//	The page of the campaigns
		public const string CampaignsPage = "campaigns";

		///	<summary>Opens the side menu (a bar on phones) and, for the groups, unfolds them.</summary>
		private const string Menu = "menu-open";
		private const string MenuTools = "menu-open,tools-open";
		private const string MenuCompendium = "menu-open,compendium-open";

		//	Every step of the tour, in order
		public static readonly IReadOnlyList<SiteTourStep> All =
		[
			//	Stage of the route: home and the main navigation
			new("welcome", "", "[data-test=home-intro]", null, SiteTourAudience.Everyone),
			new("menu", "", ".rf-sidebar", Menu, SiteTourAudience.Everyone),
			new("pins", "", "[data-test=pin-page]", null, SiteTourAudience.Everyone),
			new("language", "", "[data-test=lang-select]", null, SiteTourAudience.Everyone),
			new("search", "search", "[data-test=search-input]", null, SiteTourAudience.Everyone),
			new("search-recent", "search", "[data-test=search-recent]", null, SiteTourAudience.Everyone),

			//	Stage of the route: the 3D dice
			new("dice-nav", "dice", "[data-test=nav-tools]", MenuTools, SiteTourAudience.Everyone),
			new("dice-roll", "dice", "[data-test=roll-form]", null, SiteTourAudience.Everyone),
			new("dice-sets", "account", "[data-test=account-dice3d] || [data-test=guest-account]", "tab-device", SiteTourAudience.SignedIn),

			//	Stage of the route: the compendium
			new("compendium", "species", "[data-test=nav-compendium]", MenuCompendium, SiteTourAudience.Everyone),
			new("spells", "spells", "[data-test=spell-filters]", null, SiteTourAudience.Everyone),
			new("classes", "classes", "[data-test=class-filters]", null, SiteTourAudience.Everyone),
			new("monsters", "monsters", "[data-test=monster-filters]", null, SiteTourAudience.Everyone),
			new("npcs", "npcs", "[data-test=npc-filters] || [data-test=npc-page-title]", null, SiteTourAudience.Everyone),
			new("rules", "rules", "[data-test=rules-filters]", null, SiteTourAudience.Everyone),
			new("tables", "tables", "[data-test=tables-filter] || [data-test=table-add] || h1", null, SiteTourAudience.Everyone),

			//	Stage of the route: Homebrew and collections
			new("homebrew", "homebrew", ".rf-hb-actions", null, SiteTourAudience.SignedIn),
			new("collections", "homebrew", "[data-test=homebrew-collections] || [data-test=homebrew-empty]", null, SiteTourAudience.SignedIn),
			new("modules", "modules", "[data-test=module-add] || h1", null, SiteTourAudience.SignedIn),
			new("trash", "trash", "[data-test=trash-bulk] || [data-test=trash-empty] || [data-test=trash-list] || h1", null, SiteTourAudience.SignedIn),
			new("homebrew-visitor", "", "[data-test=nav-homebrew]", Menu, SiteTourAudience.Visitor),

			//	Stage of the route: characters
			new("characters", "characters", "[data-test=new-character]", null, SiteTourAudience.SignedIn),
			new("wizard", "characters/new", "[data-test=wizard-edition]", "wizard-top", SiteTourAudience.SignedIn),
			new("wizard-heroes", "characters/new", "[data-test=wizard-heroes] || [data-test=wizard-edition]", "wizard-top", SiteTourAudience.SignedIn),
			new("wizard-import", "characters/new", "[data-test=wizard-import]", "wizard-top", SiteTourAudience.SignedIn),
			new("wizard-assistant", "characters/new", "[data-test=wizard-step-title]", null, SiteTourAudience.SignedIn),
			new("sheet", "characters", "[data-test=characters-grid] || [data-test=characters-empty] || [data-test=new-character]", null, SiteTourAudience.SignedIn),
			new("characters-visitor", "", "[data-test=nav-characters]", Menu, SiteTourAudience.Visitor),

			//	Stage of the route: account, trophies and Wrapped
			new("trophies", "account", "[data-test=account-achievements] || [data-test=guest-account]", "tab-achievements", SiteTourAudience.SignedIn),
			new("offline", "account", "[data-test=account-summary] .rf-account-card || [data-test=guest-account]", "tab-profile", SiteTourAudience.SignedIn),
			new("wrapped", "account", "[data-test=wrapped-archive] || [data-test=guest-account]", "tab-profile", SiteTourAudience.SignedIn, NeedsWrapped: true),
			new("account-visitor", "account", "[data-test=auth-email] || input[type=email]", null, SiteTourAudience.Visitor),

			//	Stage of the route: campaigns and the virtual tabletop (the tutorial campaign has its own guide)
			new("campaigns", CampaignsPage, "[data-test=tutorial-offer] || [data-test=campaign-card-tutorial] || [data-test=tutorial-show] || [data-test=campaigns-grid] || [data-test=campaigns-empty] || [data-test=campaign-new]", null, SiteTourAudience.SignedIn),
			new("campaigns-visitor", "", "[data-test=nav-campaigns]", Menu, SiteTourAudience.Visitor)
		];

		///	<summary>The steps one person walks: a visitor loses the account-only ones and gets the sign-in notes instead.</summary>
		///	<param name="wrappedAvailable">The year's Wrapped is out in the app (the step on it is left out otherwise).</param>
		public static List<SiteTourStep> For(bool signedIn, bool wrappedAvailable = true) => All
			.Where(s => s.Audience == SiteTourAudience.Everyone
				|| (signedIn ? s.Audience == SiteTourAudience.SignedIn : s.Audience == SiteTourAudience.Visitor))
			.Where(s => !s.NeedsWrapped || wrappedAvailable)
			.ToList();

		///	<summary>The pages the tour passes through, in order and without repeats (the route the guide navigates).</summary>
		public static List<string> Pages(bool signedIn, bool wrappedAvailable = true)
		{
			var pages = new List<string>();
			foreach (var step in For(signedIn, wrappedAvailable))
			{
				if (pages.Count == 0 || pages[^1] != step.Page)
				{
					pages.Add(step.Page);
				}
			}
			return pages;
		}
	}
}
