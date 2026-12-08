using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the Wrapped: a person's year on RealmForge.</summary>
	public static partial class UiText
	{
		public static string WrappedTitle(LanguageCode lang) => T(lang, "Il tuo anno", "Your year");
		public static string WrappedOpen(LanguageCode lang) => T(lang, "Il tuo anno su RealmForge", "Your year on RealmForge");
		public static string WrappedSignIn(LanguageCode lang) => T(lang, "Accedi per vedere il tuo anno su RealmForge.", "Sign in to see your year on RealmForge.");
		public static string WrappedHint(LanguageCode lang) => T(lang, "Tocca a destra per andare avanti, a sinistra per tornare indietro (o usa le frecce).", "Tap right to go on, left to go back (or use the arrows).");
		public static string WrappedPrev(LanguageCode lang) => T(lang, "Indietro", "Back");
		public static string WrappedNext(LanguageCode lang) => T(lang, "Avanti", "Next");
		public static string WrappedIntroKicker(LanguageCode lang) => T(lang, "Il tuo anno su RealmForge", "Your year on RealmForge");
		public static string WrappedIntroLine(LanguageCode lang) => T(lang, "Dadi, eroi, campagne e mondi: ecco com'è andata.", "Dice, heroes, campaigns and worlds: here is how it went.");
		public static string WrappedDiceKicker(LanguageCode lang) => T(lang, "Tiri di dado", "Dice rolls");
		public static string WrappedDiceLine(int twenties, int ones, LanguageCode lang) => T(lang,
			$"{twenties} venti naturali e {ones} uno naturali: la sorte ti ha {(twenties >= ones ? "sorriso" : "messo alla prova")}.",
			$"{twenties} natural 20s and {ones} natural 1s: fate {(twenties >= ones ? "smiled at you" : "put you to the test")}.");
		public static string WrappedTwenties(LanguageCode lang) => T(lang, "Venti naturali", "Natural 20s");
		public static string WrappedDieKicker(LanguageCode lang) => T(lang, "Il tuo dado preferito", "Your favourite die");
		public static string WrappedDieLine(int rolls, LanguageCode lang) => T(lang, $"Lo hai lanciato in {rolls} tiri.", $"You threw it in {rolls} rolls.");
		public static string WrappedBestKicker(LanguageCode lang) => T(lang, "Il colpo dell'anno", "Roll of the year");
		public static string WrappedTimeKicker(LanguageCode lang) => T(lang, "La tua ora del dado", "Your dice hour");
		public static string WrappedTimeLine(int hour, int days, LanguageCode lang) => T(lang,
			$"{(hour is >= 22 or < 5 ? "Un vero nottambulo" : hour >= 18 ? "Il tavolo della sera" : "Avventure alla luce del giorno")} · {days} giorni al tavolo.",
			$"{(hour is >= 22 or < 5 ? "A true night owl" : hour >= 18 ? "The evening table" : "Adventures by daylight")} · {days} days at the table.");
		public static string WrappedHeroKicker(LanguageCode lang) => T(lang, "Il tuo eroe dell'anno", "Your hero of the year");
		public static string WrappedHeroLine(int rolls, LanguageCode lang) => T(lang, $"Ha tirato i dadi {rolls} volte per te.", $"Rolled the dice {rolls} times for you.");
		public static string WrappedHeroesMade(LanguageCode lang) => T(lang, "personaggi creati", "characters created");
		public static string WrappedCharactersMade(LanguageCode lang) => T(lang, "Personaggi creati", "Characters created");
		public static string WrappedLevels(LanguageCode lang) => T(lang, "Livelli saliti", "Levels gained");
		public static string WrappedCampaignKicker(LanguageCode lang) => T(lang, "La campagna dell'anno", "Campaign of the year");
		public static string WrappedCampaignLine(int rolls, LanguageCode lang) => T(lang, $"{rolls} tiri al suo tavolo.", $"{rolls} rolls at its table.");
		public static string WrappedSessionsLine(LanguageCode lang) => T(lang, "sessioni giocate", "sessions played");
		public static string WrappedSessions(LanguageCode lang) => T(lang, "Sessioni giocate", "Sessions played");
		public static string WrappedCampaignsJoined(LanguageCode lang) => T(lang, "Campagne iniziate", "Campaigns joined");
		public static string WrappedHomebrewKicker(LanguageCode lang) => T(lang, "Homebrew creati", "Homebrew created");
		public static string WrappedHomebrewLine(string? kind, LanguageCode lang) => kind is null
			? T(lang, "Il tuo mondo cresce.", "Your world is growing.")
			: T(lang, $"Soprattutto: {kind.ToLowerInvariant()}.", $"Mostly: {kind.ToLowerInvariant()}.");
		public static string WrappedAchievementsKicker(LanguageCode lang) => T(lang, "Obiettivi sbloccati", "Achievements unlocked");
		public static string WrappedAchievementsLine(LanguageCode lang) => T(lang, "Nuovi trofei per la tua bacheca di dadi.", "New trophies for your dice shelf.");
		public static string WrappedPersonaKicker(int year, LanguageCode lang) => T(lang, $"Nel {year} sei stato", $"In {year} you were");
		public static string WrappedPersona(string key, LanguageCode lang) => key switch
		{
			"lucky" => T(lang, "Il Prediletto dalla Sorte", "Fortune's Favourite"),
			"cursed" => T(lang, "Il Perseguitato dai Dadi", "Haunted by the Dice"),
			"worldbuilder" => T(lang, "L'Architetto di Mondi", "The Worldbuilder"),
			"storyteller" => T(lang, "Il Narratore Instancabile", "The Tireless Storyteller"),
			"collector" => T(lang, "Il Collezionista di Eroi", "The Hero Collector"),
			"veteran" => T(lang, "Il Veterano", "The Veteran"),
			"roller" => T(lang, "Il Tiratore Infaticabile", "The Unstoppable Roller"),
			_ => T(lang, "L'Avventuriero", "The Adventurer")
		};
		public static string WrappedPersonaLine(string key, LanguageCode lang) => key switch
		{
			"lucky" => T(lang, "I venti naturali ti cercano. Non sprecarli.", "Natural 20s come looking for you. Don't waste them."),
			"cursed" => T(lang, "Gli uno naturali ti amano: e tu continui a tirare. Eroico.", "Natural 1s love you: and you keep rolling. Heroic."),
			"worldbuilder" => T(lang, "Specie, incantesimi, regole: il multiverso porta la tua firma.", "Species, spells, rules: the multiverse bears your mark."),
			"storyteller" => T(lang, "Sessione dopo sessione, la storia non si ferma.", "Session after session, the story never stops."),
			"collector" => T(lang, "Ogni eroe una vita: ne hai vissute parecchie.", "Every hero a life: you lived quite a few."),
			"veteran" => T(lang, "Livello dopo livello, i tuoi eroi sono diventati leggenda.", "Level after level, your heroes became legend."),
			"roller" => T(lang, "Se c'era un dado da tirare, l'hai tirato.", "If there was a die to roll, you rolled it."),
			_ => T(lang, "Ogni grande storia comincia con un primo tiro.", "Every great story starts with a first roll.")
		};
	}
}
