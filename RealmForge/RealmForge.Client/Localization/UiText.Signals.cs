using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the quick signs at the table: the kinds of ping (chips, radial menu, what the marker says) and the
	///	emotes over a token.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The name of each ping kind, in the reader's language.</summary>
		public static string PingKindName(PingKind kind, LanguageCode lang) => kind switch
		{
			PingKind.Danger => T(lang, "Pericolo", "Danger"),
			PingKind.Move => T(lang, "Andate qui", "Move here"),
			PingKind.Interest => T(lang, "Da guardare", "Point of interest"),
			_ => T(lang, "Guardate qui", "Look here")
		};

		///	<summary>The text "Kind of ping", in the reader's language.</summary>
		public static string PingKinds(LanguageCode lang) => T(lang, "Tipo di ping", "Kind of ping");

		///	<summary>The text "Pick a ping", in the reader's language.</summary>
		public static string PingMenu(LanguageCode lang) => T(lang, "Scegli il ping", "Pick a ping");

		///	<summary>The text "Close the ping menu", in the reader's language.</summary>
		public static string PingMenuClose(LanguageCode lang) => T(lang, "Chiudi il menu dei ping", "Close the ping menu");

		///	<summary>
		///	The hint "Alt+click: quick ping · Alt+Shift+click or press and hold: ping menu · drag…", in the reader's
		///	language.
		///	</summary>
		public static string PingHint(LanguageCode lang) => T(lang,
			"Alt+clic: ping rapido · Alt+Maiusc+clic o tieni premuto: menu dei ping · trascina con «Andate qui» per indicare la direzione",
			"Alt+click: quick ping · Alt+Shift+click or press and hold: ping menu · drag with “Move here” to show the way");

		///	<summary>The text "Emote over the token", in the reader's language.</summary>
		public static string EmoteOpen(LanguageCode lang) => T(lang, "Emote sopra il segnalino", "Emote over the token");

		///	<summary>The name of each emote kind, in the reader's language.</summary>
		public static string EmoteName(EmoteKind kind, LanguageCode lang) => kind switch
		{
			EmoteKind.Alert => T(lang, "Allarme", "Alert"),
			EmoteKind.Question => T(lang, "Dubbio", "Question"),
			EmoteKind.Sleep => T(lang, "Dorme", "Asleep"),
			EmoteKind.Ability => T(lang, "Capacità usata", "Ability used"),
			_ => T(lang, "Fumetto", "Speech bubble")
		};

		//	What the badge shows for the kinds without words
		public static string EmoteMark(EmoteKind kind) => kind switch
		{
			EmoteKind.Alert => "!",
			EmoteKind.Question => "?",
			EmoteKind.Sleep => "Zzz",
			_ => string.Empty
		};

		///	<summary>The placeholder "A few words…", in the reader's language.</summary>
		public static string EmoteTextPlaceholder(LanguageCode lang) => T(lang, "Poche parole…", "A few words…");

		///	<summary>The text "Show", in the reader's language.</summary>
		public static string EmoteSend(LanguageCode lang) => T(lang, "Mostra", "Show");

		///	<summary>The error "The emote was not sent.", in the reader's language.</summary>
		public static string EmoteFailed(LanguageCode lang) => T(lang, "Emote non inviata.", "The emote was not sent.");
	}
}
