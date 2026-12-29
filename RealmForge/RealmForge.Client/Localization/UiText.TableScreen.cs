using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the table screen (the second window of a master's table, for the players round it).</summary>
	public static partial class UiText
	{
		///	<summary>The text "Play from your phone", in the reader's language.</summary>
		public static string PhoneQrTitle(LanguageCode lang) => T(lang, "Gioca dal telefono", "Play from your phone");

		///	<summary>The hint of the button that shows the QR code for the players' phones, in the reader's language.</summary>
		public static string PhoneQrHint(LanguageCode lang) => T(lang,
			"Mostra il QR con cui i giocatori aprono la loro plancia sul telefono", "Shows the QR code the players open their board on the phone with");

		///	<summary>What the QR code does, in the reader's language.</summary>
		public static string PhoneQrIntro(LanguageCode lang) => T(lang,
			"Inquadra il codice con la fotocamera: sul telefono si apre la plancia del tuo personaggio, con azioni, dadi, punti ferita e handout.",
			"Point your camera at the code: your character's board opens on the phone, with actions, dice, hit points and handouts.");

		///	<summary>Whom the QR code lets in, in the reader's language.</summary>
		public static string PhoneQrWho(bool invites, LanguageCode lang) => invites
			? T(lang, "Vale anche per chi non è ancora nella campagna: entra come giocatore dopo l'accesso.", "It also works for who is not in the campaign yet: they join as a player after signing in.")
			: T(lang, "Vale per chi è già nella campagna. Serve l'accesso con il proprio account.", "It works for who is already in the campaign, signed in with their account.");

		///	<summary>The text "Table screen", in the reader's language.</summary>
		public static string TableScreenName(LanguageCode lang) => T(lang, "Schermo del tavolo", "Table screen");

		///	<summary>The text "Table screen", in the reader's language.</summary>
		public static string TableScreenOpen(LanguageCode lang) => T(lang, "Schermo del tavolo", "Table screen");

		///	<summary>
		///	The hint "Opens a second window to move to the table's monitor (or touch screen): the…", in the reader's
		///	language.
		///	</summary>
		public static string TableScreenOpenHint(LanguageCode lang) => T(lang,
			"Apre una seconda finestra da portare sul monitor (o sullo schermo touch) del tavolo: i giocatori ci giocano i propri turni mentre tu continui a gestire tutto da qui.",
			"Opens a second window to move to the table's monitor (or touch screen): the players play their turns on it while you keep running everything from here.");

		///	<summary>The text "Acting: {name}", with name, in the reader's language.</summary>
		public static string TableScreenActing(string name, LanguageCode lang) => T(lang, $"Agisce: {name}", $"Acting: {name}");

		///	<summary>
		///	The hint "What is done here is this player's: tap another character to switch to them;…", in the reader's
		///	language.
		///	</summary>
		public static string TableScreenActingHint(LanguageCode lang) => T(lang,
			"Le azioni fatte qui sono di questo giocatore: tocca un altro personaggio per passare a lui; in combattimento agisce chi è di turno.",
			"What is done here is this player's: tap another character to switch to them; in combat whoever's turn it is acts.");

		///	<summary>The text "Touch", in the reader's language.</summary>
		public static string TableScreenTouch(LanguageCode lang) => T(lang, "Touch", "Touch");

		///	<summary>
		///	The hint "Touch screen: bigger buttons and tokens to tap; drag with one finger, move…", in the reader's
		///	language.
		///	</summary>
		public static string TableScreenTouchHint(LanguageCode lang) => T(lang,
			"Schermo touch: pulsanti e segnalini più grandi da toccare; trascina con un dito, sposta e ingrandisci la mappa con due.",
			"Touch screen: bigger buttons and tokens to tap; drag with one finger, move and zoom the map with two.");

		///	<summary>The text "Full screen", in the reader's language.</summary>
		public static string TableScreenFullscreen(LanguageCode lang) => T(lang, "Schermo intero", "Full screen");

		//	Other devices, through a link
		public static string TableScreenLinks(LanguageCode lang) => T(lang, "Collega un dispositivo", "Link a device");

		///	<summary>
		///	The hint "A link (or QR code) to open the table screen on another device, a TV or a…", in the reader's
		///	language.
		///	</summary>
		public static string TableScreenLinksHint(LanguageCode lang) => T(lang,
			"Un link (o QR) per aprire lo schermo del tavolo su un altro dispositivo, una TV o un tablet, senza accedere.",
			"A link (or QR code) to open the table screen on another device, a TV or a tablet, without signing in.");

		///	<summary>
		///	The introduction "Open the link (or scan the QR code) on the table's device: it shows the…", in the
		///	reader's language.
		///	</summary>
		public static string TableScreenLinksIntro(LanguageCode lang) => T(lang,
			"Apri il link (o inquadra il QR) sul dispositivo del tavolo: mostrerà lo schermo del tavolo senza bisogno di accedere. Chiunque abbia il link può usarlo: dallo solo a chi è al tavolo.",
			"Open the link (or scan the QR code) on the table's device: it shows the table screen without signing in. Anyone with the link can use it: give it only to those at the table.");

		///	<summary>The text "New link", in the reader's language.</summary>
		public static string TableScreenLinkCreate(LanguageCode lang) => T(lang, "Nuovo link", "New link");

		///	<summary>The text "Copy", in the reader's language.</summary>
		public static string TableScreenLinkCopy(LanguageCode lang) => T(lang, "Copia", "Copy");

		///	<summary>The text "Copied", in the reader's language.</summary>
		public static string TableScreenLinkCopied(LanguageCode lang) => T(lang, "Copiato", "Copied");

		///	<summary>
		///	The text "The link is shown only now: copy it or scan the QR code.", in the reader's language.
		///	</summary>
		public static string TableScreenLinkOnce(LanguageCode lang) => T(lang, "Il link si vede solo ora: copialo o inquadra il QR.", "The link is shown only now: copy it or scan the QR code.");

		///	<summary>The text "Linked devices: {count}", with count, in the reader's language.</summary>
		public static string TableScreenLinksActive(int count, LanguageCode lang) => T(lang, $"Dispositivi collegati: {count}", $"Linked devices: {count}");

		///	<summary>The text "Link made on {at}", with at, in the reader's language.</summary>
		public static string TableScreenLinkMade(DateTimeOffset at, LanguageCode lang) => T(lang, $"Link creato il {at.ToLocalTime():dd/MM HH:mm}", $"Link made on {at.ToLocalTime():MMM d, HH:mm}");

		///	<summary>The text "Revoke", in the reader's language.</summary>
		public static string TableScreenLinkRevoke(LanguageCode lang) => T(lang, "Revoca", "Revoke");

		///	<summary>
		///	The text "The links stop working when you revoke them or close the table.", in the reader's language.
		///	</summary>
		public static string TableScreenLinksEnd(LanguageCode lang) => T(lang,
			"I link smettono di funzionare quando li revochi o quando chiudi il tavolo.",
			"The links stop working when you revoke them or close the table.");

		///	<summary>
		///	The text "This link to the table screen no longer works: it was revoked or the table…", in the reader's
		///	language.
		///	</summary>
		public static string TableScreenLinkGone(LanguageCode lang) => T(lang,
			"Questo link allo schermo del tavolo non è più valido: è stato revocato o il tavolo è stato chiuso. Chiedi al Master un nuovo link.",
			"This link to the table screen no longer works: it was revoked or the table was closed. Ask the master for a new link.");
	}
}
