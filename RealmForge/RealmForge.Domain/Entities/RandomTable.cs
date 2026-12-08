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
		public RandomTableCategory Category { get; set; } = RandomTableCategory.Other;
		public string Dice { get; set; } = "1d20";
		public string Rows { get; set; } = "[]";
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

		public ICollection<RandomTableTranslation> Translations { get; set; } = new List<RandomTableTranslation>();
	}

	public class RandomTableTranslation : ITranslation
	{
		public Guid Id { get; set; } = Guid.NewGuid();

		public Guid RandomTableId { get; set; }
		public RandomTable RandomTable { get; set; } = null!;

		public LanguageCode Language { get; set; }

		public string Name { get; set; } = string.Empty;

		//	Markdown: when the master uses it
		public string Description { get; set; } = string.Empty;
	}
}
