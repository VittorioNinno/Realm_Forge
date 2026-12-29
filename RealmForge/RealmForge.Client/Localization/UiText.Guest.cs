using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the guests: the tutorial campaign without an account.</summary>
	public static partial class UiText
	{
		///	<summary>The text above the offer to a visitor, in the reader's language.</summary>
		public static string GuestOfferKicker(LanguageCode lang) => T(lang, "Senza account", "No account needed");

		///	<summary>The title of the offer to a visitor, in the reader's language.</summary>
		public static string GuestOfferTitle(LanguageCode lang) => T(lang, "Prova subito una campagna da master", "Run a campaign right now");

		///	<summary>What the offer to a visitor gives, in the reader's language.</summary>
		public static string GuestOfferText(LanguageCode lang) => T(lang,
			"Una campagna già pronta, solo tua: una cripta con goblin, un enigma, un negozio e il tavolo virtuale completo, con una guida che ti mostra ogni strumento. Se ti piace, crei un account e la tieni.",
			"A ready-made campaign, yours alone: a crypt with goblins, a riddle, a shop and the complete virtual tabletop, with a guide to every tool. If you like it, create an account and keep it.");

		///	<summary>The label of the button that starts the tutorial without an account, in the reader's language.</summary>
		public static string GuestStart(LanguageCode lang) => T(lang, "Prova senza account", "Try without an account");

		///	<summary>The text while the campaign is made, in the reader's language.</summary>
		public static string GuestStarting(LanguageCode lang) => T(lang, "Preparo la campagna…", "Setting up the campaign…");

		///	<summary>Why the campaign could not be made, in the reader's language.</summary>
		public static string GuestStartError(string code, LanguageCode lang) => code switch
		{
			"TooManyRequests" => T(lang, "Da questa rete sono state avviate molte prove: riprova tra un'ora o crea un account gratuito.", "Many trials were started from this network: try again in an hour or create a free account."),
			"Full" => T(lang, "In questo momento ci sono troppe prove in corso: riprova più tardi o crea un account gratuito.", "Too many trials are running right now: try again later or create a free account."),
			_ => T(lang, "Non è stato possibile preparare la campagna: riprova tra poco.", "The campaign could not be set up: try again shortly.")
		};

		///	<summary>The title of the page that starts the tutorial, in the reader's language.</summary>
		public static string TryTitle(LanguageCode lang) => T(lang, "PROVA REALMFORGE", "TRY REALMFORGE");

		///	<summary>The title of the offer to a guest who has already started, in the reader's language.</summary>
		public static string GuestResumeTitle(LanguageCode lang) => T(lang, "La tua campagna di prova ti aspetta", "Your trial campaign is waiting");

		///	<summary>The label of the button that goes back to the trial campaign, in the reader's language.</summary>
		public static string GuestResume(LanguageCode lang) => T(lang, "Continua la prova", "Go on with the trial");

		///	<summary>The name of a guest in the menu, in the reader's language.</summary>
		public static string GuestName(LanguageCode lang) => T(lang, "Ospite", "Guest");

		///	<summary>The label of the button that leads to the creation of the account, in the reader's language.</summary>
		public static string GuestCreateAccount(LanguageCode lang) => T(lang, "Crea un account", "Create an account");

		///	<summary>How long a trial is kept, in the reader's language.</summary>
		public static string GuestKept(int days, LanguageCode lang) => T(lang,
			$"Stai provando RealmForge senza account. La campagna resta in questo browser e viene cancellata dopo {days} giorni senza visite: con un account gratuito la tieni, inviti il tuo gruppo e crei campagne tue.",
			$"You are trying RealmForge without an account. The campaign lives in this browser and is deleted after {days} days without a visit: with a free account you keep it, invite your group and create campaigns of your own.");

		///	<summary>The title of the account page of a guest, in the reader's language.</summary>
		public static string GuestAccountTitle(LanguageCode lang) => T(lang, "TIENI QUELLO CHE HAI CREATO", "KEEP WHAT YOU MADE");

		///	<summary>What happens creating the account, in the reader's language.</summary>
		public static string GuestAccountText(LanguageCode lang) => T(lang,
			"Scegli email e password: la campagna di prova e i personaggi creati passano nel tuo account gratuito.",
			"Choose an e-mail address and a password: the trial campaign and the characters you made move into your free account.");

		///	<summary>What happens signing in to another account, in the reader's language.</summary>
		public static string GuestLoginText(LanguageCode lang) => T(lang,
			"Entrando in un account che hai già, la campagna di prova non ti segue: lì puoi avviarne una nuova.",
			"Signing in to an account you already have, the trial campaign stays behind: you can start a new one there.");

		///	<summary>The label of the button that ends the trial, in the reader's language.</summary>
		public static string GuestLeave(LanguageCode lang) => T(lang, "Termina la prova e cancella tutto", "End the trial and delete everything");

		///	<summary>The question before the end of the trial, in the reader's language.</summary>
		public static string GuestLeaveConfirm(LanguageCode lang) => T(lang,
			"La campagna di prova e i personaggi creati vengono cancellati subito e non si possono recuperare.",
			"The trial campaign and the characters you made are deleted now and cannot be recovered.");

		///	<summary>Why an invite needs an account, in the reader's language.</summary>
		public static string GuestJoinHint(LanguageCode lang) => T(lang,
			"Per entrare nella campagna di un'altra persona serve un account: crealo o accedi, poi torni qui da solo.",
			"Joining someone else's campaign needs an account: create one or sign in, then you come straight back here.");

		///	<summary>The number of trials in the administration, in the reader's language.</summary>
		public static string AdminStatGuests(LanguageCode lang) => T(lang, "prove senza account", "trials without account");
	}
}
