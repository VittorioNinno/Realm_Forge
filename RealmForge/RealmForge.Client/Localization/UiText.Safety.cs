using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the safety tools of the table: lines, veils and the X-card.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Safety", in the reader's language.</summary>
		public static string CampaignTabSafety(LanguageCode lang) => T(lang, "Sicurezza", "Safety");

		///	<summary>
		///	The text "Lines and veils are added without a name: nobody, not even the master, knows who wrote them…", in the reader's
		///	language.
		///	</summary>
		public static string SafetyHint(LanguageCode lang) => T(lang,
			"Linee e veli si aggiungono senza nome: nessuno, nemmeno il master, sa chi li ha scritti. Una linea non si attraversa mai nel gioco; un velo accade fuori scena, senza descriverlo. Al tavolo virtuale chiunque può toccare la X-card per saltare o cambiare ciò che è appena successo, senza spiegazioni.",
			"Lines and veils are added without a name: nobody, not even the master, knows who wrote them. A line is never crossed in the game; a veil happens off screen, without describing it. At the virtual tabletop anyone can touch the X-card to skip or change what just happened, with no questions asked.");

		///	<summary>The text "Lines", in the reader's language.</summary>
		public static string SafetyLines(LanguageCode lang) => T(lang, "Linee", "Lines");

		///	<summary>The text "Never in the game", in the reader's language.</summary>
		public static string SafetyLinesSub(LanguageCode lang) => T(lang, "Mai nel gioco", "Never in the game");

		///	<summary>The text "Veils", in the reader's language.</summary>
		public static string SafetyVeils(LanguageCode lang) => T(lang, "Veli", "Veils");

		///	<summary>The text "Off screen, without descriptions", in the reader's language.</summary>
		public static string SafetyVeilsSub(LanguageCode lang) => T(lang, "Fuori scena, senza descrizioni", "Off screen, without descriptions");

		///	<summary>The text "A line (e.g. harm to children)", in the reader's language.</summary>
		public static string SafetyLinePlaceholder(LanguageCode lang) => T(lang, "Una linea (es. violenza sui bambini)", "A line (e.g. harm to children)");

		///	<summary>The text "A veil (e.g. torture)", in the reader's language.</summary>
		public static string SafetyVeilPlaceholder(LanguageCode lang) => T(lang, "Un velo (es. torture)", "A veil (e.g. torture)");

		///	<summary>The text "Add", in the reader's language.</summary>
		public static string SafetyAdd(LanguageCode lang) => T(lang, "Aggiungi", "Add");

		///	<summary>The text "It is added without your name.", in the reader's language.</summary>
		public static string SafetyAnonymous(LanguageCode lang) => T(lang, "Viene aggiunto senza il tuo nome.", "It is added without your name.");

		///	<summary>The text "No lines yet.", in the reader's language.</summary>
		public static string SafetyNoLines(LanguageCode lang) => T(lang, "Nessuna linea, per ora.", "No lines yet.");

		///	<summary>The text "No veils yet.", in the reader's language.</summary>
		public static string SafetyNoVeils(LanguageCode lang) => T(lang, "Nessun velo, per ora.", "No veils yet.");

		///	<summary>The text "That didn't work.", in the reader's language.</summary>
		public static string SafetyFailed(LanguageCode lang) => T(lang, "Operazione non riuscita.", "That didn't work.");

		///	<summary>
		///	The text "X-card: skip or change what just happened, without saying who you are", in the reader's
		///	language.
		///	</summary>
		public static string XCardButton(LanguageCode lang) => T(lang,
			"X-card: salta o cambia ciò che è appena successo, senza dire chi sei",
			"X-card: skip or change what just happened, without saying who you are");

		///	<summary>The text "X-card", in the reader's language.</summary>
		public static string XCardTitle(LanguageCode lang) => T(lang, "X-card", "X-card");

		///	<summary>
		///	The text "Someone at the table touched the X-card. What just happened is skipped or changed…", in the reader's
		///	language.
		///	</summary>
		public static string XCardBody(LanguageCode lang) => T(lang,
			"Qualcuno al tavolo ha toccato la X-card. Si salta o si cambia ciò che è appena successo, senza domande.",
			"Someone at the table touched the X-card. What just happened is skipped or changed, no questions asked.");

		///	<summary>The text "X-card touched: nobody knows it was you.", in the reader's language.</summary>
		public static string XCardSent(LanguageCode lang) => T(lang, "X-card toccata: nessuno sa che sei stato tu.", "X-card touched: nobody knows it was you.");

		///	<summary>The text "Got it", in the reader's language.</summary>
		public static string XCardDismiss(LanguageCode lang) => T(lang, "Ricevuto", "Got it");
	}
}
