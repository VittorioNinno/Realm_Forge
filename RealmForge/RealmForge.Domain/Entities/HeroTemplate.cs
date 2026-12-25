using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A ready-made hero a player can start a character from: its rules choices in the portable form of
	///	RealmForge.Shared.Characters.HeroTemplates (Base content keys, no ids) and its texts in Italian and English. Seeded from
	///	the code; the admins can replace it, from the admin page only, and bring it back to the code's version.
	///	</summary>
	public class HeroTemplate
	{
		public Guid Id { get; set; } = Guid.NewGuid();

		//	"hero-2024-fighter": the code's hero it started from
		public string Key { get; set; } = string.Empty;
		public RulesetVersion Ruleset { get; set; }
		public int Position { get; set; }

		public string Rules { get; set; } = "{}";
		public string TextsIt { get; set; } = "{}";
		public string TextsEn { get; set; } = "{}";

		//	Changed by an admin (the code's version no longer replaces it)
		public bool Customized { get; set; }
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
		public string? UpdatedById { get; set; }
	}
}
