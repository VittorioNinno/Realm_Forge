using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A rule module in the list: name, a short description, what it adds (the kinds of its effects).
	///	</summary>
	public record RuleModuleResponseDto(
		Guid Id,
		string Name,
		string ShortDescription,
		RulesetVersion Ruleset,
		List<RuleEffectKind> EffectKinds,
		bool CanEdit,
		ContentVisibility Visibility,
		string? Author);

	///	<summary>
	///	A rule module with its effects and both translations (for the editor).
	///	</summary>
	public record RuleModuleDetailDto(
		Guid Id,
		string Name,
		string Description,
		RulesetVersion Ruleset,
		List<RuleEffect> Effects,
		List<RuleModuleTranslationDto> Translations,
		bool CanEdit,
		ContentVisibility Visibility,
		string? Author);

	///	<summary>The texts of a rule module in one language.</summary>
	public class RuleModuleTranslationDto
	{
		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;
	}

	///	<summary>A rule module as it is created or changed: edition, visibility, effects and texts.</summary>
	public class SaveRuleModuleDto
	{
		//	The edition of the module
		public RulesetVersion Ruleset { get; set; } = RulesetVersion.Dnd5e_2024;

		//	Who can see the module
		public ContentVisibility Visibility { get; set; } = ContentVisibility.Private;

		//	The rule effects it adds
		public List<RuleEffect> Effects { get; set; } = new();

		//	The texts of the module, one per language
		public List<RuleModuleTranslationDto> Translations { get; set; } = new();
	}
}
