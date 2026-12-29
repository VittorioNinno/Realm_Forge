using System.Globalization;
using System.Text.Json;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Campaigns
{
	///	<summary>What was already said about a search for a date, each once.</summary>
	[Flags]
	public enum AvailabilityReminders
	{
		None = 0,

		//	To whoever is missing: the day before the deadline, and its last hours
		Day = 1,
		Hours = 2,

		//	To the masters: the deadline has come, or everyone answered
		Over = 4,
		Complete = 8
	}

	///	<summary>
	///	The search for the date of a session: the periods it can be about, the answers accepted and when whoever has not
	///	answered is reminded.
	///	</summary>
	public static class AvailabilityRules
	{
		//	The people without an account in one search, and the length of their names
		public const int MaxGuests = 20;
		public const int MaxName = 40;

		//	The free times in a day
		public const int MaxSlots = 24;
		public const int MinutesPerDay = 1440;

		//	How far ahead a period can be
		public const int MaxDaysAhead = 400;

		//	How long before the deadline each reminder goes
		public static readonly TimeSpan DayBefore = TimeSpan.FromHours(24);
		public static readonly TimeSpan HoursBefore = TimeSpan.FromHours(3);

		//	The masters can remind by hand again after this long
		public static readonly TimeSpan NudgeEvery = TimeSpan.FromMinutes(30);

		///	<summary>The first day of the period a day is in: its Monday, or the first of its month.</summary>
		public static DateOnly StartOf(DateOnly day, bool monthly) =>
			monthly ? new DateOnly(day.Year, day.Month, 1) : day.AddDays(-(((int)day.DayOfWeek + 6) % 7));

		///	<summary>The last day of a period.</summary>
		public static DateOnly EndOf(DateOnly start, bool monthly) => monthly ? start.AddMonths(1).AddDays(-1) : start.AddDays(6);

		///	<summary>Whether a period can be asked about: it is not over yet, and not too far away.</summary>
		public static bool CanAsk(DateOnly start, bool monthly, DateOnly today) =>
			start == StartOf(start, monthly) && EndOf(start, monthly) >= today.AddDays(-1) && start <= today.AddDays(MaxDaysAhead);

		///	<summary>
		///	The free times as they are kept: days of the period only, each with its times in order. Null when something is
		///	not a day of the period or not a time.
		///	</summary>
		public static Dictionary<string, List<AvailableSlotDto>>? Clean(IReadOnlyDictionary<string, List<AvailableSlotDto>>? days, DateOnly start, bool monthly)
		{
			var clean = new Dictionary<string, List<AvailableSlotDto>>();
			foreach (var (key, slots) in days ?? new Dictionary<string, List<AvailableSlotDto>>())
			{
				if (!DateOnly.TryParseExact(key, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
					|| day < start || day > EndOf(start, monthly) || slots is null || slots.Count > MaxSlots
					|| slots.Any(s => s is null || s.Start < 0 || s.End > MinutesPerDay || s.Start >= s.End))
				{
					return null;
				}
				if (slots.Count > 0)
				{
					clean[key] = slots.OrderBy(s => s.Start).ThenBy(s => s.End).ToList();
				}
			}
			return clean;
		}

		///	<summary>The free times written as JSON, and read back.</summary>
		public static string Write(Dictionary<string, List<AvailableSlotDto>> days) => JsonSerializer.Serialize(days, JsonSerializerOptions.Web);

		///	<summary>The free times read from JSON; none when it cannot be read.</summary>
		public static Dictionary<string, List<AvailableSlotDto>> Read(string? json)
		{
			try
			{
				return JsonSerializer.Deserialize<Dictionary<string, List<AvailableSlotDto>>>(json ?? "{}", JsonSerializerOptions.Web) ?? new();
			}
			catch (JsonException)
			{
				return new();
			}
		}

		///	<summary>The name of someone without an account as it is kept; null when it cannot be used.</summary>
		public static string? CleanName(string? name)
		{
			var text = string.Join(' ', (name ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
			return text.Length is > 0 and <= MaxName && !text.Any(char.IsControl) ? text : null;
		}

		///	<summary>The reminders a deadline no longer needs when it is told now: the ones whose moment has already come.</summary>
		public static AvailabilityReminders Covered(DateTimeOffset? due, DateTimeOffset now) => due is not { } at ? AvailabilityReminders.None
			: at - now <= HoursBefore ? AvailabilityReminders.Day | AvailabilityReminders.Hours
			: at - now <= DayBefore ? AvailabilityReminders.Day
			: AvailabilityReminders.None;

		///	<summary>What to tell now, if anything; the last hours take the place of the day before when both are due.</summary>
		public static AvailabilityReminders Due(DateTimeOffset? due, AvailabilityReminders sent, DateTimeOffset now)
		{
			if (due is not { } at)
			{
				return AvailabilityReminders.None;
			}
			if (at <= now)
			{
				return sent.HasFlag(AvailabilityReminders.Over) ? AvailabilityReminders.None : AvailabilityReminders.Over;
			}
			if (at - now <= HoursBefore)
			{
				return sent.HasFlag(AvailabilityReminders.Hours) ? AvailabilityReminders.None : AvailabilityReminders.Hours;
			}
			return at - now <= DayBefore && !sent.HasFlag(AvailabilityReminders.Day) ? AvailabilityReminders.Day : AvailabilityReminders.None;
		}

		///	<summary>A period the way it is said: "4–10 gennaio 2027", "28 dicembre – 3 gennaio 2027", "gennaio 2027".</summary>
		public static string PeriodName(DateOnly start, bool monthly, LanguageCode lang)
		{
			string Month(DateOnly d) => lang == LanguageCode.It ? ItalianMonths[d.Month - 1] : d.ToString("MMMM", CultureInfo.InvariantCulture);
			if (monthly)
			{
				return $"{Month(start)} {start.Year}";
			}
			var end = EndOf(start, false);
			return start.Month == end.Month ? $"{start.Day}–{end.Day} {Month(end)} {end.Year}" : $"{start.Day} {Month(start)} – {end.Day} {Month(end)} {end.Year}";
		}

		//	Written here: the server may run without the Italian culture
		private static readonly string[] ItalianMonths =
			["gennaio", "febbraio", "marzo", "aprile", "maggio", "giugno", "luglio", "agosto", "settembre", "ottobre", "novembre", "dicembre"];
	}
}
