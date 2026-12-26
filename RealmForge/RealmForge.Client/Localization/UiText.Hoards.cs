using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the treasures rolled for a challenge band.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Treasure by challenge", in the reader's language.</summary>
		public static string HoardTitle(LanguageCode lang) => T(lang, "Tesoro per grado di sfida", "Treasure by challenge");

		///	<summary>The text "Roll what the creatures carry or guard, then put it in the chest.", in the reader's language.</summary>
		public static string HoardSub(LanguageCode lang) => T(lang, "Tira ciò che le creature portano o custodiscono, poi mettilo nel forziere.", "Roll what the creatures carry or guard, then put it in the chest.");

		///	<summary>The name of a challenge band, in the reader's language.</summary>
		public static string HoardBand(TreasureBand band, LanguageCode lang) => band switch
		{
			TreasureBand.Mid => T(lang, "GS 5–10", "CR 5–10"),
			TreasureBand.High => T(lang, "GS 11–16", "CR 11–16"),
			TreasureBand.Epic => T(lang, "GS 17+", "CR 17+"),
			_ => T(lang, "GS 0–4", "CR 0–4")
		};

		///	<summary>The text "Hoard of a lair", in the reader's language.</summary>
		public static string HoardKindHoard(LanguageCode lang) => T(lang, "Tesoro di una tana", "Hoard of a lair");

		///	<summary>The text "What a creature carries", in the reader's language.</summary>
		public static string HoardKindIndividual(LanguageCode lang) => T(lang, "Ciò che porta una creatura", "What a creature carries");

		///	<summary>The text "Roll", in the reader's language.</summary>
		public static string HoardRoll(LanguageCode lang) => T(lang, "Tira", "Roll");

		///	<summary>The text "Roll again", in the reader's language.</summary>
		public static string HoardReroll(LanguageCode lang) => T(lang, "Tira di nuovo", "Roll again");

		///	<summary>The text "Put it in the chest", in the reader's language.</summary>
		public static string HoardAdd(LanguageCode lang) => T(lang, "Metti nel forziere", "Put it in the chest");

		///	<summary>The text "Gems and works of art", in the reader's language.</summary>
		public static string HoardValuables(LanguageCode lang) => T(lang, "Gemme e opere d'arte", "Gems and works of art");

		///	<summary>The text "Magic items (they go into the chest unidentified)", in the reader's language.</summary>
		public static string HoardMagic(LanguageCode lang) => T(lang, "Oggetti magici (entrano nel forziere non identificati)", "Magic items (they go into the chest unidentified)");

		///	<summary>The text "Total value: {value}", with the value, in the reader's language.</summary>
		public static string HoardTotal(string value, LanguageCode lang) => T(lang, $"Valore complessivo: {value}", $"Total value: {value}");

		///	<summary>The text "The treasure is in the chest.", in the reader's language.</summary>
		public static string HoardAdded(LanguageCode lang) => T(lang, "Il tesoro è nel forziere.", "The treasure is in the chest.");

		///	<summary>The text "That didn't work.", in the reader's language.</summary>
		public static string HoardFailed(LanguageCode lang) => T(lang, "Operazione non riuscita.", "That didn't work.");
	}
}
