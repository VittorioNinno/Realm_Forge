using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the line of fire: the cover a creature gives, and the waivers of the preview before the roll.</summary>
	public static partial class UiText
	{
		public static string VttAimCoverCreatureHint(LanguageCode lang) => T(lang,
			"una creatura sulla linea di tiro: mezza copertura, +2 alla CA",
			"a creature on the line of fire: half cover, +2 to AC");
		public static string VttAimIgnored(string what, LanguageCode lang) => T(lang, $"{what} · ignorata", $"{what} · waived");
		public static string VttIgnoreCover(LanguageCode lang) => T(lang, "Ignora copertura", "Ignore cover");
		public static string VttIgnoreCoverHint(LanguageCode lang) => T(lang,
			"Il tiro non aggiunge la mezza copertura o i tre quarti alla CA del bersaglio (la copertura totale ferma comunque l'attacco)",
			"The roll does not add half or three-quarters cover to the target's AC (total cover still stops the attack)");
		public static string VttIgnoreLong(LanguageCode lang) => T(lang, "Ignora svantaggio gittata", "Ignore long range");
		public static string VttIgnoreLongHint(LanguageCode lang) => T(lang,
			"Il tiro a gittata lunga non ha svantaggio (per esempio con il talento Tiratore Scelto)",
			"The long range roll has no disadvantage (for example with the Sharpshooter feat)");
		public static string VttLineOfFire(LanguageCode lang) => T(lang, "Linea di tiro", "Line of fire");
	}
}
