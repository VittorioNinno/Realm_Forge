using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the awards of the evening (a session's rolls).</summary>
	public static partial class UiText
	{
		///	<summary>The text "Finishing blow", in the reader's language.</summary>
		public static string FinishingBlow(LanguageCode lang) => T(lang, "Colpo di Grazia", "Finishing blow");

		///	<summary>The text "Finishing blow · {damage} damage", with damage, in the reader's language.</summary>
		public static string FinishingBlowDamage(int damage, LanguageCode lang) => T(lang, $"Colpo di Grazia · {damage} danni", $"Finishing blow · {damage} damage");

		///	<summary>The text "Defeated", in the reader's language.</summary>
		public static string FallDefeated(LanguageCode lang) => T(lang, "Sconfitto", "Defeated");

		///	<summary>The text "Dying", in the reader's language.</summary>
		public static string FallDying(LanguageCode lang) => T(lang, "Morente", "Dying");

		///	<summary>The title "Awards of the evening", in the reader's language.</summary>
		public static string AwardsTitle(LanguageCode lang) => T(lang, "Premi della serata", "Awards of the evening");

		///	<summary>The hint "The awards of the session, from that day's rolls", in the reader's language.</summary>
		public static string AwardsHint(LanguageCode lang) => T(lang, "I premi della sessione, dai tiri di quel giorno", "The awards of the session, from that day's rolls");

		///	<summary>
		///	The text "No roll seen by everyone on the day of the session: no awards this time.", in the reader's
		///	language.
		///	</summary>
		public static string AwardsNone(LanguageCode lang) => T(lang, "Nessun tiro visibile a tutti nel giorno della sessione: niente premi, stavolta.", "No roll seen by everyone on the day of the session: no awards this time.");

		///	<summary>
		///	The text "The rolls the whole table saw on the day of the session count; a tie goes to…", in the reader's
		///	language.
		///	</summary>
		public static string AwardsFooter(LanguageCode lang) => T(lang, "Contano i tiri visibili a tutto il tavolo nel giorno della sessione; a parità vince chi c'è arrivato prima. Le medie del d20 servono almeno 5 d20 a testa, Mano Pesante 3 colpi a segno, Colpo di Grazia 2 colpi.", "The rolls the whole table saw on the day of the session count; a tie goes to whoever got there first. The d20 averages need at least 5 d20s each, Heavy Hand 3 hits that dealt damage, Finishing Blow 2 blows.");

		///	<summary>The name of each value of key, in the reader's language.</summary>
		public static string AwardName(string key, LanguageCode lang) => key switch
		{
			"nat20" => T(lang, "Baciato dalla fortuna", "Kissed by fortune"),
			"nat1" => T(lang, "Perseguitato dalla sfortuna", "Haunted by bad luck"),
			"sniper" => T(lang, "Cecchino", "Sharpshooter"),
			"jinx" => T(lang, "Sfortuna Cronica", "Chronic Bad Luck"),
			"heavy" => T(lang, "Mano Pesante", "Heavy Hand"),
			"finisher" => T(lang, "Colpo di Grazia", "Finishing Blow"),
			"biggest" => T(lang, "Il colpo della serata", "Roll of the night"),
			_ => T(lang, "Instancabile", "Tireless")
		};

		///	<summary>The text of each key of the award, in the reader's language.</summary>
		public static string AwardValue(SessionAward award, LanguageCode lang) => award.Key switch
		{
			"nat20" => T(lang, award.Value == 1 ? "1 venti naturale" : $"{award.Value:0} venti naturali", award.Value == 1 ? "1 natural 20" : $"{award.Value:0} natural 20s"),
			"nat1" => T(lang, award.Value == 1 ? "1 uno naturale" : $"{award.Value:0} uno naturali", award.Value == 1 ? "1 natural 1" : $"{award.Value:0} natural 1s"),
			"sniper" or "jinx" => T(lang, $"media d20: {award.Value:0.0}", $"d20 average: {award.Value:0.0}"),
			"heavy" => award.Detail is { Length: > 0 } hit ? T(lang, $"{award.Value:0} danni · {hit}", $"{award.Value:0} damage · {hit}") : T(lang, $"{award.Value:0} danni", $"{award.Value:0} damage"),
			"finisher" => T(lang, award.Value == 1 ? "1 colpo di grazia" : $"{award.Value:0} colpi di grazia", award.Value == 1 ? "1 finishing blow" : $"{award.Value:0} finishing blows"),
			"biggest" => award.Detail is { Length: > 0 } what ? $"{award.Value:0} · {what}" : $"{award.Value:0}",
			_ => T(lang, $"{award.Value:0} tiri", $"{award.Value:0} rolls")
		};
	}
}
