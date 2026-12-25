using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the short effects counted in rounds of a fight (RoundTimers): the duration picker, the badge on the
	///	token, the chips of the initiative order, the notice and the log line when one ends.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The text "Duration", in the reader's language.</summary>
		public static string TimerDuration(LanguageCode lang) => T(lang, "Durata", "Duration");

		///	<summary>The text "Until removed", in the reader's language.</summary>
		public static string TimerLasting(LanguageCode lang) => T(lang, "Finché non tolta", "Until removed");

		///	<summary>The text "∞", the same in both languages.</summary>
		public static string TimerLastingShort(LanguageCode lang) => "∞";

		///	<summary>The text "1 round", in the reader's language.</summary>
		public static string TimerOneRound(LanguageCode lang) => T(lang, "1 round", "1 round");

		///	<summary>The text "1 minute", in the reader's language.</summary>
		public static string TimerOneMinute(LanguageCode lang) => T(lang, "1 minuto", "1 minute");

		///	<summary>The hint "1 minute = 10 rounds", in the reader's language.</summary>
		public static string TimerOneMinuteHint(LanguageCode lang) => T(lang, "1 minuto = 10 round", "1 minute = 10 rounds");

		///	<summary>The text "Rounds", in the reader's language.</summary>
		public static string TimerCustom(LanguageCode lang) => T(lang, "Round", "Rounds");

		///	<summary>The label "Number of rounds", in the reader's language.</summary>
		public static string TimerCustomLabel(LanguageCode lang) => T(lang, "Numero di round", "Number of rounds");

		//	"3 round" / "1 round"; short form on the badges
		public static string TimerRounds(int rounds, LanguageCode lang) => T(lang, $"{rounds} round", rounds == 1 ? "1 round" : $"{rounds} rounds");

		///	<summary>The text "{rounds}r", with rounds, in the reader's language.</summary>
		public static string TimerRoundsShort(int rounds, LanguageCode lang) => T(lang, $"{rounds}r", $"{rounds}r");

		//	The tooltip of a chip or a badge
		public static string TimerTitle(string name, int rounds, int total, LanguageCode lang) => T(lang,
			$"{name}: {rounds} round rimasti su {total}",
			$"{name}: {rounds} of {total} {(total == 1 ? "round" : "rounds")} left");

		///	<summary>
		///	The text "goes down at the start of {name}'s turn" when atStart, else "goes down at the end of {name}'s
		///	turn", with name and atStart, in the reader's language.
		///	</summary>
		public static string TimerAnchor(string name, bool atStart, LanguageCode lang) => atStart
			? T(lang, $"scala all'inizio del turno di {name}", $"goes down at the start of {name}'s turn")
			: T(lang, $"scala alla fine del turno di {name}", $"goes down at the end of {name}'s turn");

		///	<summary>The text "Timed effects", in the reader's language.</summary>
		public static string TimerBadge(LanguageCode lang) => T(lang, "Effetti a tempo", "Timed effects");

		//	The pop-up of a token: what it carries and how to start one
		public static string TimerActive(LanguageCode lang) => T(lang, "Effetti in corso", "Running effects");

		///	<summary>The text "End {name}", with name, in the reader's language.</summary>
		public static string TimerStop(string name, LanguageCode lang) => T(lang, $"Termina {name}", $"End {name}");

		///	<summary>
		///	The hint "Pick a duration before turning a condition on: it will run out with the…", in the reader's
		///	language.
		///	</summary>
		public static string TimerConditionHint(LanguageCode lang) => T(lang,
			"Scegli una durata prima di accendere una condizione: scadrà da sola con l'iniziativa.",
			"Pick a duration before turning a condition on: it will run out with the initiative.");

		///	<summary>The text "Effect, spell or feature", in the reader's language.</summary>
		public static string TimerEffectName(LanguageCode lang) => T(lang, "Effetto, incantesimo o privilegio", "Effect, spell or feature");

		///	<summary>The text "Start", in the reader's language.</summary>
		public static string TimerEffectAdd(LanguageCode lang) => T(lang, "Avvia", "Start");

		///	<summary>The text "Tied to the turn of", in the reader's language.</summary>
		public static string TimerTiedTo(LanguageCode lang) => T(lang, "Legato al turno di", "Tied to the turn of");

		///	<summary>The text "Target", in the reader's language.</summary>
		public static string TimerTiedTarget(LanguageCode lang) => T(lang, "Bersaglio", "Target");

		///	<summary>The text "Caster ({caster})", with caster, in the reader's language.</summary>
		public static string TimerTiedCaster(string caster, LanguageCode lang) => T(lang, $"Chi lancia ({caster})", $"Caster ({caster})");

		///	<summary>The text "Pick a duration in rounds.", in the reader's language.</summary>
		public static string TimerNeedsDuration(LanguageCode lang) => T(lang, "Scegli una durata in round.", "Pick a duration in rounds.");

		//	The notice on every table, and the browser notification when the tab is hidden
		public static string TimerEnded(string what, string who, LanguageCode lang) => T(lang, $"{what} termina su {who}", $"{what} ends on {who}");

		///	<summary>The title "Effect ended", in the reader's language.</summary>
		public static string TimerEndedTitle(LanguageCode lang) => T(lang, "Effetto terminato", "Effect ended");
	}
}
