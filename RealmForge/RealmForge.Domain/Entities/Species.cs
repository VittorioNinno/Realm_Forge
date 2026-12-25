using RealmForge.Domain.Common;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	Species (2014 race or 2024 species) with speed, size and creature type, its base traits and its subspecies.
	///	</summary>
	public class Species : GameEntity
	{
		//	Homebrew rule effects (JSON list of RealmForge.Shared.Characters.RuleEffect) the sheet applies; "[]" for Base content
		public string Effects { get; set; } = "[]";

		//	Language-invariant numerical and mechanical data
		public int BaseSpeedInFeet { get; set; } = 30;

		//	The creature type
		public CreatureType CreatureType { get; set; } = CreatureType.Humanoid;

		//	The sizes a character of the species may be
		public List<CreatureSize> AllowedSizes { get; set; } = new() { CreatureSize.Medium };

		//	Collection of localized texts for this species
		public ICollection<SpeciesTranslation> Translations { get; set; } = new List<SpeciesTranslation>();

		//	Associated base traits and lineages / subspecies
		public ICollection<Trait> Traits { get; set; } = new List<Trait>();

		//	Its subspecies (navigation)
		public ICollection<Subspecies> Subspecies { get; set; } = new List<Subspecies>();
	}

	///	<summary>
	///	Texts of a species in one language (unique per species and language).
	///	</summary>
	public class SpeciesTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The species it belongs to
		public Guid SpeciesId { get; set; }

		//	The species it belongs to (navigation)
		public Species Species { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	Localized fields
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string Description { get; set; } = string.Empty;
	}
}