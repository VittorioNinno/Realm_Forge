using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the traps at the table: what a master sets on a trap, and the notice when one is sprung.
	///	</summary>
	public static partial class UiText
	{
		public static string ToolTrap(LanguageCode lang) => T(lang, "Trappola", "Trap");
		public static string TrapHint(LanguageCode lang) => T(lang,
			"Scatta quando una creatura entra nelle sue caselle mentre la mappa è mostrata ai giocatori. Il nome è quello del gettone, lo stato (armata, scattata, disinnescata) in Stato.",
			"It springs when a creature enters its cells while the map is shown to the players. Its name is the token's, its state (armed, sprung, disarmed) under State.");
		public static string TrapNotes(LanguageCode lang) => T(lang, "Note del Master", "Master's notes");
		public static string TrapSpotDcLabel(LanguageCode lang) => T(lang, "CD per notarla", "DC to find it");
		public static string TrapSpotSkillLabel(LanguageCode lang) => T(lang, "Con", "With");
		public static string TrapSpotSkillName(TrapSpot skill, LanguageCode lang) => skill == TrapSpot.Investigation
			? T(lang, "Indagare", "Investigation")
			: T(lang, "Percezione", "Perception");
		public static string TrapSave(LanguageCode lang) => T(lang, "Tiro salvezza", "Saving throw");
		public static string TrapNoSave(LanguageCode lang) => T(lang, "Nessuno", "None");
		public static string TrapSaveDc(LanguageCode lang) => T(lang, "CD", "DC");
		public static string TrapDamage(LanguageCode lang) => T(lang, "Danni", "Damage");
		public static string TrapDamageType(LanguageCode lang) => T(lang, "Tipo di danno", "Damage type");
		public static string TrapHalf(LanguageCode lang) => T(lang, "Metà danni se superato", "Half damage on a success");
		public static string TrapCondition(LanguageCode lang) => T(lang, "Condizione se fallito", "Condition on a failure");
		public static string TrapStops(LanguageCode lang) => T(lang, "Ferma il movimento sulla prima casella", "Stops the move on its first cell");
		public static string TrapRevealOnSpring(LanguageCode lang) => T(lang, "Rivela la trappola ai giocatori quando scatta", "Reveal the trap to the players when it springs");
		public static string TrapInvalid(LanguageCode lang) => T(lang,
			"Controlla la trappola: CD da 1 a 40, danni come dadi (2d10) o numero.",
			"Check the trap: DCs from 1 to 40, damage as dice (2d10) or a number.");

		public static string TrapSprungTitle(LanguageCode lang) => T(lang, "Trappola scattata", "Trap sprung");
		public static string TrapSprung(string trap, string token, LanguageCode lang) => T(lang,
			$"{(string.IsNullOrWhiteSpace(trap) ? "Una trappola" : $"«{trap}»")} scatta su {token}!",
			$"{(string.IsNullOrWhiteSpace(trap) ? "A trap" : $"“{trap}”")} springs on {token}!");
		public static string TrapSaveWaiting(LanguageCode lang) => T(lang,
			"Il tiro salvezza con i danni già tirati ti aspetta nel pannello dei tiri salvezza.",
			"The saving throw, with its damage rolled, waits in the saves panel.");
		public static string TrapSpotDc(int dc, TrapSpot skill, LanguageCode lang) => T(lang,
			$"CD {dc} {TrapSpotSkillName(skill, lang)} per notarla",
			$"DC {dc} {TrapSpotSkillName(skill, lang)} to find it");
		public static string TrapReveal(LanguageCode lang) => T(lang, "Rivela", "Reveal");
		public static string TrapConditionOnFail(string condition, LanguageCode lang) => T(lang, $"se fallito: {condition}", $"on a failure: {condition}");
	}
}
