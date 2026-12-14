using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the Inspiration token at the virtual tabletop.
	///	</summary>
	public static partial class UiText
	{
		public static string VttInspiration(LanguageCode lang) => T(lang, "Ispirazione", "Inspiration");

		//	The token as a button: what a click does
		public static string VttInspirationArm(LanguageCode lang) => T(lang,
			"Accendi l'Ispirazione: vantaggio al prossimo tiro per colpire, prova o tiro salvezza",
			"Light up your Inspiration: advantage on the next attack roll, check or saving throw");
		public static string VttInspirationDisarm(LanguageCode lang) => T(lang, "Spegni l'Ispirazione (resta tua)", "Put your Inspiration down (you keep it)");
		public static string VttInspirationArmed(LanguageCode lang) => T(lang, "Ispirazione accesa: vantaggio al prossimo tiro d20", "Inspiration lit: advantage on the next d20 roll");
		public static string VttInspirationHeld(LanguageCode lang) => T(lang, "Ha l'Ispirazione", "Has Inspiration");
		public static string VttInspirationNone(LanguageCode lang) => T(lang, "Nessuna Ispirazione", "No Inspiration");
		public static string VttInspirationGrant(LanguageCode lang) => T(lang, "Dai l'Ispirazione", "Give Inspiration");
		public static string VttInspirationTake(LanguageCode lang) => T(lang, "Togli l'Ispirazione", "Take Inspiration away");
		public static string VttInspirationGive(LanguageCode lang) => T(lang, "Dona a un compagno", "Give to a companion");
		public static string VttInspirationGiveTo(LanguageCode lang) => T(lang, "Dona l'Ispirazione a…", "Give your Inspiration to…");
		public static string VttInspirationNoReceivers(LanguageCode lang) => T(lang,
			"Nessun compagno sulla mappa può riceverla (chi ce l'ha già non ne tiene due).",
			"No companion on the map can take it (whoever has one cannot hold two).");
		public static string VttInspirationRolled(LanguageCode lang) => T(lang, "Ispirazione", "Inspiration");

		//	The notice of a move, on every screen
		public static string VttInspirationMoved(InspirationMove kind, string? from, string? to, LanguageCode lang) => kind switch
		{
			InspirationMove.Given => T(lang, $"{from ?? "?"} dona l'Ispirazione a {to ?? "?"}", $"{from ?? "?"} gives Inspiration to {to ?? "?"}"),
			InspirationMove.Granted => T(lang, $"Il master dà l'Ispirazione a {to ?? "?"}", $"The master gives Inspiration to {to ?? "?"}"),
			InspirationMove.Taken => T(lang, $"Il master toglie l'Ispirazione a {from ?? "?"}", $"The master takes Inspiration from {from ?? "?"}"),
			InspirationMove.Spent => T(lang, $"{from ?? "?"} spende l'Ispirazione: tiro con vantaggio", $"{from ?? "?"} spends Inspiration: roll with advantage"),
			_ => string.Empty
		};
	}
}
