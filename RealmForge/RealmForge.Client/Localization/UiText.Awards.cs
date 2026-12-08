using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the awards of the evening (a session's rolls).</summary>
	public static partial class UiText
	{
		public static string AwardsTitle(LanguageCode lang) => T(lang, "Premi della serata", "Awards of the evening");
		public static string AwardsHint(LanguageCode lang) => T(lang, "I premi della sessione, dai tiri di quel giorno", "The awards of the session, from that day's rolls");
		public static string AwardsNone(LanguageCode lang) => T(lang, "Nessun tiro visibile a tutti nel giorno della sessione: niente premi, stavolta.", "No roll seen by everyone on the day of the session: no awards this time.");
		public static string AwardsFooter(LanguageCode lang) => T(lang, "Contano i tiri visibili a tutto il tavolo nel giorno della sessione; a parità vince chi c'è arrivato prima.", "The rolls the whole table saw on the day of the session count; a tie goes to whoever got there first.");
		public static string AwardName(string key, LanguageCode lang) => key switch
		{
			"nat20" => T(lang, "Baciato dalla fortuna", "Kissed by fortune"),
			"nat1" => T(lang, "Perseguitato dalla sfortuna", "Haunted by bad luck"),
			"hot" => T(lang, "Dadi roventi", "Red-hot dice"),
			"cold" => T(lang, "Dadi gelidi", "Ice-cold dice"),
			"biggest" => T(lang, "Il colpo della serata", "Roll of the night"),
			_ => T(lang, "Instancabile", "Tireless")
		};
		public static string AwardValue(SessionAward award, LanguageCode lang) => award.Key switch
		{
			"nat20" => T(lang, award.Value == 1 ? "1 venti naturale" : $"{award.Value:0} venti naturali", award.Value == 1 ? "1 natural 20" : $"{award.Value:0} natural 20s"),
			"nat1" => T(lang, award.Value == 1 ? "1 uno naturale" : $"{award.Value:0} uno naturali", award.Value == 1 ? "1 natural 1" : $"{award.Value:0} natural 1s"),
			"hot" or "cold" => T(lang, $"media d20: {award.Value:0.0}", $"d20 average: {award.Value:0.0}"),
			"biggest" => award.Detail is { Length: > 0 } what ? $"{award.Value:0} · {what}" : $"{award.Value:0}",
			_ => T(lang, $"{award.Value:0} tiri", $"{award.Value:0} rolls")
		};
	}
}
