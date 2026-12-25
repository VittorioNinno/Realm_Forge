using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the app installed and used offline.</summary>
	public static partial class UiText
	{
		///	<summary>
		///	The text "Offline: saved on the device, sent as soon as you are back online", in the reader's language.
		///	</summary>
		public static string SheetSavedOffline(LanguageCode lang) => T(lang, "Offline: salvato sul dispositivo, verrà inviato appena torni online", "Offline: saved on the device, sent as soon as you are back online");
	}
}
