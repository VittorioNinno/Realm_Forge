using RealmForge.Domain.Common;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	Character background. Mechanical data is structured; rich texts (tools, languages, equipment,
	///	the 2014 feature) are localized in BackgroundTranslation.
	///	</summary>
	public class Background : GameEntity
	{
		//	2024: the three abilities among which the background's score increases are distributed (empty for 2014)
		public List<AbilityScore> AbilityOptions { get; set; } = new();

		//	Skill proficiencies granted by the background
		public List<Skill> SkillProficiencies { get; set; } = new();

		//	2024: Origin feat granted by the background (null for 2014 backgrounds)
		public Guid? OriginFeatId { get; set; }

		//	The origin feat (navigation)
		public Feat? OriginFeat { get; set; }

		//	Gold pieces the character can take instead of the equipment list (option B, e.g. 50 for 2024 backgrounds);
		//	null when the background offers only its equipment list
		public int? EquipmentGoldAlternative { get; set; }

		//	Its translations (navigation)
		public ICollection<BackgroundTranslation> Translations { get; set; } = new List<BackgroundTranslation>();
	}

	///	<summary>
	///	Texts of a background in one language (unique per background and language).
	///	</summary>
	public class BackgroundTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The background it belongs to
		public Guid BackgroundId { get; set; }

		//	The background it belongs to (navigation)
		public Background Background { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;

		//	Free texts (they may contain choices, e.g. "One kind of gaming set")
		public string? ToolProficiencies { get; set; }

		//	Languages
		public string? Languages { get; set; }

		//	Equipment
		public string? Equipment { get; set; }

		//	Variant of the origin feat, e.g. "Cleric spell list" for Magic Initiate
		public string? OriginFeatNote { get; set; }

		//	2014: background feature (e.g. "Shelter of the Faithful")
		public string? FeatureName { get; set; }

		//	The text of the 2014 feature (Markdown)
		public string? FeatureDescription { get; set; }

		//	Suggested characteristics: an introduction and the four tables (entry N = die roll N+1)
		public string? CharacteristicsIntro { get; set; }

		//	The suggested personality traits
		public List<string> PersonalityTraits { get; set; } = new();

		//	The suggested ideals
		public List<string> Ideals { get; set; } = new();

		//	The suggested bonds
		public List<string> Bonds { get; set; } = new();

		//	The suggested flaws
		public List<string> Flaws { get; set; } = new();
	}
}
