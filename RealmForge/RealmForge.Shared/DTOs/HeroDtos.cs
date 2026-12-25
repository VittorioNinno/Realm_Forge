using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>A ready-made hero for the wizard: its portable rules choices and its texts in the reader's language.</summary>
	public record HeroDto(Guid Id, string Key, RulesetVersion Ruleset, int Position, string Rules, HeroTexts Texts);

	///	<summary>A ready-made hero for the admins: both languages, and whether an admin changed it.</summary>
	public record AdminHeroDto(Guid Id, string Key, RulesetVersion Ruleset, int Position, string Rules, HeroTexts It, HeroTexts En,
		bool Customized, DateTimeOffset UpdatedAt, string? UpdatedBy);

	///	<summary>
	///	A change of a ready-made hero by an admin: new rules (portable, from one of the admin's characters) or the same ones,
	///	the texts of both languages, and the hero's current name typed again to confirm.
	///	</summary>
	public class SaveHeroDto
	{
		public string? Rules { get; set; }
		public HeroTexts It { get; set; } = new();
		public HeroTexts En { get; set; } = new();
		public string Confirm { get; set; } = string.Empty;
	}

	///	<summary>Whether a ready-made hero still makes a valid character with the compendium of today.</summary>
	public record HeroCheckDto(Guid Id, string Key, bool Valid, List<string> Problems);
}
