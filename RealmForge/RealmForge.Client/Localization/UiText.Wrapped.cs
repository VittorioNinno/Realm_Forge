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
		public static string WrappedTwenties(LanguageCode lang) => T(lang, "Venti naturali", "Natural 20s");
		public static string WrappedDieKicker(LanguageCode lang) => T(lang, "Il tuo dado preferito", "Your favourite die");
		public static string WrappedDieLine(int rolls, LanguageCode lang) => T(lang, $"Lo hai lanciato in {rolls} tiri.", $"You threw it in {rolls} rolls.");
		public static string WrappedBestKicker(LanguageCode lang) => T(lang, "Il colpo dell'anno", "Roll of the year");
		public static string WrappedTimeKicker(LanguageCode lang) => T(lang, "La tua ora del dado", "Your dice hour");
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
		//	"Your title" rather than "you were": the same words for everyone
		public static string WrappedPersonaKicker(int year, string? name, LanguageCode lang) => name is null
			? T(lang, $"Il tuo titolo del {year}", $"Your {year} title")
			: T(lang, $"{name}, il tuo titolo del {year}", $"{name}, your {year} title");
		public static string WrappedIntroKickerOf(string name, LanguageCode lang) => T(lang, $"L'anno di {name} su RealmForge", $"{name}'s year on RealmForge");
		public static string WrappedPlay(LanguageCode lang) => T(lang, "Riproduci", "Play");
		public static string WrappedPause(LanguageCode lang) => T(lang, "Pausa", "Pause");
		public static string WrappedDiceFate(bool smiled, LanguageCode lang) => smiled
			? T(lang, "La sorte ti ha sorriso per tutto l'anno.", "Fate smiled at you all year long.")
			: T(lang, "La sorte ti ha messo alla prova per tutto l'anno.", "Fate put you to the test all year long.");
		public static string WrappedNatTwenties(string n, LanguageCode lang) => T(lang, $"{n} venti naturali", $"{n} nat 20s");
		public static string WrappedNatOnes(string n, LanguageCode lang) => T(lang, $"{n} uno naturali", $"{n} nat 1s");
		public static string WrappedTwentyRate(string rate, string d20, LanguageCode lang) =>
			T(lang, $"{rate}% di venti naturali su {d20} tiri di d20 (in media: 5%)", $"{rate}% natural 20s over {d20} d20 rolls (on average: 5%)");
		public static string WrappedMood(int hour, LanguageCode lang) => hour >= 22 || hour < 6 ? T(lang, "Un vero nottambulo", "A true night owl")
			: hour >= 18 ? T(lang, "Il tavolo della sera", "The evening table")
			: T(lang, "Avventure alla luce del giorno", "Adventures by daylight");
		public static string WrappedDaysAtTable(string days, LanguageCode lang) => T(lang, $"{days} giorni al tavolo", $"{days} days at the table");
		public static string WrappedMorning(LanguageCode lang) => T(lang, "Mattina", "Morning");
		public static string WrappedAfternoon(LanguageCode lang) => T(lang, "Pomeriggio", "Afternoon");
		public static string WrappedEvening(LanguageCode lang) => T(lang, "Sera", "Evening");
		public static string WrappedNight(LanguageCode lang) => T(lang, "Notte", "Night");
		public static string WrappedRoleKicker(LanguageCode lang) => T(lang, "Il tuo ruolo al tavolo", "Your role at the table");
		public static string WrappedRoleTitle(int masterPct, LanguageCode lang) => masterPct >= 65 ? T(lang, "Dietro lo Schermo", "Behind the Screen")
			: masterPct <= 35 ? T(lang, "In Prima Linea", "On the Front Line")
			: T(lang, "Doppio Volto", "Dual Role");
		public static string WrappedRoleLine(int masterPct, LanguageCode lang) => masterPct >= 65 ? T(lang, "Hai guidato le storie e plasmato le sfide del tavolo.", "You guided the stories and shaped the challenges at the table.")
			: masterPct <= 35 ? T(lang, "Hai vissuto le avventure spada e dadi alla mano.", "You lived the adventures sword and dice in hand.")
			: T(lang, "Tanto bravo a scrivere i pericoli quanto ad affrontarli.", "Equally at home crafting the perils and facing them.");
		public static string WrappedRoleMaster(int pct, string n, LanguageCode lang) => $"Master {pct}% ({n})";
		public static string WrappedRolePlayer(int pct, string n, LanguageCode lang) => T(lang, $"Giocatore {pct}% ({n})", $"Player {pct}% ({n})");
		public static string WrappedRoleSessions(string n, LanguageCode lang) => T(lang, $"{n} sessioni tracciate per ruolo", $"{n} sessions tracked by role");
		public static string WrappedArchetypeKicker(LanguageCode lang) => T(lang, "Il tuo stile d'eroe", "Your hero archetype");
		public static string WrappedArchetypeLine(string? cls, string? species, LanguageCode lang) => cls is not null && species is not null
			? T(lang, $"La tua combinazione del cuore: {cls} {species}.", $"Your signature combo: {species} {cls}.")
			: T(lang, "Una scelta che racconta molto di come ami giocare.", "A choice that says a lot about how you love to play.");
		public static string WrappedFavoriteClass(LanguageCode lang) => T(lang, "Classe preferita", "Favourite class");
		public static string WrappedFavoriteSpecies(LanguageCode lang) => T(lang, "Specie preferita", "Favourite species");
		public static string WrappedDaysLabel(LanguageCode lang) => T(lang, "Giorni al tavolo", "Days at the table");
		public static string WrappedArchiveTitle(LanguageCode lang) => T(lang, "Wrapped passati", "Past Wrapped");
		public static string WrappedArchiveEmpty(LanguageCode lang) => T(lang, "Nessun Wrapped ancora: il primo esce a dicembre.", "No Wrapped yet: the first comes out in December.");
		public static string WrappedSavePng(LanguageCode lang) => T(lang, "Scarica PNG", "Download PNG");
		public static string WrappedCopyPng(LanguageCode lang) => T(lang, "Copia PNG", "Copy PNG");
		public static string WrappedSaved(LanguageCode lang) => T(lang, "Immagine scaricata.", "Image downloaded.");
		public static string WrappedSaveFailed(LanguageCode lang) => T(lang, "Non è stato possibile creare l'immagine.", "The image could not be made.");
		public static string WrappedCopied(LanguageCode lang) => T(lang, "Card copiata: incollala dove vuoi.", "Card copied: paste it wherever you like.");
		public static string WrappedCopyFailed(LanguageCode lang) => T(lang, "Il browser non permette di copiare immagini: usa «Scarica PNG».", "The browser does not allow copying images: use «Download PNG».");
		public static string WrappedArchiveNew(LanguageCode lang) => T(lang, "NUOVO", "NEW");
		public static string WrappedArchiveMeta(string rolls, string sessions, LanguageCode lang) => T(lang, $"{rolls} tiri · {sessions} sessioni", $"{rolls} rolls · {sessions} sessions");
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
