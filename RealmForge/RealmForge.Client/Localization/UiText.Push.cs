using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the push notifications of a device.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Preferences" (the tab of the account with effects, notifications, narrator and dice), in the reader's language.</summary>
		public static string AccountTabDevice(LanguageCode lang) => T(lang, "Preferenze", "Preferences");

		///	<summary>The text "Notifications", in the reader's language.</summary>
		public static string PushTitle(LanguageCode lang) => T(lang, "Notifiche", "Notifications");

		///	<summary>
		///	The text "Be told on this device, even with the app closed. On iPhone and iPad the site must be added to the…", in the
		///	reader's language.
		///	</summary>
		public static string PushHint(LanguageCode lang) => T(lang,
			"Ricevi un avviso su questo dispositivo, anche con l'app chiusa. Su iPhone e iPad il sito va prima aggiunto alla schermata Home.",
			"Be told on this device, even with the app closed. On iPhone and iPad the site must first be added to the Home Screen.");

		///	<summary>The text "When a master opens the table", in the reader's language.</summary>
		public static string PushTableOpened(LanguageCode lang) => T(lang, "Quando un master apre il tavolo", "When a master opens the table");

		///	<summary>The text "When it is my character's turn", in the reader's language.</summary>
		public static string PushYourTurn(LanguageCode lang) => T(lang, "Quando tocca al mio personaggio", "When it is my character's turn");

		///	<summary>The text "When a session is set or moved, and before it starts", in the reader's language.</summary>
		public static string PushSessions(LanguageCode lang) => T(lang, "Quando una sessione è fissata o spostata, prima che inizi, e quando servono le tue disponibilità", "When a session is set or moved, before it starts, and when your availability is needed");

		///	<summary>The text "Turn on", in the reader's language.</summary>
		public static string PushEnable(LanguageCode lang) => T(lang, "Attiva su questo dispositivo", "Turn on for this device");

		///	<summary>The text "Turn off", in the reader's language.</summary>
		public static string PushDisable(LanguageCode lang) => T(lang, "Disattiva", "Turn off");

		///	<summary>The text "Send a test", in the reader's language.</summary>
		public static string PushTest(LanguageCode lang) => T(lang, "Invia una prova", "Send a test");

		///	<summary>The text "Notifications are on for this device.", in the reader's language.</summary>
		public static string PushOn(LanguageCode lang) => T(lang, "Notifiche attive su questo dispositivo.", "Notifications are on for this device.");

		///	<summary>The text "Notifications are off for this device.", in the reader's language.</summary>
		public static string PushOff(LanguageCode lang) => T(lang, "Notifiche disattivate su questo dispositivo.", "Notifications are off for this device.");

		///	<summary>The text "Test sent: it arrives in a few seconds.", in the reader's language.</summary>
		public static string PushTestSent(LanguageCode lang) => T(lang, "Prova inviata: arriva tra pochi secondi.", "Test sent: it arrives in a few seconds.");

		///	<summary>The text "That didn't work.", in the reader's language.</summary>
		public static string PushFailed(LanguageCode lang) => T(lang, "Operazione non riuscita.", "That didn't work.");

		///	<summary>The text "Notifications are not set up on this server yet.", in the reader's language.</summary>
		public static string PushNotSetUp(LanguageCode lang) => T(lang, "Le notifiche non sono ancora configurate su questo server.", "Notifications are not set up on this server yet.");

		///	<summary>The text "This browser cannot receive notifications.", in the reader's language.</summary>
		public static string PushUnsupported(LanguageCode lang) => T(lang, "Questo browser non può ricevere notifiche.", "This browser cannot receive notifications.");

		///	<summary>The text "The browser blocks the notifications of the site: allow them in its settings.", in the reader's language.</summary>
		public static string PushDenied(LanguageCode lang) => T(lang, "Il browser blocca le notifiche del sito: consentile nelle sue impostazioni.", "The browser blocks the notifications of the site: allow them in its settings.");
	}
}
