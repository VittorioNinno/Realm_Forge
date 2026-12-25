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
		public static string CampaignTabSessions(LanguageCode lang) => T(lang, "Sessioni", "Sessions");
		public static string SessionsHint(bool manage, LanguageCode lang) => manage
			? T(lang, "Fissa la data, scrivi cosa devono sapere i giocatori e, dopo la serata, il riassunto. Le note del master restano dietro lo schermo.",
				"Set the date, write what the players should know and, after the game, the recap. The GM notes stay behind the screen.")
			: T(lang, "Le date, il programma e i riassunti delle serate, scritti dai master.", "Dates, plans and recaps of the games, written by the GMs.");
		public static string BtnNewSession(LanguageCode lang) => T(lang, "Nuova sessione", "New session");
		public static string SessionsCalendar(LanguageCode lang) => T(lang, "Trova una data", "Find a date");
		public static string SessionsCalendarHint(LanguageCode lang) => T(lang, "Apri il D&D Session Scheduler per accordarvi sulla data", "Open the D&D Session Scheduler to agree on a date");
		public static string SessionsEmpty(LanguageCode lang) => T(lang, "Ancora nessuna sessione.", "No sessions yet.");
		public static string SessionsKicker(LanguageCode lang) => T(lang, "Diario e programmazione", "Log and schedule");
		public static string SessionsEmptyHint(LanguageCode lang) => T(lang, "Crea una nuova sessione per fissare la prossima serata di gioco.", "Create a new session to set the next game night.");
		public static string SessionsNoneHere(LanguageCode lang) => T(lang, "Nessuna sessione con questo filtro.", "No session with this filter.");
		public static string SessionsHistory(int count, LanguageCode lang) => T(lang, $"Cronologia sessioni ({count})", $"Session history ({count})");
		public static string SessionFilter(string filter, LanguageCode lang) => filter switch
		{
			"planned" => T(lang, "In programma", "Planned"),
			"played" => T(lang, "Giocate", "Played"),
			_ => T(lang, "Tutte", "All")
		};
		public static string SessionTitlePlaceholder(LanguageCode lang) => T(lang, "es. L'imboscata fuori dalla locanda", "e.g. The ambush outside the inn");
		public static string SessionVisibleAll(LanguageCode lang) => T(lang, "Visibile a tutti", "Seen by everyone");
		public static string SessionMastersOnly(LanguageCode lang) => T(lang, "Solo master e co-master", "Masters and co-masters only");
		public static string SessionSummaryMake(LanguageCode lang) => T(lang, "Bozza dal tavolo", "Draft from the table");
		public static string SessionSummaryHint(LanguageCode lang) => T(lang,
			"Prepara un riepilogo con i tiri, i combattimenti, il tesoro e il diario della sessione: lo rivedi prima di aggiungerlo.",
			"Prepares a recap with the session's rolls, fights, treasure and journal: you review it before adding it.");
		public static string SessionSummaryFrom(LanguageCode lang) => T(lang, "Dalle", "From");
		public static string SessionSummaryTo(LanguageCode lang) => T(lang, "Alle", "To");
		public static string SessionSummaryAgain(LanguageCode lang) => T(lang, "Aggiorna", "Refresh");
		public static string SessionSummaryAdd(LanguageCode lang) => T(lang, "Aggiungi al riassunto", "Add to the recap");
		public static string SessionSummaryFailed(LanguageCode lang) => T(lang, "Non riesco a preparare la bozza per questo intervallo.", "The draft cannot be made for this span.");
		public static string SessionRecapLater(LanguageCode lang) => T(lang, "Puoi aggiornare il riassunto anche dopo la fine della sessione.", "You can update the recap after the session too.");
		public static string SessionNumber(int number, LanguageCode lang) => T(lang, $"Sessione {number}", $"Session {number}");
		public static string SessionTitle(LanguageCode lang) => T(lang, "Titolo (facoltativo)", "Title (optional)");
		public static string SessionWhen(LanguageCode lang) => T(lang, "Data e ora", "Date and time");
		public static string SessionNoDate(LanguageCode lang) => T(lang, "data da decidere", "date to be set");
		public static string SessionStatusLabel(LanguageCode lang) => T(lang, "Stato", "Status");
		public static string SessionStatusName(CampaignSessionStatus status, LanguageCode lang) => status switch
		{
			CampaignSessionStatus.Played => T(lang, "Giocata", "Played"),
			CampaignSessionStatus.Cancelled => T(lang, "Annullata", "Cancelled"),
			_ => T(lang, "In programma", "Planned")
		};
		public static string SessionPlan(LanguageCode lang) => T(lang, "Programma per i giocatori", "Plan for the players");
		public static string SessionPlanHint(LanguageCode lang) => T(lang, "Cosa portare, dove si gioca, a che punto riprende la storia…", "What to bring, where you play, where the story picks up…");
		public static string SessionRecap(LanguageCode lang) => T(lang, "Riassunto", "Recap");
		public static string SessionRecapHint(LanguageCode lang) => T(lang, "Cosa è successo: lo leggono tutti.", "What happened: everyone reads it.");
		public static string SessionMasterNotes(LanguageCode lang) => T(lang, "Note del master", "GM notes");
		public static string SessionMasterNotesHint(LanguageCode lang) => T(lang, "Solo per master e co-master.", "Masters and co-masters only.");
		public static string SessionNext(LanguageCode lang) => T(lang, "Prossima sessione", "Next session");
		public static string SessionUpdatedBy(string name, DateTimeOffset at, LanguageCode lang) => T(lang, $"Aggiornata da {name} il {FormatDate(at.ToLocalTime(), lang)}",
			$"Updated by {name} on {FormatDate(at.ToLocalTime(), lang)}");
		public static string SessionDeleteConfirm(LanguageCode lang) => T(lang, "Rimuovere la sessione? Il riassunto e le note andranno persi.", "Remove the session? Its recap and notes will be lost.");

		//	"sabato 14 novembre 2026, 21:00": days by hand, like the months
		private static readonly string[] DaysIt = ["domenica", "lunedì", "martedì", "mercoledì", "giovedì", "venerdì", "sabato"];
		private static readonly string[] DaysEn = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

		public static string FormatDateTime(DateTimeOffset utc, LanguageCode lang)
		{
			var local = utc.ToLocalTime();
			var day = lang == LanguageCode.It ? DaysIt[(int)local.DayOfWeek] : DaysEn[(int)local.DayOfWeek];
			return $"{day} {FormatDate(local, lang)}, {local.ToString("HH':'mm", System.Globalization.CultureInfo.InvariantCulture)}";
		}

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
		public static string CampaignTabRolls(LanguageCode lang) => T(lang, "Tiri", "Rolls");
		public static string RollsHint(LanguageCode lang) => T(lang,
			"Il tavolo dei dadi condiviso: qui compaiono i tiri di tutti, anche quelli fatti dalle schede dei personaggi della campagna.",
			"The shared dice table: everyone's rolls show here, including the ones made on the sheets of the campaign's characters.");
		public static string RollExpression(LanguageCode lang) => T(lang, "Dadi (es. 1d20+5, 2d6+3, 2d20kh1)", "Dice (e.g. 1d20+5, 2d6+3, 2d20kh1)");
		public static string RollLabel(LanguageCode lang) => T(lang, "Per cosa (facoltativo)", "What for (optional)");
		public static string RollAs(LanguageCode lang) => T(lang, "Tira come", "Roll as");
		public static string RollAsMe(LanguageCode lang) => T(lang, "Me stesso", "Myself");
		public static string RollDeletedAccount(LanguageCode lang) => T(lang, "Account eliminato", "Deleted account");
		public static string RollMyColor(LanguageCode lang) => T(lang, "Il tuo colore in questa campagna", "Your colour in this campaign");
		public static string BtnRoll(LanguageCode lang) => T(lang, "Tira", "Roll");
		public static string RollHidden(LanguageCode lang) => T(lang, "Dietro lo schermo", "Behind the screen");
		public static string RollHiddenBadge(LanguageCode lang) => T(lang, "nascosto", "hidden");
		public static string RollInvalid(LanguageCode lang) => T(lang, "Espressione non valida: usa ad esempio 1d20+5 o 2d6 + 1d4.", "Invalid expression: try for example 1d20+5 or 2d6 + 1d4.");
		public static string NavPinned(LanguageCode lang) => T(lang, "Fissati", "Pinned");
		public static string Pin(LanguageCode lang) => T(lang, "Fissa", "Pin");
		public static string Pinned(LanguageCode lang) => T(lang, "Fissata", "Pinned");
		public static string PinPage(LanguageCode lang) => T(lang, "Fissa questa pagina nella barra laterale", "Pin this page to the side menu");
		public static string Unpin(LanguageCode lang) => T(lang, "Togli dalla barra laterale", "Unpin from the side menu");
		public static string PinsFull(int max, LanguageCode lang) => T(lang, $"Al massimo {max} pagine fissate: togline una dalla barra laterale", $"At most {max} pinned pages: unpin one from the side menu");
		public static string ExportLog(LanguageCode lang) => T(lang, "Esporta registro", "Export log");
		public static string ExportSessionHint(LanguageCode lang) => T(lang, "Scarica la sessione e i tiri del suo giorno (Markdown)", "Download the session and the rolls of its day (Markdown)");
		public static string ExportRollsHint(LanguageCode lang) => T(lang, "Scarica tutti i tiri del registro (Markdown)", "Download every roll of the log (Markdown)");
		public static string ExportCsvHint(LanguageCode lang) => T(lang, "Scarica tutti i tiri del registro per un foglio di calcolo (CSV)", "Download every roll of the log for a spreadsheet (CSV)");
		public static string ExportSession(int number, LanguageCode lang) => T(lang, $"Sessione {number}", $"Session {number}");
		public static string ExportRollsTitle(LanguageCode lang) => T(lang, "Registro dei tiri", "Roll log");
		public static string ExportRolls(int count, LanguageCode lang) => T(lang, $"Tiri ({count})", $"Rolls ({count})");
		public static string ExportNoDate(LanguageCode lang) => T(lang, "La sessione non ha una data: i tiri non sono inclusi.", "The session has no date: the rolls are not included.");
		public static string ExportHidden(LanguageCode lang) => T(lang, "dietro lo schermo", "behind the screen");
		public static string[] ExportCsvHeader(LanguageCode lang) => lang == LanguageCode.It
			? new[] { "Data", "Ora", "Chi", "Tiro", "Espressione", "Dadi", "Modificatore", "Totale", "Nota", "Nascosto" }
			: new[] { "Date", "Time", "Who", "Roll", "Expression", "Dice", "Modifier", "Total", "Note", "Hidden" };
		public static string RollsEmpty(LanguageCode lang) => T(lang, "Ancora nessun tiro.", "No rolls yet.");
		public static string BtnClearRolls(LanguageCode lang) => T(lang, "Svuota il registro", "Clear the log");
		public static string RollsClearConfirm(LanguageCode lang) => T(lang, "Svuotare il registro dei tiri per tutti?", "Clear the dice log for everyone?");
		public static string RollTime(DateTimeOffset at, LanguageCode lang)
		{
			var local = at.ToLocalTime();
			return local.Date == DateTimeOffset.Now.Date ? $"{local.ToString("HH':'mm", System.Globalization.CultureInfo.InvariantCulture)}" : $"{FormatDate(local, lang)} {local.ToString("HH':'mm", System.Globalization.CultureInfo.InvariantCulture)}";
		}
		public static string DiceConsole(LanguageCode lang) => T(lang, "Console di lancio", "Roller");
		public static string DiceHiddenShort(LanguageCode lang) => T(lang, "Nascosto", "Hidden");
		public static string DiceResetShort(LanguageCode lang) => T(lang, "Azzera", "Reset");
		public static string DiceSynced(LanguageCode lang) => T(lang, "Sincronizzato in tempo reale", "Synced in real time");
		public static string DiceLocal(LanguageCode lang) => T(lang, "Tiri salvati solo in questo browser", "Rolls kept in this browser only");
		public static string DiceKeep(LanguageCode lang) => T(lang, "Mantieni i dadi", "Keep the dice");
		public static string DiceKeepHint(LanguageCode lang) => T(lang,
			"Dopo il tiro i dadi scelti restano: tira gli stessi quante volte vuoi (ad esempio quattro d6 separati) senza riselezionarli.",
			"After the roll the dice picked stay: roll the same ones as often as you like (say four separate d6) without picking them again.");
		public static string DicePageTitle(LanguageCode lang) => T(lang, "Vassoio dadi", "Dice tray");
		public static string DicePageSubtitle(LanguageCode lang) => T(lang,
			"Tiri liberi, per tutti e anche senza account: restano solo in questo browser.",
			"Free rolls, for everyone and even without an account: they stay in this browser only.");
		public static string DicePageSubtitleTable(LanguageCode lang) => T(lang,
			"Tavolo condiviso: compaiono qui tutti i tiri, inclusi quelli dalle schede dei personaggi.",
			"Shared table: every roll shows up here, including the ones from the character sheets.");
		public static string DiceLogTitleLocal(LanguageCode lang) => T(lang, "Cronologia dei tiri", "Roll history");
		public static string DiceHistoryTab(int count, LanguageCode lang) => T(lang, $"Cronologia ({count})", $"History ({count})");
		public static string DiceClearHistory(LanguageCode lang) => T(lang, "Pulisci cronologia", "Clear history");
		public static string DiceEmptyHint(LanguageCode lang) => T(lang,
			"Scegli uno o più dadi nella console e premi Lancia: i risultati compaiono qui.",
			"Pick one or more dice in the console and press Roll: the results show up here.");
		public static string DiceLastRoll(LanguageCode lang) => T(lang, "Ultimo tiro", "Last roll");
		public static string DiceWhere(LanguageCode lang) => T(lang, "Dove tirare", "Where to roll");
		public static string DiceFree(LanguageCode lang) => T(lang, "Tiri liberi (solo in questo browser)", "Free rolls (this browser only)");
		public static string BtnClearAll(LanguageCode lang) => T(lang, "Svuota tutto", "Clear all");
		public static string CardMinimize(LanguageCode lang) => T(lang, "Riduci", "Minimize");
		public static string CardExpand(LanguageCode lang) => T(lang, "Espandi", "Expand");
		public static string DiceReset(LanguageCode lang) => T(lang, "Azzera selezione", "Clear selection");
		public static string DiceVisibility(LanguageCode lang) => T(lang, "Visibilità del tiro", "Roll visibility");
		public static string DicePublic(LanguageCode lang) => T(lang, "Pubblico", "Public");
		public static string DicePick(LanguageCode lang) => T(lang, "Seleziona i dadi", "Pick the dice");
		public static string DicePickHint(LanguageCode lang) => T(lang, "Clic per aggiungere un dado, clic destro per toglierlo", "Click to add a die, right click to remove one");
		public static string DiceModifier(LanguageCode lang) => T(lang, "Modificatore", "Modifier");
		public static string DiceModifierShort(LanguageCode lang) => T(lang, "Mod", "Mod");
		public static string DiceMode(LanguageCode lang) => T(lang, "Modalità del d20", "d20 mode");
		public static string DiceFormula(LanguageCode lang) => T(lang, "Formula (modificabile)", "Formula (editable)");
		public static string DiceReasonHint(LanguageCode lang) => T(lang, "Es. Percezione, Iniziativa, Tiro salvezza…", "E.g. Perception, Initiative, Saving throw…");
		public static string[] DiceQuickReasons(LanguageCode lang) => lang == LanguageCode.It
			? new[] { "Iniziativa", "Percezione", "Tiro salvezza", "Attacco", "Danni" }
			: new[] { "Initiative", "Perception", "Saving throw", "Attack", "Damage" };
		public static string DiceRollButton(string expression, bool hidden, LanguageCode lang) =>
			T(lang, $"Lancia {expression}", $"Roll {expression}") + (hidden ? T(lang, " (nascosto)", " (hidden)") : string.Empty);
		public static string DiceLogTitle(LanguageCode lang) => T(lang, "Cronologia dei tiri al tavolo", "Rolls at the table");
		public static string DiceFilterAll(int count, LanguageCode lang) => T(lang, $"Tutti ({count})", $"All ({count})");
		public static string DiceFilterPlayers(LanguageCode lang) => T(lang, "Giocatori", "Players");
		public static string DiceFilterMaster(LanguageCode lang) => T(lang, "Master", "Master");
		public static string DiceFilterHidden(int count, LanguageCode lang) => T(lang, $"Solo nascosti ({count})", $"Hidden only ({count})");
		public static string DiceHiddenBadge(LanguageCode lang) => T(lang, "Nascosto dietro lo schermo", "Hidden behind the screen");
		public static string DiceNatural20(LanguageCode lang) => T(lang, "20 naturale", "Natural 20");
		public static string DiceNatural1(LanguageCode lang) => T(lang, "1 naturale", "Natural 1");
		public static string DiceReveal(LanguageCode lang) => T(lang, "Rivela al tavolo", "Show to the table");
		public static string DiceReroll(LanguageCode lang) => T(lang, "Ritira", "Roll again");
		public static string SheetRollShared(LanguageCode lang) => T(lang, "Condiviso con la campagna", "Shared with the campaign");
	}
}
