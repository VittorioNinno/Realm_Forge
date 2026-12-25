using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the traps at the table: what a master sets on a trap, and the notice when one is sprung.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The text "Trap", in the reader's language.</summary>
		public static string ToolTrap(LanguageCode lang) => T(lang, "Trappola", "Trap");

		///	<summary>
		///	The hint "It springs when a creature enters its cells while the map is shown to the…", in the reader's
		///	language.
		///	</summary>
		public static string TrapHint(LanguageCode lang) => T(lang,
			"Scatta quando una creatura entra nelle sue caselle mentre la mappa è mostrata ai giocatori. Il nome è quello del gettone, lo stato (armata, scattata, disinnescata) in Stato.",
			"It springs when a creature enters its cells while the map is shown to the players. Its name is the token's, its state (armed, sprung, disarmed) under State.");

		///	<summary>The text "Master's notes", in the reader's language.</summary>
		public static string TrapNotes(LanguageCode lang) => T(lang, "Note del Master", "Master's notes");

		///	<summary>The label "DC to find it", in the reader's language.</summary>
		public static string TrapSpotDcLabel(LanguageCode lang) => T(lang, "CD per notarla", "DC to find it");

		///	<summary>The label "With", in the reader's language.</summary>
		public static string TrapSpotSkillLabel(LanguageCode lang) => T(lang, "Con", "With");

		///	<summary>
		///	The text "Investigation" when skill == TrapSpot.Investigation, else "Perception", with skill, in the
		///	reader's language.
		///	</summary>
		public static string TrapSpotSkillName(TrapSpot skill, LanguageCode lang) => skill == TrapSpot.Investigation
			? T(lang, "Indagare", "Investigation")
			: T(lang, "Percezione", "Perception");

		///	<summary>The text "Saving throw", in the reader's language.</summary>
		public static string TrapSave(LanguageCode lang) => T(lang, "Tiro salvezza", "Saving throw");

		///	<summary>The text "None", in the reader's language.</summary>
		public static string TrapNoSave(LanguageCode lang) => T(lang, "Nessuno", "None");

		///	<summary>The text "DC", in the reader's language.</summary>
		public static string TrapSaveDc(LanguageCode lang) => T(lang, "CD", "DC");

		///	<summary>The text "Damage", in the reader's language.</summary>
		public static string TrapDamage(LanguageCode lang) => T(lang, "Danni", "Damage");

		///	<summary>The text "Damage type", in the reader's language.</summary>
		public static string TrapDamageType(LanguageCode lang) => T(lang, "Tipo di danno", "Damage type");

		///	<summary>The text "Half damage on a success", in the reader's language.</summary>
		public static string TrapHalf(LanguageCode lang) => T(lang, "Metà danni se superato", "Half damage on a success");

		///	<summary>The text "Condition on a failure", in the reader's language.</summary>
		public static string TrapCondition(LanguageCode lang) => T(lang, "Condizione se fallito", "Condition on a failure");

		///	<summary>The text "Stops the move on its first cell", in the reader's language.</summary>
		public static string TrapStops(LanguageCode lang) => T(lang, "Ferma il movimento sulla prima casella", "Stops the move on its first cell");

		///	<summary>The text "Reveal the trap to the players when it springs", in the reader's language.</summary>
		public static string TrapRevealOnSpring(LanguageCode lang) => T(lang, "Rivela la trappola ai giocatori quando scatta", "Reveal the trap to the players when it springs");

		///	<summary>
		///	The text "Check the trap: DCs from 1 to 40, damage as dice (2d10) or a number.", in the reader's
		///	language.
		///	</summary>
		public static string TrapInvalid(LanguageCode lang) => T(lang,
			"Controlla la trappola: CD da 1 a 40, danni come dadi (2d10) o numero.",
			"Check the trap: DCs from 1 to 40, damage as dice (2d10) or a number.");

		///	<summary>The title "Trap sprung", in the reader's language.</summary>
		public static string TrapSprungTitle(LanguageCode lang) => T(lang, "Trappola scattata", "Trap sprung");

		///	<summary>
		///	The text "{“{trap}”} springs on {token}!", with trap and token, in the reader's language.
		///	</summary>
		public static string TrapSprung(string trap, string token, LanguageCode lang) => T(lang,
			$"{(string.IsNullOrWhiteSpace(trap) ? "Una trappola" : $"«{trap}»")} scatta su {token}!",
			$"{(string.IsNullOrWhiteSpace(trap) ? "A trap" : $"“{trap}”")} springs on {token}!");

		///	<summary>
		///	The text "The saving throw, with its damage rolled, waits in the saves panel.", in the reader's language.
		///	</summary>
		public static string TrapSaveWaiting(LanguageCode lang) => T(lang,
			"Il tiro salvezza con i danni già tirati ti aspetta nel pannello dei tiri salvezza.",
			"The saving throw, with its damage rolled, waits in the saves panel.");

		///	<summary>The text "DC {dc} {skill} to find it", with dc and skill, in the reader's language.</summary>
		public static string TrapSpotDc(int dc, TrapSpot skill, LanguageCode lang) => T(lang,
			$"CD {dc} {TrapSpotSkillName(skill, lang)} per notarla",
			$"DC {dc} {TrapSpotSkillName(skill, lang)} to find it");

		///	<summary>The text "Reveal", in the reader's language.</summary>
		public static string TrapReveal(LanguageCode lang) => T(lang, "Rivela", "Reveal");

		///	<summary>The text "on a failure: {condition}", with condition, in the reader's language.</summary>
		public static string TrapConditionOnFail(string condition, LanguageCode lang) => T(lang, $"se fallito: {condition}", $"on a failure: {condition}");
	}
}
