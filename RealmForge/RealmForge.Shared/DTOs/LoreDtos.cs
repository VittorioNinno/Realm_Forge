namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A Lorebinder document in a list: personal (CampaignId null) or of a campaign. Version is the time of its last
	///	save (Unix milliseconds): a save names the version it started from, so that two editors never overwrite each other.
	///	</summary>
	public record LoreBookDto(
		Guid Id,
		string Title,
		Guid? CampaignId,
		string? CampaignName,
		bool Shared,
		bool CanEdit,
		int Length,
		DateTimeOffset UpdatedAt,
		long Version);

	///	<summary>
	///	A Lorebinder document with its content (the editor's JSON).
	///	</summary>
	public record LoreBookContentDto(
		Guid Id,
		string Title,
		Guid? CampaignId,
		string? CampaignName,
		bool Shared,
		bool CanEdit,
		DateTimeOffset UpdatedAt,
		long Version,
		string Content);

	///	<summary>
	///	A new document: personal, or of a campaign (who runs its table).
	///	</summary>
	public record CreateLoreBookDto(string? Title, string? Content, Guid? CampaignId);

	///	<summary>
	///	A save of the editor: the content and the version it was loaded at (refused with 409 when someone saved after).
	///	</summary>
	public record SaveLoreBookDto(string? Content, long BaseVersion);

	///	<summary>
	///	The title and, for a campaign's document, whether the players read it.
	///	</summary>
	public record LoreBookSettingsDto(string? Title, bool? Shared);

	///	<summary>
	///	The answer to a save: the new version.
	///	</summary>
	public record LoreBookSavedDto(long Version, DateTimeOffset UpdatedAt);
}
