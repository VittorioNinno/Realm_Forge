namespace RealmForge.Shared.Campaigns;

///	<summary>
///	The kind of a Homebrew entry as a campaign shows it: an NPC is stored as a monster, but opens on its own page
///	("npcs/…") and goes by "npc".
///	</summary>
public static class CampaignKinds
{
	public static string Shown(string kind, string? link) =>
		kind == "monster" && link?.StartsWith("npcs/", StringComparison.Ordinal) == true ? "npc" : kind;
}
