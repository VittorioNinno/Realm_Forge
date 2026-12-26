using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the challenge calculator of the Homebrew statblocks.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Work out the challenge rating", in the reader's language.</summary>
		public static string CrCalcTitle(LanguageCode lang) => T(lang, "Calcola il grado di sfida", "Work out the challenge rating");

		///	<summary>
		///	The text "From hit points and armour class (above) and from the damage it deals…", in the reader's language.
		///	</summary>
		public static string CrCalcHint(LanguageCode lang) => T(lang,
			"Dai punti ferita e dalla classe armatura (qui sopra) e dai danni che infligge in un round, con il suo bonus d'attacco o la CD dei suoi tiri salvezza. Il risultato è una stima: provalo al tavolo e correggilo se serve.",
			"From the hit points and armour class (above) and from the damage it deals in a round, with its attack bonus or the DC of its saving throws. The result is an estimate: try it at the table and adjust it if needed.");

		///	<summary>The text "Damage per round", in the reader's language.</summary>
		public static string CrCalcDamage(LanguageCode lang) => T(lang, "Danni per round", "Damage per round");

		///	<summary>The text "It hits with", in the reader's language.</summary>
		public static string CrCalcOffense(LanguageCode lang) => T(lang, "Colpisce con", "It hits with");

		///	<summary>The text "Attack rolls", in the reader's language.</summary>
		public static string CrCalcAttack(LanguageCode lang) => T(lang, "Tiri per colpire", "Attack rolls");

		///	<summary>The text "Saving throws", in the reader's language.</summary>
		public static string CrCalcSave(LanguageCode lang) => T(lang, "Tiri salvezza", "Saving throws");

		///	<summary>The text "Attack bonus", in the reader's language.</summary>
		public static string CrCalcBonus(LanguageCode lang) => T(lang, "Bonus d'attacco", "Attack bonus");

		///	<summary>The text "Save DC", in the reader's language.</summary>
		public static string CrCalcDc(LanguageCode lang) => T(lang, "CD del tiro salvezza", "Save DC");

		///	<summary>The text "Resists bludgeoning, piercing and slashing", in the reader's language.</summary>
		public static string CrCalcResistant(LanguageCode lang) => T(lang, "Resiste a contundenti, perforanti e taglienti", "Resists bludgeoning, piercing and slashing");

		///	<summary>The text "Defensive", in the reader's language.</summary>
		public static string CrCalcDefensive(LanguageCode lang) => T(lang, "Difensivo", "Defensive");

		///	<summary>The text "Offensive", in the reader's language.</summary>
		public static string CrCalcOffensive(LanguageCode lang) => T(lang, "Offensivo", "Offensive");

		///	<summary>The text "Suggested CR", in the reader's language.</summary>
		public static string CrCalcSuggested(LanguageCode lang) => T(lang, "GS suggerito", "Suggested CR");

		///	<summary>The text "Use CR {cr}", with the rating, in the reader's language.</summary>
		public static string CrCalcApply(string rating, LanguageCode lang) => T(lang, $"Usa GS {rating}", $"Use CR {rating}");
	}
}
