using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.DTOs
{
	///	<summary>One end of a bond: a character or a faction of the campaign (with its id) or an NPC written by name.</summary>
	public record BondEndDto(string Kind, Guid? Id, string Name);

	public record BondDto(Guid Id, BondEndDto From, BondEndDto To, BondKind Kind, string Note, bool Secret, bool CanEdit);

	///	<summary>The bonds the user may see, and the people that can be tied (the characters, and the factions for the masters).</summary>
	public record CampaignBondsDto(List<BondDto> Bonds, List<BondEndDto> People, List<Guid> MyCharacters, bool RunsTheTable);

	public class SaveBondDto
	{
		public BondEndDto From { get; set; } = new("character", null, string.Empty);
		public BondEndDto To { get; set; } = new("npc", null, string.Empty);
		public BondKind Kind { get; set; } = BondKind.Ally;
		public string Note { get; set; } = string.Empty;
		public bool Secret { get; set; }
	}
}
