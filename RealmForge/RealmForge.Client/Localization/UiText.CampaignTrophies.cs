using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the campaign trophies and of the frames for the tokens they (and some account trophies) unlock.</summary>
	public static partial class UiText
	{
		///	<summary>The title "Campaign achievements", in the reader's language.</summary>
		public static string CampaignTrophiesTitle(LanguageCode lang) => T(lang, "Trofei di campagna", "Campaign achievements");

		///	<summary>
		///	The hint "They are earned by playing inside a campaign: each one has its own. The…", in the reader's
		///	language.
		///	</summary>
		public static string CampaignTrophiesHint(LanguageCode lang) => T(lang,
			"Si ottengono giocando dentro una campagna: ognuna ha i suoi. La campagna tutorial non conta mai.",
			"They are earned by playing inside a campaign: each one has its own. The tutorial campaign never counts.");

		///	<summary>
		///	The text "Join a campaign to start unlocking its achievements.", in the reader's language.
		///	</summary>
		public static string CampaignTrophiesNone(LanguageCode lang) => T(lang, "Entra in una campagna per iniziare a sbloccare i suoi trofei.", "Join a campaign to start unlocking its achievements.");

		///	<summary>The text "{earned} / {total} earned", with earned and total, in the reader's language.</summary>
		public static string CampaignTrophiesCount(int earned, int total, LanguageCode lang) => T(lang, $"{earned} / {total} ottenuti", $"{earned} / {total} earned");

		///	<summary>The text "Frame: {frame}", with frame, in the reader's language.</summary>
		public static string CampaignTrophyFrame(string frame, LanguageCode lang) => T(lang, $"Cornice: {TokenFrameName(frame, lang)}", $"Frame: {TokenFrameName(frame, lang)}");

		///	<summary>The text "Campaign trophy", in the reader's language.</summary>
		public static string CampaignTrophyOnly(LanguageCode lang) => T(lang, "Trofeo di campagna", "Campaign trophy");

		///	<summary>
		///	The title "Campaign achievement: {name} ({campaign})", with name and campaign, in the reader's language.
		///	</summary>
		public static string CampaignTrophyNoticeTitle(string name, string campaign, LanguageCode lang) => T(lang, $"Trofeo di campagna: {name} ({campaign})", $"Campaign achievement: {name} ({campaign})");

		///	<summary>The text "New frame unlocked: {frame}", with frame, in the reader's language.</summary>
		public static string FrameNoticeUnlocked(string frame, LanguageCode lang) => T(lang, $"Nuova cornice sbloccata: {TokenFrameName(frame, lang)}", $"New frame unlocked: {TokenFrameName(frame, lang)}");

		///	<summary>The name of each value of key, in the reader's language.</summary>
		public static string CampaignTrophyName(string key, LanguageCode lang) => key switch
		{
			"tpk-survivor" => T(lang, "Sopravvissuto al TPK", "TPK survivor"),
			"boss-slayer" => T(lang, "Sterminatore di Boss", "Boss slayer"),
			"mastermind" => T(lang, "Mente del Gruppo", "Party mastermind"),
			"veteran" => T(lang, "Veterano della Campagna", "Campaign veteran"),
			"finisher" => T(lang, "Colpo di Grazia", "Coup de grâce"),
			"lucky" => T(lang, "Favorito dalla Sorte", "Fortune's favourite"),
			_ => key
		};

		///	<summary>The goal of each value of key, in the reader's language.</summary>
		public static string CampaignTrophyGoal(string key, LanguageCode lang) => key switch
		{
			"tpk-survivor" => T(lang, "Il gruppo cade al completo (tutti i personaggi a 0 PF a fine scontro) e tu continui a giocare: fai altri 3 tiri.", "The whole party falls (every character at 0 HP when a fight ends) and you keep playing: make 3 more rolls."),
			"boss-slayer" => T(lang, "Vinci scontri con i tuoi personaggi lasciando a terra 3 mostri di grado di sfida 5 o più.", "Win fights with your characters leaving 3 monsters of challenge rating 5 or more down."),
			"mastermind" => T(lang, "Aggiungi 10 tra schede e fili alla bacheca delle indagini.", "Add 10 cards and strings to the investigation board."),
			"veteran" => T(lang, "Partecipa a 10 sessioni giocate in questa campagna.", "Take part in 10 played sessions in this campaign."),
			"finisher" => T(lang, "Metti a segno 10 colpi di grazia (colpi che portano il bersaglio a 0 PF) in questa campagna.", "Land 10 finishing blows (hits that take the target to 0 HP) in this campaign."),
			"lucky" => T(lang, "Ottieni 10 venti naturali in questa campagna.", "Roll 10 natural 20s in this campaign."),
			_ => string.Empty
		};

		//	Frames for the tokens
		public static string TokenFrameTitle(LanguageCode lang) => T(lang, "Cornice dei token", "Token frame");

		///	<summary>
		///	The hint "Pick among the frames you unlocked: everyone at the table sees it on your…", in the reader's
		///	language.
		///	</summary>
		public static string TokenFrameHint(LanguageCode lang) => T(lang,
			"Scegli tra le cornici sbloccate: la vedranno tutti al tavolo, sui tuoi personaggi.",
			"Pick among the frames you unlocked: everyone at the table sees it on your characters.");

		///	<summary>The text "None", in the reader's language.</summary>
		public static string TokenFrameNone(LanguageCode lang) => T(lang, "Nessuna", "None");

		///	<summary>The text "Locked", in the reader's language.</summary>
		public static string TokenFrameLocked(LanguageCode lang) => T(lang, "Bloccata", "Locked");

		///	<summary>The error "You cannot use this frame.", in the reader's language.</summary>
		public static string TokenFrameFailed(LanguageCode lang) => T(lang, "Non puoi usare questa cornice.", "You cannot use this frame.");

		///	<summary>The trophy that unlocks a token frame, in the reader's language; empty for an unknown frame.</summary>
		public static string TokenFrameUnlockedBy(string frame, LanguageCode lang)
		{
			var source = RealmForge.Shared.Campaigns.TokenFrames.Find(frame);
			return source?.AccountKey is { } account ? T(lang, $"Si sblocca col trofeo: {AchievementName(account, lang)}", $"Unlocked by the achievement: {AchievementName(account, lang)}")
				: source?.CampaignKey is { } campaign ? T(lang, $"Si sblocca col trofeo di campagna: {CampaignTrophyName(campaign, lang)}", $"Unlocked by the campaign achievement: {CampaignTrophyName(campaign, lang)}")
				: string.Empty;
		}

		///	<summary>The name of each value of frame, in the reader's language.</summary>
		public static string TokenFrameName(string? frame, LanguageCode lang) => frame switch
		{
			"runic-bronze" => T(lang, "Bronzo runico", "Runic bronze"),
			"royal-gold" => T(lang, "Oro reale", "Royal gold"),
			"arcane-flame" => T(lang, "Fiamma arcana", "Arcane flame"),
			"ancient-stone" => T(lang, "Pietra antica", "Ancient stone"),
			"dragon-scale" => T(lang, "Scaglie di drago", "Dragon scale"),
			_ => TokenFrameNone(lang)
		};
	}
}
