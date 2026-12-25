using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the name generator (character wizard, NPC editor).</summary>
	public static partial class UiText
	{
		///	<summary>The text "Generate name", in the reader's language.</summary>
		public static string NamesButton(LanguageCode lang) => T(lang, "Genera nome", "Generate name");

		///	<summary>The text "Culture", in the reader's language.</summary>
		public static string NamesCulture(LanguageCode lang) => T(lang, "Cultura", "Culture");

		///	<summary>The text "Gender", in the reader's language.</summary>
		public static string NamesGender(LanguageCode lang) => T(lang, "Genere", "Gender");

		///	<summary>The text "More names", in the reader's language.</summary>
		public static string NamesMore(LanguageCode lang) => T(lang, "Altri nomi", "More names");

		///	<summary>The text "Close", in the reader's language.</summary>
		public static string NamesClose(LanguageCode lang) => T(lang, "Chiudi", "Close");

		///	<summary>The name of each name gender, in the reader's language.</summary>
		public static string NameGenderLabel(NameGender gender, LanguageCode lang) => gender switch
		{
			NameGender.Feminine => T(lang, "Femminile", "Feminine"),
			NameGender.Masculine => T(lang, "Maschile", "Masculine"),
			_ => T(lang, "Qualsiasi", "Any")
		};

		///	<summary>The name of each value of culture, in the reader's language.</summary>
		public static string NameCulture(string culture, LanguageCode lang) => culture switch
		{
			"human" => T(lang, "Umana", "Human"),
			"elf" => T(lang, "Elfica", "Elven"),
			"dwarf" => T(lang, "Nanica", "Dwarven"),
			"halfling" => T(lang, "Halfling", "Halfling"),
			"gnome" => T(lang, "Gnomesca", "Gnomish"),
			"orc" => T(lang, "Orchesca", "Orcish"),
			"dragonborn" => T(lang, "Dragonide", "Dragonborn"),
			"tiefling" => T(lang, "Tiefling", "Tiefling"),
			"goliath" => T(lang, "Goliath", "Goliath"),
			"aasimar" => T(lang, "Aasimar", "Aasimar"),
			_ => T(lang, "Qualsiasi", "Any")
		};
	}
}
