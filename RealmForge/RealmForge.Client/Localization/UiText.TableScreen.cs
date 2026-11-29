using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the table screen (the second window of a master's table, for the players round it).</summary>
	public static partial class UiText
	{
		public static string TableScreenName(LanguageCode lang) => T(lang, "Schermo del tavolo", "Table screen");
		public static string TableScreenOpen(LanguageCode lang) => T(lang, "Schermo del tavolo", "Table screen");
		public static string TableScreenOpenHint(LanguageCode lang) => T(lang,
			"Apre una seconda finestra da portare sul monitor (o sullo schermo touch) del tavolo: i giocatori ci giocano i propri turni mentre tu continui a gestire tutto da qui.",
			"Opens a second window to move to the table's monitor (or touch screen): the players play their turns on it while you keep running everything from here.");
		public static string TableScreenActing(string name, LanguageCode lang) => T(lang, $"Agisce: {name}", $"Acting: {name}");
		public static string TableScreenActingHint(LanguageCode lang) => T(lang,
			"Le azioni fatte qui sono di questo giocatore: tocca un altro personaggio per passare a lui; in combattimento agisce chi è di turno.",
			"What is done here is this player's: tap another character to switch to them; in combat whoever's turn it is acts.");
		public static string TableScreenTouch(LanguageCode lang) => T(lang, "Touch", "Touch");
		public static string TableScreenTouchHint(LanguageCode lang) => T(lang,
			"Schermo touch: pulsanti e segnalini più grandi da toccare; trascina con un dito, sposta e ingrandisci la mappa con due.",
			"Touch screen: bigger buttons and tokens to tap; drag with one finger, move and zoom the map with two.");
		public static string TableScreenFullscreen(LanguageCode lang) => T(lang, "Schermo intero", "Full screen");

		//	Other devices, through a link
		public static string TableScreenLinks(LanguageCode lang) => T(lang, "Collega un dispositivo", "Link a device");
		public static string TableScreenLinksHint(LanguageCode lang) => T(lang,
			"Un link (o QR) per aprire lo schermo del tavolo su un altro dispositivo, una TV o un tablet, senza accedere.",
			"A link (or QR code) to open the table screen on another device, a TV or a tablet, without signing in.");
		public static string TableScreenLinksIntro(LanguageCode lang) => T(lang,
			"Apri il link (o inquadra il QR) sul dispositivo del tavolo: mostrerà lo schermo del tavolo senza bisogno di accedere. Chiunque abbia il link può usarlo: dallo solo a chi è al tavolo.",
			"Open the link (or scan the QR code) on the table's device: it shows the table screen without signing in. Anyone with the link can use it: give it only to those at the table.");
		public static string TableScreenLinkCreate(LanguageCode lang) => T(lang, "Nuovo link", "New link");
		public static string TableScreenLinkCopy(LanguageCode lang) => T(lang, "Copia", "Copy");
		public static string TableScreenLinkCopied(LanguageCode lang) => T(lang, "Copiato", "Copied");
		public static string TableScreenLinkOnce(LanguageCode lang) => T(lang, "Il link si vede solo ora: copialo o inquadra il QR.", "The link is shown only now: copy it or scan the QR code.");
		public static string TableScreenLinksActive(int count, LanguageCode lang) => T(lang, $"Dispositivi collegati: {count}", $"Linked devices: {count}");
		public static string TableScreenLinkMade(DateTimeOffset at, LanguageCode lang) => T(lang, $"Link creato il {at.ToLocalTime():dd/MM HH:mm}", $"Link made on {at.ToLocalTime():MMM d, HH:mm}");
		public static string TableScreenLinkRevoke(LanguageCode lang) => T(lang, "Revoca", "Revoke");
		public static string TableScreenLinksEnd(LanguageCode lang) => T(lang,
			"I link smettono di funzionare quando li revochi o quando chiudi il tavolo.",
			"The links stop working when you revoke them or close the table.");
		public static string TableScreenLinkGone(LanguageCode lang) => T(lang,
			"Questo link allo schermo del tavolo non è più valido: è stato revocato o il tavolo è stato chiuso. Chiedi al Master un nuovo link.",
			"This link to the table screen no longer works: it was revoked or the table was closed. Ask the master for a new link.");
	}
}
