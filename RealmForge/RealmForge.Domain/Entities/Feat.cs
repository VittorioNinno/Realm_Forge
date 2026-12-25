using RealmForge.Domain.Common;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	Feat with category and structured prerequisites; names and descriptions are in <see cref="FeatTranslation"/>.
	///	</summary>
	public class Feat : GameEntity
	{
		//	Homebrew rule effects (JSON list of RealmForge.Shared.Characters.RuleEffect) the sheet applies; "[]" for Base content
		public string Effects { get; set; } = "[]";

		//	The category (origin, general, fighting style, epic boon)
		public FeatCategory Category { get; set; } = FeatCategory.General;

		//	Structured prerequisites (localized text is generated, see FeatPrerequisiteFormatter)
		public int? PrerequisiteMinimumLevel { get; set; }

		//	The abilities of which one must reach the minimum score
		public List<AbilityScore> PrerequisiteAbilities { get; set; } = new();

		//	The minimum score of those abilities
		public int? PrerequisiteMinimumScore { get; set; }

		//	A required class feature or training
		public FeatFeatureRequirement? PrerequisiteFeature { get; set; }

		//	Its translations (navigation)
		public ICollection<FeatTranslation> Translations { get; set; } = new List<FeatTranslation>();
	}

	///	<summary>
	///	Texts of a feat in one language (unique per feat and language).
	///	</summary>
	public class FeatTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The feat it belongs to
		public Guid FeatId { get; set; }

		//	The feat it belongs to (navigation)
		public Feat Feat { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	Free-text prerequisite that cannot be expressed in structured form (e.g. "Elf or Half-Elf")
		public string? PrerequisiteNote { get; set; }
	}
}