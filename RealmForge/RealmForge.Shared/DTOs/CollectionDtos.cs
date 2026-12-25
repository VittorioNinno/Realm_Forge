using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A collection of the author's Homebrew: its link code and the entries in it.
	///	</summary>
	public record ContentCollectionSummaryDto(Guid Id, string Name, string Description, string Code, List<Guid> EntityIds, DateTimeOffset UpdatedAt);

	///	<summary>A collection as it is created or changed: its name, description and the entries it holds.</summary>
	public class SaveContentCollectionDto
	{
		//	The name of the collection
		public string Name { get; set; } = string.Empty;

		//	The description
		public string Description { get; set; } = string.Empty;

		//	The Homebrew entries in it
		public List<Guid> EntityIds { get; set; } = new();
	}

	///	<summary>
	///	A collection as its link shows it, with the entries the reader can open
	///	</summary>
	public record ContentCollectionDto(Guid Id, string Name, string Description, string Code, string Author, bool IsMine, List<ContentCollectionEntryDto> Entries);

	///	<summary>An entry of a collection as it is listed: its id, kind, name, link and edition.</summary>
	public record ContentCollectionEntryDto(Guid Id, string Kind, string Name, string Link, RulesetVersion Ruleset);

	///	<summary>
	///	A collection switched on in a campaign: how many entries, who did it, whether the reader can switch it off
	///	</summary>
	public record CampaignCollectionDto(Guid Id, string Name, int Count, string EnabledBy, bool CanRemove, bool ReplacesBase = false, bool CanReplace = false);

	///	<summary>Whether the entries of a collection take the place of the Base entries with the same name in the campaign.</summary>
	public record CollectionReplaceDto(bool ReplacesBase);

	///	<summary>The link code of a collection switched on in a campaign.</summary>
	public class EnableCollectionDto
	{
		//	The code of the collection
		public string Code { get; set; } = string.Empty;
	}

	///	<summary>
	///	Switched on: the entries added, those left out (another edition, already there by another way do not count), and their status
	///	</summary>
	public record CampaignCollectionAddedDto(Guid Id, string Name, int Added, int Skipped, CampaignContentStatus Status);
}

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	The entry of the other edition that corresponds to one (2014 ↔ 2024)
	///	</summary>
	public record ContentEquivalentDto(string Kind, Guid Id, string Name, string Link, RulesetVersion Ruleset);
}
