using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the quest log of a campaign.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Quests", in the reader's language.</summary>
		public static string CampaignTabQuests(LanguageCode lang) => T(lang, "Missioni", "Quests");

		///	<summary>
		///	The text "Keep the quests of the party: who gave them, the reward and the objectives to tick…", in the reader's
		///	language.
		///	</summary>
		public static string QuestsHintMaster(LanguageCode lang) => T(lang,
			"Annota le missioni del gruppo: chi le ha affidate, la ricompensa e gli obiettivi da spuntare. Una voce resta tale finché il gruppo non la accetta; i giocatori vedono solo le missioni visibili, mai le tue note.",
			"Keep the quests of the party: who gave them, the reward and the objectives to tick. A rumour stays one until the party takes it on; the players see only the shown quests, never your notes.");

		///	<summary>The text "The quests the party took on, with the objectives already reached.", in the reader's language.</summary>
		public static string QuestsHintPlayer(LanguageCode lang) => T(lang,
			"Le missioni raccolte dal gruppo, con gli obiettivi già raggiunti.",
			"The quests the party took on, with the objectives already reached.");

		///	<summary>The text "Open", in the reader's language.</summary>
		public static string QuestsOpen(LanguageCode lang) => T(lang, "Aperte", "Open");

		///	<summary>The text "Closed", in the reader's language.</summary>
		public static string QuestsClosed(LanguageCode lang) => T(lang, "Concluse", "Closed");

		///	<summary>The text "New quest", in the reader's language.</summary>
		public static string QuestNew(LanguageCode lang) => T(lang, "Nuova missione", "New quest");

		///	<summary>The text "Title (e.g. The dark lighthouse)", in the reader's language.</summary>
		public static string QuestTitle(LanguageCode lang) => T(lang, "Titolo (es. Il faro spento)", "Title (e.g. The dark lighthouse)");

		///	<summary>The text "Who gave it", in the reader's language.</summary>
		public static string QuestGiver(LanguageCode lang) => T(lang, "Chi l'ha affidata", "Who gave it");

		///	<summary>The text "Reward", in the reader's language.</summary>
		public static string QuestReward(LanguageCode lang) => T(lang, "Ricompensa", "Reward");

		///	<summary>The text "What it is about (Markdown)", in the reader's language.</summary>
		public static string QuestSummary(LanguageCode lang) => T(lang, "Di cosa si tratta (Markdown)", "What it is about (Markdown)");

		///	<summary>The text "Objectives", in the reader's language.</summary>
		public static string QuestObjectives(LanguageCode lang) => T(lang, "Obiettivi", "Objectives");

		///	<summary>The text "Objective", in the reader's language.</summary>
		public static string QuestObjective(LanguageCode lang) => T(lang, "Obiettivo", "Objective");

		///	<summary>The text "Add objective", in the reader's language.</summary>
		public static string QuestAddObjective(LanguageCode lang) => T(lang, "Aggiungi obiettivo", "Add objective");

		///	<summary>The text "Remove objective", in the reader's language.</summary>
		public static string QuestRemoveObjective(LanguageCode lang) => T(lang, "Togli obiettivo", "Remove objective");

		///	<summary>The text "Master's notes", in the reader's language.</summary>
		public static string QuestSecret(LanguageCode lang) => T(lang, "Note del master", "Master's notes");

		///	<summary>The text "Only you and the co-masters read them", in the reader's language.</summary>
		public static string QuestSecretHint(LanguageCode lang) => T(lang, "Solo tu e i co-master le leggete", "Only you and the co-masters read them");

		///	<summary>The text "No open quests.", in the reader's language.</summary>
		public static string QuestNoOpen(LanguageCode lang) => T(lang, "Nessuna missione aperta.", "No open quests.");

		///	<summary>The text "No closed quests.", in the reader's language.</summary>
		public static string QuestNoClosed(LanguageCode lang) => T(lang, "Nessuna missione conclusa.", "No closed quests.");

		///	<summary>The text "Take on the quest", in the reader's language.</summary>
		public static string QuestAccept(LanguageCode lang) => T(lang, "Accetta la missione", "Take on the quest");

		///	<summary>The text "Mark as completed", in the reader's language.</summary>
		public static string QuestComplete(LanguageCode lang) => T(lang, "Segna come completata", "Mark as completed");

		///	<summary>The text "Mark as failed", in the reader's language.</summary>
		public static string QuestFail(LanguageCode lang) => T(lang, "Segna come fallita", "Mark as failed");

		///	<summary>The text "Reopen", in the reader's language.</summary>
		public static string QuestReopen(LanguageCode lang) => T(lang, "Riapri", "Reopen");

		///	<summary>The text "That didn't work.", in the reader's language.</summary>
		public static string QuestFailedAction(LanguageCode lang) => T(lang, "Operazione non riuscita.", "That didn't work.");

		///	<summary>The name of a quest status, in the reader's language.</summary>
		public static string QuestStatusName(QuestStatus status, LanguageCode lang) => status switch
		{
			QuestStatus.Rumor => T(lang, "Voce", "Rumour"),
			QuestStatus.Completed => T(lang, "Completata", "Completed"),
			QuestStatus.Failed => T(lang, "Fallita", "Failed"),
			_ => T(lang, "In corso", "Under way")
		};

		///	<summary>The text "Given by: {name}", with the name, in the reader's language.</summary>
		public static string QuestGivenBy(string name, LanguageCode lang) => T(lang, $"Affidata da: {name}", $"Given by: {name}");

		///	<summary>The text "{done} of {total} objectives", with the counts, in the reader's language.</summary>
		public static string QuestDoneCount(int done, int total, LanguageCode lang) => T(lang, $"{done} di {total} obiettivi", $"{done} of {total} objectives");
	}
}
