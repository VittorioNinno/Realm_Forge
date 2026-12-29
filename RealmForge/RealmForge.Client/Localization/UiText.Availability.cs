using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the search for the date of a session.</summary>
	public static partial class UiText
	{
		///	<summary>The title of the search for a date, in the reader's language.</summary>
		public static string AvailTitle(LanguageCode lang) => T(lang, "Trova la data", "Find the date");

		///	<summary>The title of a new search after a date was chosen, in the reader's language.</summary>
		public static string AvailNext(LanguageCode lang) => T(lang, "Trova la prossima data", "Find the next date");

		///	<summary>How the search works, in the reader's language.</summary>
		public static string AvailHint(LanguageCode lang) => T(lang, "Scegli il periodo e manda il link al gruppo: ognuno segna quando può e le risposte si salvano da sole, anche senza account. Il link resta sempre lo stesso.", "Choose the period and send the link to the group: everyone marks when they are free and the answers are saved by themselves, even without an account. The link always stays the same.");

		///	<summary>The label of the length of the period, in the reader's language.</summary>
		public static string AvailKind(LanguageCode lang) => T(lang, "Durata", "Length");

		///	<summary>A week, in the reader's language.</summary>
		public static string AvailWeek(LanguageCode lang) => T(lang, "Una settimana", "A week");

		///	<summary>A month, in the reader's language.</summary>
		public static string AvailMonth(LanguageCode lang) => T(lang, "Un mese", "A month");

		///	<summary>The label of the period, in the reader's language.</summary>
		public static string AvailPeriod(LanguageCode lang) => T(lang, "Periodo", "Period");

		///	<summary>The label of the deadline, in the reader's language.</summary>
		public static string AvailDue(LanguageCode lang) => T(lang, "Rispondere entro", "Answer by");

		///	<summary>What the deadline does, in the reader's language.</summary>
		public static string AvailDueHint(LanguageCode lang) => T(lang, "Chi non ha risposto riceve un promemoria il giorno prima e nelle ultime tre ore. Poi le risposte si chiudono e ti avvisiamo. Senza scadenza non partono promemoria automatici.", "Whoever has not answered gets a reminder the day before and in the last three hours. Then the answers close and you are told. Without a deadline no reminder goes by itself.");

		///	<summary>The button that asks about the period, in the reader's language.</summary>
		public static string AvailStart(LanguageCode lang) => T(lang, "Chiedi le disponibilità", "Ask when they are free");

		///	<summary>The button that saves the changes, in the reader's language.</summary>
		public static string AvailUpdate(LanguageCode lang) => T(lang, "Salva", "Save");

		///	<summary>A new period starts over, in the reader's language.</summary>
		public static string AvailNewPeriod(LanguageCode lang) => T(lang, "Con un periodo nuovo le risposte ripartono da zero.", "A new period starts the answers over.");

		///	<summary>The button that changes period or deadline, in the reader's language.</summary>
		public static string AvailEdit(LanguageCode lang) => T(lang, "Periodo e scadenza", "Period and deadline");

		///	<summary>The button to answer, in the reader's language.</summary>
		public static string AvailMine(LanguageCode lang) => T(lang, "Segna quando puoi", "Mark when you are free");

		///	<summary>The button to change an answer, in the reader's language.</summary>
		public static string AvailMineChange(LanguageCode lang) => T(lang, "Cambia le tue disponibilità", "Change when you are free");

		///	<summary>The button that opens the answers, in the reader's language.</summary>
		public static string AvailResults(LanguageCode lang) => T(lang, "Confronta le risposte", "Compare the answers");

		///	<summary>The button that shares on WhatsApp, in the reader's language.</summary>
		public static string AvailShare(LanguageCode lang) => T(lang, "Condividi su WhatsApp", "Share on WhatsApp");

		///	<summary>The button that reminds on WhatsApp, in the reader's language.</summary>
		public static string AvailNudgeWhatsApp(LanguageCode lang) => T(lang, "Ricorda su WhatsApp", "Remind on WhatsApp");

		///	<summary>The button that sends a reminder, in the reader's language.</summary>
		public static string AvailNudge(LanguageCode lang) => T(lang, "Ricorda a chi manca", "Remind who is missing");

		///	<summary>Who gets the reminder, in the reader's language.</summary>
		public static string AvailNudgeHint(LanguageCode lang) => T(lang, "Notifica sui dispositivi di chi l'ha attivata e messaggio nel canale Discord collegato", "A notification on the devices that turned it on and a message in the connected Discord channel");

		///	<summary>The reminder went, in the reader's language.</summary>
		public static string AvailNudged(LanguageCode lang) => T(lang, "Promemoria inviato.", "Reminder sent.");

		///	<summary>A reminder went a moment ago, in the reader's language.</summary>
		public static string AvailNudgeWait(LanguageCode lang) => T(lang, "Hai già inviato un promemoria da poco: riprova tra mezz'ora.", "You sent a reminder a moment ago: try again in half an hour.");

		///	<summary>The link was copied, in the reader's language.</summary>
		public static string AvailCopied(LanguageCode lang) => T(lang, "Link copiato.", "Link copied.");

		///	<summary>The button that copies the link, in the reader's language.</summary>
		public static string AvailCopy(LanguageCode lang) => T(lang, "Copia il link", "Copy the link");

		///	<summary>No deadline, in the reader's language.</summary>
		public static string AvailNoDue(LanguageCode lang) => T(lang, "Senza scadenza", "No deadline");

		///	<summary>The deadline has come, in the reader's language.</summary>
		public static string AvailOver(LanguageCode lang) => T(lang, "Tempo scaduto: per riaprire, sposta la scadenza.", "Time is up: to open it again, move the deadline.");

		///	<summary>The deadline has come, for the players, in the reader's language.</summary>
		public static string AvailOverPlayer(LanguageCode lang) => T(lang, "Tempo scaduto: ora il master sceglie la data.", "Time is up: now the master chooses the date.");

		///	<summary>The confirmation to delete the search, in the reader's language.</summary>
		public static string AvailDeleteConfirm(LanguageCode lang) => T(lang, "Elimini la ricerca con tutte le risposte? Il link già condiviso smette di funzionare.", "Delete the search and all its answers? The link already shared stops working.");

		///	<summary>Something did not work, in the reader's language.</summary>
		public static string AvailFailed(LanguageCode lang) => T(lang, "Non è andata: controlla che la scadenza sia nel futuro e prima della fine del periodo.", "It did not work: check that the deadline is in the future and before the end of the period.");

		///	<summary>Someone who has not answered, in the reader's language.</summary>
		public static string AvailNotAnswered(LanguageCode lang) => T(lang, "non ha ancora risposto", "has not answered yet");

		///	<summary>Someone who answered, in the reader's language.</summary>
		public static string AvailHasAnswered(LanguageCode lang) => T(lang, "ha risposto", "has answered");

		///	<summary>The new session comes from the answers, in the reader's language.</summary>
		public static string AvailFromAnswers(LanguageCode lang) => T(lang, "Data scelta dalle disponibilità del gruppo: conferma per avvisare tutti.", "Date chosen from the answers of the group: confirm to tell everyone.");

		///	<summary>How many answered, in the reader's language.</summary>
		public static string AvailCount(int answered, int total, LanguageCode lang) => T(lang, $"{answered} su {total} hanno risposto", $"{answered} of {total} answered");

		///	<summary>The deadline, in the reader's language.</summary>
		public static string AvailBy(DateTimeOffset due, LanguageCode lang) =>
			T(lang, "Entro ", "By ") + SessionNotices.When(due, DateTimeOffset.UtcNow, TimeZoneInfo.Local, lang);

		///	<summary>The button that takes a guest away, in the reader's language.</summary>
		public static string AvailRemoveGuest(string name, LanguageCode lang) => T(lang, $"Togli {name}", $"Remove {name}");

		///	<summary>The message that asks the group, ready for WhatsApp, in the reader's language.</summary>
		public static string AvailMessage(string campaign, CampaignAvailabilityDto search, string link, LanguageCode lang)
		{
			var period = AvailabilityRules.PeriodName(search.StartsOn, search.Monthly, lang);
			var by = search.DueAt is { } due ? SessionNotices.When(due, DateTimeOffset.UtcNow, TimeZoneInfo.Local, lang) : null;
			return T(lang,
				$"*{campaign}*: quando giochiamo?\nSegna le tue disponibilità per {period}{(by is null ? null : $" entro {by}")}:\n{link}",
				$"*{campaign}*: when do we play?\nMark when you are free for {period}{(by is null ? null : $" by {by}")}:\n{link}");
		}

		///	<summary>The message that reminds whoever is missing, ready for WhatsApp, in the reader's language.</summary>
		public static string AvailNudgeMessage(string campaign, CampaignAvailabilityDto search, string link, LanguageCode lang)
		{
			var period = AvailabilityRules.PeriodName(search.StartsOn, search.Monthly, lang);
			var by = search.DueAt is { } due ? SessionNotices.When(due, DateTimeOffset.UtcNow, TimeZoneInfo.Local, lang) : null;
			var missing = string.Join(", ", search.People.Where(p => !p.Answered).Select(p => p.Name));
			return T(lang,
				$"*{campaign}*: mancano ancora {missing}.\nSegnate le disponibilità per {period}{(by is null ? null : $", c'è tempo fino a {by}")}:\n{link}",
				$"*{campaign}*: still missing {missing}.\nMark when you are free for {period}{(by is null ? null : $", there is time until {by}")}:\n{link}");
		}
	}
}
