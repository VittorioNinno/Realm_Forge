using RealmForge.Domain.Common;
using RealmForge.Shared.Enums;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	A Homebrew rule module: house rules written as data (an extra ability like Fortuna, a resource, bonuses,
	///	training, defences), applied to the characters that choose it and to the characters of the campaigns that
	///	share it. Effects is the JSON of the RuleEffect list (RealmForge.Shared.Characters). Modules hold for both
	///	editions; Ruleset is the one it was written for.
	///	</summary>
	public class RuleModule : GameEntity
	{
		//	The rule effects (JSON of RuleEffect)
		public string Effects { get; set; } = "[]";

		//	When it last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

		//	Its translations (navigation)
		public ICollection<RuleModuleTranslation> Translations { get; set; } = new List<RuleModuleTranslation>();
	}

	///	<summary>Texts of a rule module in one language (unique per module and language).</summary>
	public class RuleModuleTranslation : ITranslation
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The rule module it belongs to
		public Guid RuleModuleId { get; set; }

		//	The rule module it belongs to (navigation)
		public RuleModule RuleModule { get; set; } = null!;

		//	The language of these texts
		public LanguageCode Language { get; set; }

		//	The name
		public string Name { get; set; } = string.Empty;

		//	Markdown: what the module is for and how the table uses it
		public string Description { get; set; } = string.Empty;
	}
}
