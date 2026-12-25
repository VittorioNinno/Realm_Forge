using RealmForge.Domain.Common;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A random table: a die expression and the results it can land on (Rows, the JSON of RandomTableRow: a range and
	///	the text in each language, which may hold dice to roll such as [[2d6]]). Base tables are written for RealmForge;
	///	Homebrew tables follow the rules of the other Homebrew (visibility, shares, collections, bin).
	///	</summary>
	public class RandomTable : GameEntity
	{
		//	The category of the table
		public RandomTableCategory Category { get; set; } = RandomTableCategory.Other;

		//	The dice rolled
		public string Dice { get; set; } = "1d20";

		//	The results (JSON of RandomTableRow)
		public string Rows { get; set; } = "[]";

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	Its translations (navigation)
		public ICollection<RandomTableTranslation> Translations { get; set; } = new List<RandomTableTranslation>();
	}

	///	<summary>Texts of a random table in one language (unique per table and language).</summary>
	public class RandomTableTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The random table it belongs to
		public Guid RandomTableId { get; set; }

		//	The random table it belongs to (navigation)
		public RandomTable RandomTable { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	Markdown: when the master uses it
		public string Description { get; set; } = string.Empty;
	}
}
