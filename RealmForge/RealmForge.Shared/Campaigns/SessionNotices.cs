using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Campaigns
{
	///	<summary>What the members of a campaign are told when the date of a session changes.</summary>
	public enum SessionNews
	{
		None = 0,
		Planned = 1,
		Moved = 2,
		Cancelled = 3
	}

	///	<summary>The reminders of a session: the day before and the last hour, each sent once.</summary>
	[Flags]
	public enum SessionReminders
	{
		None = 0,
		Day = 1,
		Hour = 2
	}

	///	<summary>When the members of a campaign are told about a session: a date set, moved or called off, and the reminders.</summary>
	public static class SessionNotices
	{
		//	How long before the start each reminder goes
		public static readonly TimeSpan DayBefore = TimeSpan.FromHours(24);

		//	The last hour, with some room for the check that runs every few minutes
		public static readonly TimeSpan HourBefore = TimeSpan.FromMinutes(65);

		///	<summary>What changed for the players between two versions of a session (nothing for a date already gone by).</summary>
		public static SessionNews News(DateTimeOffset? oldAt, CampaignSessionStatus oldStatus, DateTimeOffset? newAt, CampaignSessionStatus newStatus, DateTimeOffset now)
		{
			var wasOn = oldStatus == CampaignSessionStatus.Planned && oldAt is { } before && before > now;
			var isOn = newStatus == CampaignSessionStatus.Planned && newAt is { } after && after > now;
			if (isOn)
			{
				return !wasOn ? SessionNews.Planned : oldAt == newAt ? SessionNews.None : SessionNews.Moved;
			}
			return wasOn && (newStatus == CampaignSessionStatus.Cancelled || newAt is null) ? SessionNews.Cancelled : SessionNews.None;
		}

		///	<summary>The reminders a session no longer needs when its date is told now: the ones whose moment has already come.</summary>
		public static SessionReminders Covered(DateTimeOffset? at, DateTimeOffset now) => at is not { } start ? SessionReminders.None
			: start - now <= HourBefore ? SessionReminders.Day | SessionReminders.Hour
			: start - now <= DayBefore ? SessionReminders.Day
			: SessionReminders.None;

		///	<summary>The reminder to send now, if any; the last hour takes the place of the day before when both are due.</summary>
		public static SessionReminders Due(DateTimeOffset at, SessionReminders sent, DateTimeOffset now)
		{
			if (at <= now)
			{
				return SessionReminders.None;
			}
			if (at - now <= HourBefore)
			{
				return sent.HasFlag(SessionReminders.Hour) ? SessionReminders.None : SessionReminders.Hour;
			}
			return at - now <= DayBefore && !sent.HasFlag(SessionReminders.Day) ? SessionReminders.Day : SessionReminders.None;
		}

		///	<summary>A date the way it is said: "oggi alle 21:00", "domani alle 21:00", "venerdì 9 gennaio alle 21:00".</summary>
		public static string When(DateTimeOffset at, DateTimeOffset now, TimeZoneInfo zone, LanguageCode lang)
		{
			var local = TimeZoneInfo.ConvertTime(at, zone);
			var days = (local.Date - TimeZoneInfo.ConvertTime(now, zone).Date).Days;
			var time = local.ToString("HH:mm", CultureInfo.InvariantCulture);
			if (lang == LanguageCode.It)
			{
				var day = days == 0 ? "oggi" : days == 1 ? "domani" : $"{ItalianDays[(int)local.DayOfWeek]} {local.Day} {ItalianMonths[local.Month - 1]}";
				return $"{day} alle {time}";
			}
			var english = days == 0 ? "today" : days == 1 ? "tomorrow" : local.ToString("dddd d MMMM", CultureInfo.InvariantCulture);
			return $"{english} at {time}";
		}

		//	Written here: the server may run without the Italian culture
		private static readonly string[] ItalianDays = ["domenica", "lunedì", "martedì", "mercoledì", "giovedì", "venerdì", "sabato"];

		private static readonly string[] ItalianMonths =
			["gennaio", "febbraio", "marzo", "aprile", "maggio", "giugno", "luglio", "agosto", "settembre", "ottobre", "novembre", "dicembre"];
	}

	///	<summary>The webhook of a Discord channel, where a campaign tells about its sessions.</summary>
	public static partial class DiscordWebhook
	{
		//	The longest address accepted
		public const int MaxLength = 300;

		///	<summary>Whether an address is the webhook of a Discord channel: nothing else is ever called.</summary>
		public static bool IsValid(string? url) => url is { Length: > 0 and <= MaxLength } && Address().IsMatch(url);

		///	<summary>A name written by people, safe inside a Discord message: no formatting, no links.</summary>
		public static string Escape(string text) => Special().Replace(text.Replace('\n', ' ').Replace('\r', ' '), "\\$0");

		[GeneratedRegex(@"\Ahttps://(?:(?:ptb|canary)\.)?(?:discord|discordapp)\.com/api/webhooks/[0-9]{5,25}/[A-Za-z0-9_\-]{20,120}\z", RegexOptions.CultureInvariant)]
		private static partial Regex Address();

		[GeneratedRegex(@"[\\*_~`|>\[\]()#<@]")]
		private static partial Regex Special();
	}

	///	<summary>A session as an event of a calendar: a file any calendar opens, or a link that fills in Google Calendar.</summary>
	public static class SessionCalendar
	{
		//	How long a session lasts in the calendar
		public static readonly TimeSpan Length = TimeSpan.FromHours(4);

		///	<summary>The event as an iCalendar file: the same session keeps the same event when the file is opened again.</summary>
		public static string Ics(Guid sessionId, string title, string description, string link, DateTimeOffset at, DateTimeOffset updatedAt)
		{
			var lines = new List<string>
			{
				"BEGIN:VCALENDAR",
				"VERSION:2.0",
				"PRODID:-//RealmForge//Sessions//EN",
				"CALSCALE:GREGORIAN",
				"METHOD:PUBLISH",
				"BEGIN:VEVENT",
				$"UID:session-{sessionId:N}@realmforge",
				$"DTSTAMP:{Stamp(updatedAt)}",
				$"SEQUENCE:{Math.Max(0, updatedAt.ToUnixTimeSeconds() - 1_700_000_000)}",
				$"DTSTART:{Stamp(at)}",
				$"DTEND:{Stamp(at + Length)}",
				$"SUMMARY:{Escape(title)}",
				$"DESCRIPTION:{Escape(description)}",
				$"URL:{link}",
				"BEGIN:VALARM",
				"ACTION:DISPLAY",
				$"DESCRIPTION:{Escape(title)}",
				"TRIGGER:-PT1H",
				"END:VALARM",
				"END:VEVENT",
				"END:VCALENDAR"
			};
			return string.Concat(lines.Select(l => Fold(l) + "\r\n"));
		}

		///	<summary>The link that opens Google Calendar with the event filled in.</summary>
		public static string GoogleLink(string title, string description, DateTimeOffset at) =>
			"https://calendar.google.com/calendar/render?action=TEMPLATE"
			+ $"&text={Uri.EscapeDataString(title)}&dates={Stamp(at)}/{Stamp(at + Length)}&details={Uri.EscapeDataString(description)}";

		private static string Stamp(DateTimeOffset at) => at.UtcDateTime.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);

		private static string Escape(string text) =>
			text.Replace("\\", "\\\\").Replace(";", "\\;").Replace(",", "\\,").Replace("\r\n", "\\n").Replace("\n", "\\n").Replace("\r", string.Empty);

		//	A line holds 75 bytes at most: the rest goes on after a space, never cutting a character in two
		private static string Fold(string line)
		{
			var folded = new StringBuilder();
			var used = 0;
			foreach (var rune in line.EnumerateRunes())
			{
				if (used + rune.Utf8SequenceLength > 75)
				{
					folded.Append("\r\n ");
					used = 1;
				}
				folded.Append(rune.ToString());
				used += rune.Utf8SequenceLength;
			}
			return folded.ToString();
		}
	}
}
