using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the Wild Shape of a druid's sheet.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Wild Shape", in the reader's language.</summary>
		public static string WildShapeTitle(LanguageCode lang) => T(lang, "Forma Selvatica", "Wild Shape");

		///	<summary>The forms the druid can take now, in the reader's language.</summary>
		public static string WildShapeLimits(string challenge, bool fly, bool swim, int hours, LanguageCode lang) => T(lang,
			$"Bestie fino a GS {challenge}{(fly ? null : swim ? ", che non volano" : ", che non volano né nuotano")}. Dura {(hours == 1 ? "1 ora" : $"{hours} ore")}.",
			$"Beasts up to CR {challenge}{(fly ? null : swim ? ", without a flying speed" : ", without a flying or swimming speed")}. It lasts {(hours == 1 ? "1 hour" : $"{hours} hours")}.");

		///	<summary>How many uses are left, in the reader's language.</summary>
		public static string WildShapeUses(int left, int max, LanguageCode lang) => T(lang, $"Usi: {left} su {max}", $"Uses: {left} of {max}");

		///	<summary>The text "Transform", in the reader's language.</summary>
		public static string WildShapeChoose(LanguageCode lang) => T(lang, "Scegli una bestia", "Choose a beast");

		///	<summary>The placeholder of the search of a beast, in the reader's language.</summary>
		public static string WildShapeSearch(LanguageCode lang) => T(lang, "Cerca una bestia", "Search a beast");

		///	<summary>The beasts past the limits, in the reader's language.</summary>
		public static string WildShapeAll(LanguageCode lang) => T(lang, "Mostra anche quelle oltre i limiti (se il master è d'accordo)", "Show the ones past the limits too (if the master agrees)");

		///	<summary>No beast found, in the reader's language.</summary>
		public static string WildShapeNone(LanguageCode lang) => T(lang, "Nessuna bestia trovata.", "No beast found.");

		///	<summary>The button that takes the form, in the reader's language.</summary>
		public static string WildShapeTake(string beast, LanguageCode lang) => T(lang, $"Trasformati: {beast}", $"Transform: {beast}");

		///	<summary>The form flies or swims too early for the druid, in the reader's language.</summary>
		public static string WildShapeTooEarly(bool fly, LanguageCode lang) => fly
			? T(lang, "Questa forma vola: si può prendere dall'8° livello da druido.", "This form flies: it can be taken from druid level 8.")
			: T(lang, "Questa forma nuota: si può prendere dal 4° livello da druido.", "This form swims: it can be taken from druid level 4.");

		///	<summary>No uses left, in the reader's language.</summary>
		public static string WildShapeSpent(LanguageCode lang) => T(lang, "Non hai più usi: tornano con il riposo.", "No uses left: they come back with a rest.");

		///	<summary>What the form does to the hit points, in the reader's language.</summary>
		public static string WildShapeHitPoints(RulesetVersion ruleset, LanguageCode lang) => ruleset == RulesetVersion.Dnd5e_2024
			? T(lang, "I tuoi punti ferita restano; la forma ti ha dato punti ferita temporanei.", "Your hit points stay; the form gave you temporary hit points.")
			: T(lang, "I punti ferita della bestia sono i temporanei: quando finiscono torni te stesso e il danno in più passa a te.",
				"The beast's hit points are the temporary ones: when they run out you are yourself again and the damage left passes to you.");

		///	<summary>What the druid keeps and cannot do in the form, in the reader's language.</summary>
		public static string WildShapeKeeps(LanguageCode lang) => T(lang,
			"Restano tuoi Intelligenza, Saggezza, Carisma e le competenze. In questa forma non lanci incantesimi, ma mantieni la concentrazione.",
			"Intelligence, Wisdom, Charisma and your proficiencies stay yours. In this form you cast no spells, but you keep concentrating.");

		///	<summary>The button that ends the form, in the reader's language.</summary>
		public static string WildShapeLeave(LanguageCode lang) => T(lang, "Torna alla tua forma", "Return to your form");

		///	<summary>The form ended on its own, in the reader's language.</summary>
		public static string WildShapeEnded(string beast, LanguageCode lang) => T(lang, $"La forma di {beast} è finita: sei di nuovo te stesso.", $"The form of {beast} is over: you are yourself again.");

		///	<summary>The line under an attack of the form, in the reader's language.</summary>
		public static string WildShapeAttack(LanguageCode lang) => T(lang, "attacco della forma", "attack of the form");

		///	<summary>The full statblock, in the reader's language.</summary>
		public static string WildShapeStatblock(LanguageCode lang) => T(lang, "Scheda completa della bestia", "The beast's full statblock");
	}
}
