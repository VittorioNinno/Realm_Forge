using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the achievements (some unlock a die, the others are trophies of the shelf).</summary>
	public static partial class UiText
	{
		///	<summary>The title "Achievements", in the reader's language.</summary>
		public static string AchievementsTitle(LanguageCode lang) => T(lang, "Trofei", "Achievements");

		///	<summary>
		///	The hint "Complete the missions to earn the achievements: those with the die icon…", in the reader's
		///	language.
		///	</summary>
		public static string AchievementsHint(LanguageCode lang) => T(lang,
			"Completa le missioni per ottenere i trofei: quelli con l'icona del dado sbloccano anche un nuovo set di dadi. Alcune missioni sono segrete: le scopri solo completandole.",
			"Complete the missions to earn the achievements: those with the die icon unlock a new set of dice too. Some missions are secret: you find them only by completing them.");

		///	<summary>The text "Unlocks a die", in the reader's language.</summary>
		public static string AchievementUnlocksDie(LanguageCode lang) => T(lang, "Sblocca un dado", "Unlocks a die");

		///	<summary>The text "Shelf trophy", in the reader's language.</summary>
		public static string AchievementTrophyOnly(LanguageCode lang) => T(lang, "Trofeo della bacheca", "Shelf trophy");

		///	<summary>The text "With a die", in the reader's language.</summary>
		public static string AchievementsFilterDice(LanguageCode lang) => T(lang, "Con dado", "With a die");

		///	<summary>The text "More secret achievements await you as you play…", in the reader's language.</summary>
		public static string AchievementsSecretLeft(LanguageCode lang) => T(lang, "Altri trofei segreti ti aspettano mentre giochi…", "More secret achievements await you as you play…");

		///	<summary>The text "{earned} / {total} earned", with earned and total, in the reader's language.</summary>
		public static string AchievementsOf(int earned, int total, LanguageCode lang) => T(lang, $"{earned} / {total} ottenuti", $"{earned} / {total} earned");

		///	<summary>The text "Completion", in the reader's language.</summary>
		public static string AchievementsCompletion(LanguageCode lang) => T(lang, "Completamento", "Completion");

		///	<summary>The text "All", in the reader's language.</summary>
		public static string AchievementsFilterAll(LanguageCode lang) => T(lang, "Tutti", "All");

		///	<summary>The text "Earned", in the reader's language.</summary>
		public static string AchievementsFilterEarned(LanguageCode lang) => T(lang, "Ottenuti", "Earned");

		///	<summary>The text "Locked", in the reader's language.</summary>
		public static string AchievementsFilterLocked(LanguageCode lang) => T(lang, "Bloccati", "Locked");

		///	<summary>The text "Hidden secrets", in the reader's language.</summary>
		public static string AchievementsFilterHidden(LanguageCode lang) => T(lang, "Segreti nascosti", "Hidden secrets");

		///	<summary>The text "No achievements here, for now.", in the reader's language.</summary>
		public static string AchievementsNone(LanguageCode lang) => T(lang, "Nessun trofeo qui, per ora.", "No achievements here, for now.");

		///	<summary>The text "Locked", in the reader's language.</summary>
		public static string AchievementLocked(LanguageCode lang) => T(lang, "Bloccato", "Locked");

		///	<summary>The text "Not earned yet", in the reader's language.</summary>
		public static string AchievementNotYet(LanguageCode lang) => T(lang, "Non ancora ottenuto", "Not earned yet");

		///	<summary>The text "Secret achievement", in the reader's language.</summary>
		public static string AchievementSealedName(LanguageCode lang) => T(lang, "Trofeo segreto", "Secret achievement");

		///	<summary>
		///	The text "Complete a hidden mission to reveal this achievement.", in the reader's language.
		///	</summary>
		public static string AchievementSealedGoal(LanguageCode lang) => T(lang, "Completa una missione nascosta per rivelare questo trofeo.", "Complete a hidden mission to reveal this achievement.");

		///	<summary>The text "Find it as you play", in the reader's language.</summary>
		public static string AchievementSealedWhen(LanguageCode lang) => T(lang, "Scoprilo giocando", "Find it as you play");

		///	<summary>The text "Unknown reward", in the reader's language.</summary>
		public static string AchievementSealedReward(LanguageCode lang) => T(lang, "Ricompensa sconosciuta", "Unknown reward");

		///	<summary>The text "Earned on {at}", with at, in the reader's language.</summary>
		public static string AchievementEarnedOn(DateTimeOffset at, LanguageCode lang) => T(lang, $"Ottenuto il {at.ToLocalTime():dd/MM/yyyy}", $"Earned on {at.ToLocalTime():MMM d, yyyy}");

		///	<summary>The text "Given", in the reader's language.</summary>
		public static string AchievementGiven(LanguageCode lang) => T(lang, "Assegnato", "Given");

		///	<summary>The text "Revoked", in the reader's language.</summary>
		public static string AchievementRevoked(LanguageCode lang) => T(lang, "Revocato", "Revoked");

		///	<summary>The text "Secret", in the reader's language.</summary>
		public static string AchievementSecret(LanguageCode lang) => T(lang, "Segreto", "Secret");

		///	<summary>The text "Unlocks: {die}", with die, in the reader's language.</summary>
		public static string AchievementUnlocks(string die, LanguageCode lang) => T(lang, $"Sblocca: {die}", $"Unlocks: {die}");

		///	<summary>
		///	The text "{progress} / {target}", with progress and target, the same in both languages.
		///	</summary>
		public static string AchievementProgress(int progress, int target, LanguageCode lang) => $"{progress} / {target}";

		///	<summary>The title "Achievement earned: {name}", with name, in the reader's language.</summary>
		public static string AchievementNoticeTitle(string name, LanguageCode lang) => T(lang, $"Trofeo ottenuto: {name}", $"Achievement earned: {name}");

		///	<summary>The text "New die unlocked: {die}", with die, in the reader's language.</summary>
		public static string AchievementNoticeDie(string die, LanguageCode lang) => T(lang, $"Nuovo dado sbloccato: {die}", $"New die unlocked: {die}");

		///	<summary>The text "See the achievements", in the reader's language.</summary>
		public static string AchievementNoticeOpen(LanguageCode lang) => T(lang, "Vedi i trofei", "See the achievements");

		///	<summary>The text "Close", in the reader's language.</summary>
		public static string AchievementNoticeClose(LanguageCode lang) => T(lang, "Chiudi", "Close");

		///	<summary>The name of each value of key, in the reader's language.</summary>
		public static string AchievementName(string key, LanguageCode lang) => key switch
		{
			"ember" => T(lang, "Prima scintilla", "First spark"),
			"stardust" => T(lang, "Sotto una buona stella", "Under a lucky star"),
			"dawn" => T(lang, "Nuova alba", "A new dawn"),
			"frost" => T(lang, "Lungo inverno", "Long winter"),
			"storm" => T(lang, "Fulmine a ciel sereno", "Bolt from the blue"),
			"bone" => T(lang, "Il morto risponde", "The dead answer"),
			"hoard" => T(lang, "Il tesoro del drago", "The dragon's hoard"),
			"abyss" => T(lang, "Sguardo nell'abisso", "Gazing into the abyss"),
			"fey" => T(lang, "Radici profonde", "Deep roots"),
			"acid" => T(lang, "L'alchimista", "The alchemist"),
			"arcane" => T(lang, "Il custode delle rune", "Keeper of the runes"),
			"tide" => T(lang, "Marea di dadi", "A tide of dice"),
			"blood" => T(lang, "Figlio della notte", "Child of the night"),
			"gear" => T(lang, "Il cartografo", "The cartographer"),
			"sands" => T(lang, "Sabbie del tempo", "Sands of time"),
			"hero" => T(lang, "Nasce un eroe", "A hero is born"),
			"party" => T(lang, "Compagnia al completo", "A full party"),
			"champion" => T(lang, "Campione del reame", "Champion of the realm"),
			"legend" => T(lang, "Leggenda vivente", "Living legend"),
			"first-table" => T(lang, "Il primo tavolo", "The first table"),
			"wanderer" => T(lang, "Viandante dei reami", "Wanderer of the realms"),
			"regular" => T(lang, "Habitué della taverna", "Regular at the tavern"),
			"saga" => T(lang, "Una saga epica", "An epic saga"),
			"dungeon-master" => T(lang, "Signore dei dungeon", "Lord of the dungeons"),
			"tinker" => T(lang, "Prima creazione", "First creation"),
			"artisan" => T(lang, "Maestro artigiano", "Master artisan"),
			"atlas" => T(lang, "L'atlante", "The atlas"),
			"midas" => T(lang, "Il tocco di Mida", "The Midas touch"),
			"seasons" => T(lang, "Un anno di avventure", "A year of adventures"),
			"chosen" => T(lang, "Il prescelto degli dei", "Chosen by the gods"),
			"cracked-coin" => T(lang, "La moneta incrinata", "The cracked coin"),
			"steady-hand" => T(lang, "Nervi saldi", "Steady nerves"),
			"summoner" => T(lang, "Il richiamo", "The calling"),
			"horde" => T(lang, "Signore dell'orda", "Lord of the horde"),
			_ => key
		};

		///	<summary>The goal of each value of key, in the reader's language.</summary>
		public static string AchievementGoal(string key, LanguageCode lang) => key switch
		{
			"ember" => T(lang, "Fai 100 tiri al tavolo.", "Make 100 rolls at the table."),
			"stardust" => T(lang, "Ottieni 5 venti naturali al tavolo.", "Roll 5 natural 20s at the table."),
			"dawn" => T(lang, "Partecipa alla tua prima sessione segnata come giocata.", "Take part in your first session marked as played."),
			"frost" => T(lang, "Partecipa a 10 sessioni giocate.", "Take part in 10 played sessions."),
			"storm" => T(lang, "Ottieni due venti naturali nella stessa sessione.", "Roll two natural 20s in the same session."),
			"bone" => T(lang, "Ottieni 13 uno naturali al tavolo.", "Roll 13 natural 1s at the table."),
			"hoard" => T(lang, "Un tuo personaggio possiede 1.000 monete d'oro.", "One of your characters owns 1,000 gold pieces."),
			"abyss" => T(lang, "Ottieni un 1 naturale seguito subito da un 20 naturale.", "Roll a natural 1 followed right away by a natural 20."),
			"fey" => T(lang, "Porta un personaggio al livello 5.", "Bring a character to level 5."),
			"acid" => T(lang, "Crea 5 contenuti Homebrew.", "Create 5 Homebrew entries."),
			"arcane" => T(lang, "Fai da master in 5 sessioni giocate.", "Run 5 played sessions as the master."),
			"tide" => T(lang, "Fai 1.000 tiri al tavolo.", "Make 1,000 rolls at the table."),
			"blood" => T(lang, "Ottieni un 20 naturale dopo la mezzanotte (tra le 00:00 e le 04:59).", "Roll a natural 20 after midnight (between 00:00 and 04:59)."),
			"gear" => T(lang, "Crea 3 mappe.", "Create 3 maps."),
			"sands" => T(lang, "Gioca sessioni in 6 mesi diversi.", "Play sessions in 6 different months."),
			"hero" => T(lang, "Crea il tuo primo personaggio.", "Create your first character."),
			"party" => T(lang, "Crea 5 personaggi.", "Create 5 characters."),
			"champion" => T(lang, "Porta un personaggio al livello 10.", "Bring a character to level 10."),
			"legend" => T(lang, "Porta un personaggio al livello 20.", "Bring a character to level 20."),
			"first-table" => T(lang, "Crea una campagna e guidala da master.", "Create a campaign and run it as the master."),
			"wanderer" => T(lang, "Partecipa a 3 campagne.", "Join 3 campaigns."),
			"regular" => T(lang, "Partecipa a 25 sessioni giocate.", "Take part in 25 played sessions."),
			"saga" => T(lang, "Partecipa a 50 sessioni giocate.", "Take part in 50 played sessions."),
			"dungeon-master" => T(lang, "Fai da master in 20 sessioni giocate.", "Run 20 played sessions as the master."),
			"tinker" => T(lang, "Crea il tuo primo contenuto Homebrew.", "Create your first Homebrew entry."),
			"artisan" => T(lang, "Crea 25 contenuti Homebrew.", "Create 25 Homebrew entries."),
			"atlas" => T(lang, "Crea 10 mappe.", "Create 10 maps."),
			"midas" => T(lang, "Un tuo personaggio possiede 10.000 monete d'oro.", "One of your characters owns 10,000 gold pieces."),
			"seasons" => T(lang, "Gioca sessioni in 12 mesi diversi.", "Play sessions in 12 different months."),
			"chosen" => T(lang, "Ottieni 100 venti naturali al tavolo.", "Roll 100 natural 20s at the table."),
			"cracked-coin" => T(lang, "Corri un rischio in campagna e fai uscire la faccia incrinata della moneta.", "Take a risk in a campaign and get the cracked face of the coin."),
			"steady-hand" => T(lang, "Supera 10 rischi in campagna con la faccia calma della moneta.", "Come through 10 risks in a campaign with the calm face of the coin."),
			"summoner" => T(lang, "Evoca 10 creature sulla mappa con i tuoi personaggi.", "Summon 10 creatures to the map with your characters."),
			"horde" => T(lang, "Evoca 100 creature sulla mappa con i tuoi personaggi.", "Summon 100 creatures to the map with your characters."),
			_ => string.Empty
		};

		//	Administration
		public static string AdminAchievements(LanguageCode lang) => T(lang, "Trofei", "Achievements");

		///	<summary>The title "Achievements of {who}", with who, in the reader's language.</summary>
		public static string AdminAchievementsTitle(string who, LanguageCode lang) => T(lang, $"Trofei di {who}", $"Achievements of {who}");

		///	<summary>
		///	The hint "Give or revoke an achievement: if it has a die, the die is unlocked (or…", in the reader's
		///	language.
		///	</summary>
		public static string AdminAchievementsHint(LanguageCode lang) => T(lang,
			"Assegna o revoca un trofeo: se ha un dado, si sblocca (o si toglie) insieme al trofeo. Un trofeo revocato non si ottiene più da solo finché non lo riassegni.",
			"Give or revoke an achievement: if it has a die, the die is unlocked (or taken away) with it. A revoked achievement is not earned again on its own until you give it back.");

		///	<summary>The title of the frames of an account, in the reader's language.</summary>
		public static string AdminFramesTitle(LanguageCode lang) => T(lang, "Cornici dei token", "Token frames");

		///	<summary>What giving or taking back a frame does, in the reader's language.</summary>
		public static string AdminFramesHint(LanguageCode lang) => T(lang,
			"Assegna una cornice anche senza il suo trofeo, o revocala lasciando il trofeo. Una cornice revocata resta bloccata finché non la riassegni.",
			"Give a frame even without its achievement, or revoke it and leave the achievement. A revoked frame stays locked until you give it back.");

		///	<summary>The badge of a frame given by hand, in the reader's language.</summary>
		public static string AdminFrameGiven(LanguageCode lang) => T(lang, "Assegnata", "Given");

		///	<summary>The badge of a frame taken back by hand, in the reader's language.</summary>
		public static string AdminFrameRevoked(LanguageCode lang) => T(lang, "Revocata", "Revoked");

		///	<summary>The label of the button "Give", in the reader's language.</summary>
		public static string BtnGrant(LanguageCode lang) => T(lang, "Assegna", "Give");

		///	<summary>The label of the button "Revoke", in the reader's language.</summary>
		public static string BtnRevoke(LanguageCode lang) => T(lang, "Revoca", "Revoke");
	}
}
