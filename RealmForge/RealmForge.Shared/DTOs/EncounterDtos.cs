using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	An encounter as the campaign lists it: name, status, round, monsters and their XP, whether the players see it, its map,
	///	and for the masters the party size it is balanced for and its difficulty.
	///	</summary>
	public record EncounterSummaryDto(
		Guid Id,
		string Name,
		EncounterStatus Status,
		int Round,
		int Monsters,
		int MonsterXp,
		bool Shown,
		DateTimeOffset UpdatedAt,

		//	The map it is fought on; how many characters it is balanced for and its rating (masters only, see EncounterBudget)
		Guid? MapId = null,
		string? MapName = null,
		int Characters = 0,
		int? Rating = null,
		RulesetVersion? Ruleset = null);

	///	<summary>
	///	A character of the campaign, for the party of an encounter.
	///	</summary>
	public record EncounterPartyMemberDto(Guid CharacterId, string Name, int Level, string OwnerName);

	///	<summary>
	///	An encounter. For the players (CanManage false) the hidden combatants are left out, the notes are empty and the
	///	monsters show Health instead of hit points and armor class. Version grows at every save: a save with an older
	///	version answers 409 (someone else changed it meanwhile).
	///	</summary>
	public record EncounterDto(
		Guid Id,
		Guid CampaignId,
		string Name,
		string Notes,
		EncounterStatus Status,
		int Round,
		Guid? CurrentId,
		bool Shown,
		List<EncounterCombatant> Combatants,
		List<Guid> PartyIds,
		List<EncounterPartyMemberDto> Characters,
		bool CanManage,
		RulesetVersion? Ruleset,
		int Version,
		DateTimeOffset UpdatedAt,
		Guid? MapId = null);

	///	<summary>
	///	An encounter as it is created or changed by the masters: name, notes, status, round and the other settings of the fight.
	///	</summary>
	public class SaveEncounterDto
	{
		//	The name of the encounter
		public string Name { get; set; } = string.Empty;

		//	The notes of the masters (Markdown)
		public string? Notes { get; set; }

		//	Planned, under way or over
		public EncounterStatus Status { get; set; } = EncounterStatus.Planned;

		//	The round, 0 before the first
		public int Round { get; set; }

		//	The combatant whose turn it is
		public Guid? CurrentId { get; set; }

		//	Whether the players see it
		public bool Shown { get; set; }

		//	The combatants
		public List<EncounterCombatant> Combatants { get; set; } = new();

		//	The characters the difficulty is computed for
		public List<Guid> PartyIds { get; set; } = new();

		//	Version the client started from (null: overwrite)
		public int? Version { get; set; }

		//	The map it is fought on (a map of the campaign)
		public Guid? MapId { get; set; }
	}
}
