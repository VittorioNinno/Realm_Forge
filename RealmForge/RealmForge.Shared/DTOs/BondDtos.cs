using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.DTOs
{
	///	<summary>One end of a bond: a character or a faction of the campaign (with its id) or an NPC written by name.</summary>
	public record BondEndDto(string Kind, Guid? Id, string Name);

	///	<summary>
	///	A bond between two people of the campaign: its ends, its kind, a note, whether it is secret, and whether the reader can
	///	change it.
	///	</summary>
	public record BondDto(Guid Id, BondEndDto From, BondEndDto To, BondKind Kind, string Note, bool Secret, bool CanEdit);

	///	<summary>The bonds the user may see, and the people that can be tied (the characters, and the factions for the masters).</summary>
	public record CampaignBondsDto(List<BondDto> Bonds, List<BondEndDto> People, List<Guid> MyCharacters, bool RunsTheTable);

	///	<summary>A bond as it is created or changed: its two ends, its kind, its note and whether it is secret.</summary>
	public class SaveBondDto
	{
		//	Where the bond starts
		public BondEndDto From { get; set; } = new("character", null, string.Empty);

		//	Where it ends
		public BondEndDto To { get; set; } = new("npc", null, string.Empty);

		//	What ties them
		public BondKind Kind { get; set; } = BondKind.Ally;

		//	A note on the bond
		public string Note { get; set; } = string.Empty;

		//	Whether only the masters see it
		public bool Secret { get; set; }
	}
}
