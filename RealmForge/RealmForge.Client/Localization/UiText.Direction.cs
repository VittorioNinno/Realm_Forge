using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the direction of the table: the atmospheric line of a map on the curtain, and when a sound scene plays
	///	(by hand, as the ambience of a map, as the music of a fight).
	///	</summary>
	public static partial class UiText
	{
		public static string MapSubtitle(LanguageCode lang) => T(lang, "Sottotitolo atmosferico", "Atmospheric subtitle");
		public static string MapSubtitleHint(LanguageCode lang) => T(lang, "Compare sotto il nome quando mostri la mappa", "Shown under the name when you show the map");

		public static string SoundSceneWhen(LanguageCode lang) => T(lang, "Quando suona", "When it plays");
		public static string SoundSceneByHand(LanguageCode lang) => T(lang, "Solo quando la avvio io", "Only when I start it");
		public static string SoundSceneFightOnMap(LanguageCode lang) => T(lang, "In combattimento su questa mappa", "In a fight on this map");
		public static string SoundSceneFightOf(string encounter, LanguageCode lang) => T(lang, $"Nel combattimento «{encounter}»", $"In the fight “{encounter}”");
		public static string SoundSceneFightLinked(LanguageCode lang) => T(lang, "Musica da combattimento", "Fight music");
		public static string SoundSceneAmbienceHint(LanguageCode lang) => T(lang,
			"Parte quando mostri la mappa e torna dopo ogni combattimento.",
			"Starts when you show the map and comes back after every fight.");
		public static string SoundSceneFightHint(LanguageCode lang) => T(lang,
			"Sfuma al via dell'iniziativa; alla fine dello scontro torna con dissolvenza la musica di prima.",
			"Fades in when the initiative starts; when the fight ends the music from before fades back.");
	}
}
