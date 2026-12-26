using RealmForge.Shared.Campaigns;

namespace RealmForge.Shared.DTOs
{
	///	<summary>A line or a veil of the table, without the name of who added it.</summary>
	public record SafetyEntryDto(Guid Id, SafetyKind Kind, string Text);

	///	<summary>The lines and veils of a campaign, and when the X-card was last touched.</summary>
	public record CampaignSafetyDto(List<SafetyEntryDto> Entries, DateTimeOffset? XCardAt);

	///	<summary>A line or a veil as it is added.</summary>
	public class AddSafetyEntryDto
	{
		//	A line or a veil
		public SafetyKind Kind { get; set; } = SafetyKind.Line;

		//	What it is about
		public string Text { get; set; } = string.Empty;
	}
}
