using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the sessions of a campaign and of its shared dice log.
	///	</summary>
	public static partial class UiText
	{
		// ===== Sessions =====

		///	<summary>The text "Sessions", in the reader's language.</summary>
		public static string CampaignTabSessions(LanguageCode lang) => T(lang, "Sessioni", "Sessions");

		///	<summary>
		///	The hint "Set the date, write what the players should know and, after the game, the…" when manage, else
		///	"Dates, plans and recaps of the games, written by the GMs.", with manage, in the reader's language.
		///	</summary>
		public static string SessionsHint(bool manage, LanguageCode lang) => manage
			? T(lang, "Fissa la data, scrivi cosa devono sapere i giocatori e, dopo la serata, il riassunto. Le note del master restano dietro lo schermo.",
				"Set the date, write what the players should know and, after the game, the recap. The GM notes stay behind the screen.")
			: T(lang, "Le date, il programma e i riassunti delle serate, scritti dai master.", "Dates, plans and recaps of the games, written by the GMs.");

		///	<summary>The label of the button "New session", in the reader's language.</summary>
		public static string BtnNewSession(LanguageCode lang) => T(lang, "Nuova sessione", "New session");

		///	<summary>The text "Find a date", in the reader's language.</summary>
		public static string SessionsCalendar(LanguageCode lang) => T(lang, "Scheduler libero", "Free scheduler");

		///	<summary>
		///	The hint "Open the D&amp;D Session Scheduler to agree on a date", in the reader's language.
		///	</summary>
		public static string SessionsCalendarHint(LanguageCode lang) => T(lang, "Il D&D Session Scheduler senza campagna: codici e link da scambiarsi a mano", "The D&D Session Scheduler without a campaign: codes and links to exchange by hand");

		///	<summary>The text "Add to calendar" (a file any calendar opens), in the reader's language.</summary>
		public static string SessionToCalendar(LanguageCode lang) => T(lang, "Aggiungi al calendario", "Add to calendar");

		///	<summary>The hint of the calendar file, in the reader's language.</summary>
		public static string SessionToCalendarHint(LanguageCode lang) => T(lang,
			"Scarica un file che si apre con il calendario del telefono, Outlook o Apple Calendar",
			"Downloads a file that opens with the phone's calendar, Outlook or Apple Calendar");

		///	<summary>What the event of a session says in the calendar, in the reader's language.</summary>
		public static string SessionEventText(string campaign, string link, LanguageCode lang) => T(lang,
			$"Sessione della campagna {campaign}.\n{link}", $"Session of the campaign {campaign}.\n{link}");

		///	<summary>The text "Tell on Discord", in the reader's language.</summary>
		public static string DiscordTitle(LanguageCode lang) => T(lang, "Avvisi su Discord", "Notices on Discord");

		///	<summary>The state of the Discord channel, in the reader's language.</summary>
		public static string DiscordState(bool on, LanguageCode lang) => on ? T(lang, "Collegato", "Connected") : T(lang, "Non collegato", "Not connected");

		///	<summary>What the Discord notices are and how to get the webhook, in the reader's language.</summary>
		public static string DiscordHint(LanguageCode lang) => T(lang,
			"Quando fissi, sposti o annulli una sessione arriva un messaggio nel canale, e un promemoria il giorno prima. Su Discord apri le impostazioni del canale, poi Integrazioni, Webhook, Nuovo webhook, e copia qui il suo URL. Chi ha l'URL può scrivere nel canale: qui non viene più mostrato.",
			"When you set, move or call off a session a message goes to the channel, and a reminder the day before. On Discord open the settings of the channel, then Integrations, Webhooks, New Webhook, and copy its URL here. Whoever has the URL can write in the channel: it is never shown again here.");

		///	<summary>The label "Webhook URL", in the reader's language.</summary>
		public static string DiscordUrl(LanguageCode lang) => T(lang, "URL del webhook", "Webhook URL");

		///	<summary>The label "Language of the messages", in the reader's language.</summary>
		public static string DiscordLanguage(LanguageCode lang) => T(lang, "Lingua dei messaggi", "Language of the messages");

		///	<summary>The text "Connect", in the reader's language.</summary>
		public static string DiscordConnect(LanguageCode lang) => T(lang, "Collega e invia una prova", "Connect and send a test");

		///	<summary>The text "Disconnect", in the reader's language.</summary>
		public static string DiscordDisconnect(LanguageCode lang) => T(lang, "Scollega", "Disconnect");

		///	<summary>Why the channel was not connected, in the reader's language.</summary>
		public static string DiscordFailed(int? status, LanguageCode lang) => status switch
		{
			400 => T(lang, "Non sembra l'URL di un webhook di Discord: inizia con https://discord.com/api/webhooks/", "It does not look like the URL of a Discord webhook: it starts with https://discord.com/api/webhooks/"),
			422 => T(lang, "Discord ha rifiutato il messaggio di prova: controlla che il webhook esista ancora.", "Discord refused the test message: check that the webhook still exists."),
			_ => T(lang, "Operazione non riuscita: riprova.", "That did not work: try again.")
		};

		///	<summary>The text "Connected: the test message is in the channel.", in the reader's language.</summary>
		public static string DiscordDone(LanguageCode lang) => T(lang, "Collegato: il messaggio di prova è nel canale.", "Connected: the test message is in the channel.");

		///	<summary>The text of an empty list "No sessions yet.", in the reader's language.</summary>
		public static string SessionsEmpty(LanguageCode lang) => T(lang, "Ancora nessuna sessione.", "No sessions yet.");

		///	<summary>The text "Log and schedule", in the reader's language.</summary>
		public static string SessionsKicker(LanguageCode lang) => T(lang, "Diario e programmazione", "Log and schedule");

		///	<summary>The hint "Create a new session to set the next game night.", in the reader's language.</summary>
		public static string SessionsEmptyHint(LanguageCode lang) => T(lang, "Crea una nuova sessione per fissare la prossima serata di gioco.", "Create a new session to set the next game night.");

		///	<summary>The text "No session with this filter.", in the reader's language.</summary>
		public static string SessionsNoneHere(LanguageCode lang) => T(lang, "Nessuna sessione con questo filtro.", "No session with this filter.");

		///	<summary>The text "Session history ({count})", with count, in the reader's language.</summary>
		public static string SessionsHistory(int count, LanguageCode lang) => T(lang, $"Cronologia sessioni ({count})", $"Session history ({count})");

		///	<summary>The text of each value of filter, in the reader's language.</summary>
		public static string SessionFilter(string filter, LanguageCode lang) => filter switch
		{
			"planned" => T(lang, "In programma", "Planned"),
			"played" => T(lang, "Giocate", "Played"),
			_ => T(lang, "Tutte", "All")
		};

		///	<summary>The placeholder "e.g. The ambush outside the inn", in the reader's language.</summary>
		public static string SessionTitlePlaceholder(LanguageCode lang) => T(lang, "es. L'imboscata fuori dalla locanda", "e.g. The ambush outside the inn");

		///	<summary>The text "Seen by everyone", in the reader's language.</summary>
		public static string SessionVisibleAll(LanguageCode lang) => T(lang, "Visibile a tutti", "Seen by everyone");

		///	<summary>The text "Masters and co-masters only", in the reader's language.</summary>
		public static string SessionMastersOnly(LanguageCode lang) => T(lang, "Solo master e co-master", "Masters and co-masters only");

		///	<summary>The text "Draft from the table", in the reader's language.</summary>
		public static string SessionSummaryMake(LanguageCode lang) => T(lang, "Bozza dal tavolo", "Draft from the table");

		///	<summary>
		///	The hint "Prepares a recap with the session's rolls, fights, treasure and journal: you…", in the reader's
		///	language.
		///	</summary>
		public static string SessionSummaryHint(LanguageCode lang) => T(lang,
			"Prepara un riepilogo con i tiri, i combattimenti, il tesoro e il diario della sessione: lo rivedi prima di aggiungerlo.",
			"Prepares a recap with the session's rolls, fights, treasure and journal: you review it before adding it.");

		///	<summary>The text "From", in the reader's language.</summary>
		public static string SessionSummaryFrom(LanguageCode lang) => T(lang, "Dalle", "From");

		///	<summary>The text "To", in the reader's language.</summary>
		public static string SessionSummaryTo(LanguageCode lang) => T(lang, "Alle", "To");

		///	<summary>The text "Refresh", in the reader's language.</summary>
		public static string SessionSummaryAgain(LanguageCode lang) => T(lang, "Aggiorna", "Refresh");

		///	<summary>The text "Add to the recap", in the reader's language.</summary>
		public static string SessionSummaryAdd(LanguageCode lang) => T(lang, "Aggiungi al riassunto", "Add to the recap");

		///	<summary>The error "The draft cannot be made for this span.", in the reader's language.</summary>
		public static string SessionSummaryFailed(LanguageCode lang) => T(lang, "Non riesco a preparare la bozza per questo intervallo.", "The draft cannot be made for this span.");

		///	<summary>The text "You can update the recap after the session too.", in the reader's language.</summary>
		public static string SessionRecapLater(LanguageCode lang) => T(lang, "Puoi aggiornare il riassunto anche dopo la fine della sessione.", "You can update the recap after the session too.");

		///	<summary>The text "Session {number}", with number, in the reader's language.</summary>
		public static string SessionNumber(int number, LanguageCode lang) => T(lang, $"Sessione {number}", $"Session {number}");

		///	<summary>The title "Title (optional)", in the reader's language.</summary>
		public static string SessionTitle(LanguageCode lang) => T(lang, "Titolo (facoltativo)", "Title (optional)");

		///	<summary>The text "Date and time", in the reader's language.</summary>
		public static string SessionWhen(LanguageCode lang) => T(lang, "Data e ora", "Date and time");

		///	<summary>The text "date to be set", in the reader's language.</summary>
		public static string SessionNoDate(LanguageCode lang) => T(lang, "data da decidere", "date to be set");

		///	<summary>The label "Status", in the reader's language.</summary>
		public static string SessionStatusLabel(LanguageCode lang) => T(lang, "Stato", "Status");

		///	<summary>The name of each campaign session status, in the reader's language.</summary>
		public static string SessionStatusName(CampaignSessionStatus status, LanguageCode lang) => status switch
		{
			CampaignSessionStatus.Played => T(lang, "Giocata", "Played"),
			CampaignSessionStatus.Cancelled => T(lang, "Annullata", "Cancelled"),
			_ => T(lang, "In programma", "Planned")
		};

		///	<summary>The text "Plan for the players", in the reader's language.</summary>
		public static string SessionPlan(LanguageCode lang) => T(lang, "Programma per i giocatori", "Plan for the players");

		///	<summary>
		///	The hint "What to bring, where you play, where the story picks up…", in the reader's language.
		///	</summary>
		public static string SessionPlanHint(LanguageCode lang) => T(lang, "Cosa portare, dove si gioca, a che punto riprende la storia…", "What to bring, where you play, where the story picks up…");

		///	<summary>The text "Recap", in the reader's language.</summary>
		public static string SessionRecap(LanguageCode lang) => T(lang, "Riassunto", "Recap");

		///	<summary>The hint "What happened: everyone reads it.", in the reader's language.</summary>
		public static string SessionRecapHint(LanguageCode lang) => T(lang, "Cosa è successo: lo leggono tutti.", "What happened: everyone reads it.");

		///	<summary>The text "GM notes", in the reader's language.</summary>
		public static string SessionMasterNotes(LanguageCode lang) => T(lang, "Note del master", "GM notes");

		///	<summary>The hint "Masters and co-masters only.", in the reader's language.</summary>
		public static string SessionMasterNotesHint(LanguageCode lang) => T(lang, "Solo per master e co-master.", "Masters and co-masters only.");

		///	<summary>The text "Next session", in the reader's language.</summary>
		public static string SessionNext(LanguageCode lang) => T(lang, "Prossima sessione", "Next session");

		///	<summary>
		///	The text "Updated by {name} on {at.ToLocalTime}", with name and at, in the reader's language.
		///	</summary>
		public static string SessionUpdatedBy(string name, DateTimeOffset at, LanguageCode lang) => T(lang, $"Aggiornata da {name} il {FormatDate(at.ToLocalTime(), lang)}",
			$"Updated by {name} on {FormatDate(at.ToLocalTime(), lang)}");

		///	<summary>
		///	The confirmation "Remove the session? Its recap and notes will be lost.", in the reader's language.
		///	</summary>
		public static string SessionDeleteConfirm(LanguageCode lang) => T(lang, "Rimuovere la sessione? Il riassunto e le note andranno persi.", "Remove the session? Its recap and notes will be lost.");

		//	"sabato 14 novembre 2026, 21:00": days by hand, like the months
		private static readonly string[] DaysIt = ["domenica", "lunedì", "martedì", "mercoledì", "giovedì", "venerdì", "sabato"];
		private static readonly string[] DaysEn = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

		///	<summary>A date and time with the day of the week, in the reader's language and local time.</summary>
		public static string FormatDateTime(DateTimeOffset utc, LanguageCode lang)
		{
			var local = utc.ToLocalTime();
			var day = lang == LanguageCode.It ? DaysIt[(int)local.DayOfWeek] : DaysEn[(int)local.DayOfWeek];
			return $"{day} {FormatDate(local, lang)}, {local.ToString("HH':'mm", System.Globalization.CultureInfo.InvariantCulture)}";
		}

		///	<summary>How many days are left to a session ("today", "tomorrow", "in 3 days"), in the reader's language.</summary>
		public static string SessionCountdown(DateTimeOffset utc, LanguageCode lang)
		{
			var days = (utc.ToLocalTime().Date - DateTimeOffset.Now.Date).Days;
			return days switch
			{
				< 0 => string.Empty,
				0 => T(lang, "oggi", "today"),
				1 => T(lang, "domani", "tomorrow"),
				_ => T(lang, $"tra {days} giorni", $"in {days} days")
			};
		}

		// ===== Dice log =====

		///	<summary>The text "Rolls", in the reader's language.</summary>
		public static string CampaignTabRolls(LanguageCode lang) => T(lang, "Tiri", "Rolls");

		///	<summary>
		///	The hint "The shared dice table: everyone's rolls show here, including the ones made…", in the reader's
		///	language.
		///	</summary>
		public static string RollsHint(LanguageCode lang) => T(lang,
			"Il tavolo dei dadi condiviso: qui compaiono i tiri di tutti, anche quelli fatti dalle schede dei personaggi della campagna.",
			"The shared dice table: everyone's rolls show here, including the ones made on the sheets of the campaign's characters.");

		///	<summary>The text "Dice (e.g. 1d20+5, 2d6+3, 2d20kh1)", in the reader's language.</summary>
		public static string RollExpression(LanguageCode lang) => T(lang, "Dadi (es. 1d20+5, 2d6+3, 2d20kh1)", "Dice (e.g. 1d20+5, 2d6+3, 2d20kh1)");

		///	<summary>The label "What for (optional)", in the reader's language.</summary>
		public static string RollLabel(LanguageCode lang) => T(lang, "Per cosa (facoltativo)", "What for (optional)");

		///	<summary>The text "Roll as", in the reader's language.</summary>
		public static string RollAs(LanguageCode lang) => T(lang, "Tira come", "Roll as");

		///	<summary>The text "Myself", in the reader's language.</summary>
		public static string RollAsMe(LanguageCode lang) => T(lang, "Me stesso", "Myself");

		///	<summary>The text "Deleted account", in the reader's language.</summary>
		public static string RollDeletedAccount(LanguageCode lang) => T(lang, "Account eliminato", "Deleted account");

		///	<summary>The text "Your colour in this campaign", in the reader's language.</summary>
		public static string RollMyColor(LanguageCode lang) => T(lang, "Il tuo colore in questa campagna", "Your colour in this campaign");

		///	<summary>The label of the button "Roll", in the reader's language.</summary>
		public static string BtnRoll(LanguageCode lang) => T(lang, "Tira", "Roll");

		///	<summary>The text "Behind the screen", in the reader's language.</summary>
		public static string RollHidden(LanguageCode lang) => T(lang, "Dietro lo schermo", "Behind the screen");

		///	<summary>The text "hidden", in the reader's language.</summary>
		public static string RollHiddenBadge(LanguageCode lang) => T(lang, "nascosto", "hidden");

		///	<summary>
		///	The text "Invalid expression: try for example 1d20+5 or 2d6 + 1d4.", in the reader's language.
		///	</summary>
		public static string RollInvalid(LanguageCode lang) => T(lang, "Espressione non valida: usa ad esempio 1d20+5 o 2d6 + 1d4.", "Invalid expression: try for example 1d20+5 or 2d6 + 1d4.");

		///	<summary>The text "Pinned", in the reader's language.</summary>
		public static string NavPinned(LanguageCode lang) => T(lang, "Fissati", "Pinned");

		///	<summary>The text "Pin", in the reader's language.</summary>
		public static string Pin(LanguageCode lang) => T(lang, "Fissa", "Pin");

		///	<summary>The text "Pinned", in the reader's language.</summary>
		public static string Pinned(LanguageCode lang) => T(lang, "Fissata", "Pinned");

		///	<summary>The text "Pin this page to the side menu", in the reader's language.</summary>
		public static string PinPage(LanguageCode lang) => T(lang, "Fissa questa pagina nella barra laterale", "Pin this page to the side menu");

		///	<summary>The text "Unpin from the side menu", in the reader's language.</summary>
		public static string Unpin(LanguageCode lang) => T(lang, "Togli dalla barra laterale", "Unpin from the side menu");

		///	<summary>
		///	The text "At most {max} pinned pages: unpin one from the side menu", with max, in the reader's language.
		///	</summary>
		public static string PinsFull(int max, LanguageCode lang) => T(lang, $"Al massimo {max} pagine fissate: togline una dalla barra laterale", $"At most {max} pinned pages: unpin one from the side menu");

		///	<summary>The text "Export log", in the reader's language.</summary>
		public static string ExportLog(LanguageCode lang) => T(lang, "Esporta registro", "Export log");

		///	<summary>
		///	The hint "Download the session and the rolls of its day (Markdown)", in the reader's language.
		///	</summary>
		public static string ExportSessionHint(LanguageCode lang) => T(lang, "Scarica la sessione e i tiri del suo giorno (Markdown)", "Download the session and the rolls of its day (Markdown)");

		///	<summary>The hint "Download every roll of the log (Markdown)", in the reader's language.</summary>
		public static string ExportRollsHint(LanguageCode lang) => T(lang, "Scarica tutti i tiri del registro (Markdown)", "Download every roll of the log (Markdown)");

		///	<summary>
		///	The hint "Download every roll of the log for a spreadsheet (CSV)", in the reader's language.
		///	</summary>
		public static string ExportCsvHint(LanguageCode lang) => T(lang, "Scarica tutti i tiri del registro per un foglio di calcolo (CSV)", "Download every roll of the log for a spreadsheet (CSV)");

		///	<summary>The text "Session {number}", with number, in the reader's language.</summary>
		public static string ExportSession(int number, LanguageCode lang) => T(lang, $"Sessione {number}", $"Session {number}");

		///	<summary>The title "Roll log", in the reader's language.</summary>
		public static string ExportRollsTitle(LanguageCode lang) => T(lang, "Registro dei tiri", "Roll log");

		///	<summary>The text "Rolls ({count})", with count, in the reader's language.</summary>
		public static string ExportRolls(int count, LanguageCode lang) => T(lang, $"Tiri ({count})", $"Rolls ({count})");

		///	<summary>
		///	The text "The session has no date: the rolls are not included.", in the reader's language.
		///	</summary>
		public static string ExportNoDate(LanguageCode lang) => T(lang, "La sessione non ha una data: i tiri non sono inclusi.", "The session has no date: the rolls are not included.");

		///	<summary>The text "behind the screen", in the reader's language.</summary>
		public static string ExportHidden(LanguageCode lang) => T(lang, "dietro lo schermo", "behind the screen");

		///	<summary>The header of the CSV export of the dice log, in the reader's language.</summary>
		public static string[] ExportCsvHeader(LanguageCode lang) => lang == LanguageCode.It
			? new[] { "Data", "Ora", "Chi", "Tiro", "Espressione", "Dadi", "Modificatore", "Totale", "Nota", "Nascosto" }
			: new[] { "Date", "Time", "Who", "Roll", "Expression", "Dice", "Modifier", "Total", "Note", "Hidden" };

		///	<summary>The text of an empty list "No rolls yet.", in the reader's language.</summary>
		public static string RollsEmpty(LanguageCode lang) => T(lang, "Ancora nessun tiro.", "No rolls yet.");

		///	<summary>The label of the button "Clear the log", in the reader's language.</summary>
		public static string BtnClearRolls(LanguageCode lang) => T(lang, "Svuota il registro", "Clear the log");

		///	<summary>The confirmation "Clear the dice log for everyone?", in the reader's language.</summary>
		public static string RollsClearConfirm(LanguageCode lang) => T(lang, "Svuotare il registro dei tiri per tutti?", "Clear the dice log for everyone?");

		///	<summary>The time of a roll: only the hour today, the date and hour before, in local time.</summary>
		public static string RollTime(DateTimeOffset at, LanguageCode lang)
		{
			var local = at.ToLocalTime();
			return local.Date == DateTimeOffset.Now.Date ? $"{local.ToString("HH':'mm", System.Globalization.CultureInfo.InvariantCulture)}" : $"{FormatDate(local, lang)} {local.ToString("HH':'mm", System.Globalization.CultureInfo.InvariantCulture)}";
		}

		///	<summary>The text "Roller", in the reader's language.</summary>
		public static string DiceConsole(LanguageCode lang) => T(lang, "Console di lancio", "Roller");

		///	<summary>The text "Hidden", in the reader's language.</summary>
		public static string DiceHiddenShort(LanguageCode lang) => T(lang, "Nascosto", "Hidden");

		///	<summary>The text "Reset", in the reader's language.</summary>
		public static string DiceResetShort(LanguageCode lang) => T(lang, "Azzera", "Reset");

		///	<summary>The text "Synced in real time", in the reader's language.</summary>
		public static string DiceSynced(LanguageCode lang) => T(lang, "Sincronizzato in tempo reale", "Synced in real time");

		///	<summary>The text "Rolls kept in this browser only", in the reader's language.</summary>
		public static string DiceLocal(LanguageCode lang) => T(lang, "Tiri salvati solo in questo browser", "Rolls kept in this browser only");

		///	<summary>The text "Keep the dice", in the reader's language.</summary>
		public static string DiceKeep(LanguageCode lang) => T(lang, "Mantieni i dadi", "Keep the dice");

		///	<summary>
		///	The hint "After the roll the dice picked stay: roll the same ones as often as you like…", in the reader's
		///	language.
		///	</summary>
		public static string DiceKeepHint(LanguageCode lang) => T(lang,
			"Dopo il tiro i dadi scelti restano: tira gli stessi quante volte vuoi (ad esempio quattro d6 separati) senza riselezionarli.",
			"After the roll the dice picked stay: roll the same ones as often as you like (say four separate d6) without picking them again.");

		///	<summary>The title "Dice tray", in the reader's language.</summary>
		public static string DicePageTitle(LanguageCode lang) => T(lang, "Vassoio dadi", "Dice tray");

		///	<summary>
		///	The subtitle "Free rolls, for everyone and even without an account: they stay in this…", in the reader's
		///	language.
		///	</summary>
		public static string DicePageSubtitle(LanguageCode lang) => T(lang,
			"Tiri liberi, per tutti e anche senza account: restano solo in questo browser.",
			"Free rolls, for everyone and even without an account: they stay in this browser only.");

		///	<summary>
		///	The text "Shared table: every roll shows up here, including the ones from the…", in the reader's
		///	language.
		///	</summary>
		public static string DicePageSubtitleTable(LanguageCode lang) => T(lang,
			"Tavolo condiviso: compaiono qui tutti i tiri, inclusi quelli dalle schede dei personaggi.",
			"Shared table: every roll shows up here, including the ones from the character sheets.");

		///	<summary>The text "Roll history", in the reader's language.</summary>
		public static string DiceLogTitleLocal(LanguageCode lang) => T(lang, "Cronologia dei tiri", "Roll history");

		///	<summary>The text "History ({count})", with count, in the reader's language.</summary>
		public static string DiceHistoryTab(int count, LanguageCode lang) => T(lang, $"Cronologia ({count})", $"History ({count})");

		///	<summary>The text "Clear history", in the reader's language.</summary>
		public static string DiceClearHistory(LanguageCode lang) => T(lang, "Pulisci cronologia", "Clear history");

		///	<summary>
		///	The hint "Pick one or more dice in the console and press Roll: the results show up here.", in the
		///	reader's language.
		///	</summary>
		public static string DiceEmptyHint(LanguageCode lang) => T(lang,
			"Scegli uno o più dadi nella console e premi Lancia: i risultati compaiono qui.",
			"Pick one or more dice in the console and press Roll: the results show up here.");

		///	<summary>The text "Last roll", in the reader's language.</summary>
		public static string DiceLastRoll(LanguageCode lang) => T(lang, "Ultimo tiro", "Last roll");

		///	<summary>The text "Where to roll", in the reader's language.</summary>
		public static string DiceWhere(LanguageCode lang) => T(lang, "Dove tirare", "Where to roll");

		///	<summary>The text "Free rolls (this browser only)", in the reader's language.</summary>
		public static string DiceFree(LanguageCode lang) => T(lang, "Tiri liberi (solo in questo browser)", "Free rolls (this browser only)");

		///	<summary>The label of the button "Clear all", in the reader's language.</summary>
		public static string BtnClearAll(LanguageCode lang) => T(lang, "Svuota tutto", "Clear all");

		///	<summary>The text "Minimize", in the reader's language.</summary>
		public static string CardMinimize(LanguageCode lang) => T(lang, "Riduci", "Minimize");

		///	<summary>The text "Expand", in the reader's language.</summary>
		public static string CardExpand(LanguageCode lang) => T(lang, "Espandi", "Expand");

		///	<summary>The text "Clear selection", in the reader's language.</summary>
		public static string DiceReset(LanguageCode lang) => T(lang, "Azzera selezione", "Clear selection");

		///	<summary>The text "Roll visibility", in the reader's language.</summary>
		public static string DiceVisibility(LanguageCode lang) => T(lang, "Visibilità del tiro", "Roll visibility");

		///	<summary>The text "Public", in the reader's language.</summary>
		public static string DicePublic(LanguageCode lang) => T(lang, "Pubblico", "Public");

		///	<summary>The text "Pick the dice", in the reader's language.</summary>
		public static string DicePick(LanguageCode lang) => T(lang, "Seleziona i dadi", "Pick the dice");

		///	<summary>The hint "Click to add a die, right click to remove one", in the reader's language.</summary>
		public static string DicePickHint(LanguageCode lang) => T(lang, "Clic per aggiungere un dado, clic destro per toglierlo", "Click to add a die, right click to remove one");

		///	<summary>The text "Modifier", in the reader's language.</summary>
		public static string DiceModifier(LanguageCode lang) => T(lang, "Modificatore", "Modifier");

		///	<summary>The text "Mod", in the reader's language.</summary>
		public static string DiceModifierShort(LanguageCode lang) => T(lang, "Mod", "Mod");

		///	<summary>The text "d20 mode", in the reader's language.</summary>
		public static string DiceMode(LanguageCode lang) => T(lang, "Modalità del d20", "d20 mode");

		///	<summary>The text "Formula (editable)", in the reader's language.</summary>
		public static string DiceFormula(LanguageCode lang) => T(lang, "Formula (modificabile)", "Formula (editable)");

		///	<summary>The hint "E.g. Perception, Initiative, Saving throw…", in the reader's language.</summary>
		public static string DiceReasonHint(LanguageCode lang) => T(lang, "Es. Percezione, Iniziativa, Tiro salvezza…", "E.g. Perception, Initiative, Saving throw…");

		///	<summary>The quick reasons offered for a roll, in the reader's language.</summary>
		public static string[] DiceQuickReasons(LanguageCode lang) => lang == LanguageCode.It
			? new[] { "Iniziativa", "Percezione", "Tiro salvezza", "Attacco", "Danni" }
			: new[] { "Initiative", "Perception", "Saving throw", "Attack", "Damage" };

		///	<summary>The text "Roll {expression}", with expression and hidden, in the reader's language.</summary>
		public static string DiceRollButton(string expression, bool hidden, LanguageCode lang) =>
			T(lang, $"Lancia {expression}", $"Roll {expression}") + (hidden ? T(lang, " (nascosto)", " (hidden)") : string.Empty);

		///	<summary>The title "Rolls at the table", in the reader's language.</summary>
		public static string DiceLogTitle(LanguageCode lang) => T(lang, "Cronologia dei tiri al tavolo", "Rolls at the table");

		///	<summary>The text "All ({count})", with count, in the reader's language.</summary>
		public static string DiceFilterAll(int count, LanguageCode lang) => T(lang, $"Tutti ({count})", $"All ({count})");

		///	<summary>The text "Players", in the reader's language.</summary>
		public static string DiceFilterPlayers(LanguageCode lang) => T(lang, "Giocatori", "Players");

		///	<summary>The text "Master", in the reader's language.</summary>
		public static string DiceFilterMaster(LanguageCode lang) => T(lang, "Master", "Master");

		///	<summary>The text "Hidden only ({count})", with count, in the reader's language.</summary>
		public static string DiceFilterHidden(int count, LanguageCode lang) => T(lang, $"Solo nascosti ({count})", $"Hidden only ({count})");

		///	<summary>The text "Hidden behind the screen", in the reader's language.</summary>
		public static string DiceHiddenBadge(LanguageCode lang) => T(lang, "Nascosto dietro lo schermo", "Hidden behind the screen");

		///	<summary>The text "Natural 20", in the reader's language.</summary>
		public static string DiceNatural20(LanguageCode lang) => T(lang, "20 naturale", "Natural 20");

		///	<summary>The text "Natural 1", in the reader's language.</summary>
		public static string DiceNatural1(LanguageCode lang) => T(lang, "1 naturale", "Natural 1");

		///	<summary>The text "Show to the table", in the reader's language.</summary>
		public static string DiceReveal(LanguageCode lang) => T(lang, "Rivela al tavolo", "Show to the table");

		///	<summary>The text "Roll again", in the reader's language.</summary>
		public static string DiceReroll(LanguageCode lang) => T(lang, "Ritira", "Roll again");

		///	<summary>The text "Shared with the campaign", in the reader's language.</summary>
		public static string SheetRollShared(LanguageCode lang) => T(lang, "Condiviso con la campagna", "Shared with the campaign");
	}
}
