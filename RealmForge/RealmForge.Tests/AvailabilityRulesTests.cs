using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Text;

namespace RealmForge.Tests;

///	<summary>The search for the date of a session: its periods, the answers accepted, the deadline and its reminders.</summary>
public class AvailabilityRulesTests
{
	private static readonly DateTimeOffset Now = new(2027, 1, 2, 12, 0, 0, TimeSpan.Zero);
	private static readonly DateOnly Monday = new(2027, 1, 4);

	///	<summary>A week starts on Monday, a month on its first day.</summary>
	[Fact]
	public void APeriodIsAWholeWeekOrMonth()
	{
		Assert.Equal(Monday, AvailabilityRules.StartOf(new DateOnly(2027, 1, 10), false));
		Assert.Equal(Monday, AvailabilityRules.StartOf(Monday, false));
		Assert.Equal(new DateOnly(2027, 2, 1), AvailabilityRules.StartOf(new DateOnly(2027, 2, 28), true));
		Assert.Equal(new DateOnly(2027, 2, 28), AvailabilityRules.EndOf(new DateOnly(2027, 2, 1), true));

		var today = new DateOnly(2027, 1, 6);
		Assert.True(AvailabilityRules.CanAsk(Monday, false, today));
		Assert.False(AvailabilityRules.CanAsk(Monday.AddDays(1), false, today));
		Assert.False(AvailabilityRules.CanAsk(Monday.AddDays(-7), false, today));
		Assert.False(AvailabilityRules.CanAsk(new DateOnly(2029, 1, 1), true, today));
	}

	///	<summary>The period is said in the language of the reader.</summary>
	[Theory]
	[InlineData("2027-01-04", false, LanguageCode.It, "4–10 gennaio 2027")]
	[InlineData("2026-12-28", false, LanguageCode.It, "28 dicembre – 3 gennaio 2027")]
	[InlineData("2027-01-04", false, LanguageCode.En, "4–10 January 2027")]
	[InlineData("2027-02-01", true, LanguageCode.It, "febbraio 2027")]
	public void ThePeriodHasAName(string start, bool monthly, LanguageCode lang, string expected) =>
		Assert.Equal(expected, AvailabilityRules.PeriodName(DateOnly.Parse(start, System.Globalization.CultureInfo.InvariantCulture), monthly, lang));

	///	<summary>Only days of the period and real times are kept, in order; an empty day is left out.</summary>
	[Fact]
	public void OnlyTimesOfThePeriodAreKept()
	{
		var clean = AvailabilityRules.Clean(new Dictionary<string, List<AvailableSlotDto>>
		{
			["2027-01-05"] = [new(1200, 1440), new(600, 720, true)],
			["2027-01-06"] = []
		}, Monday, false);
		Assert.NotNull(clean);
		Assert.Equal(600, Assert.Single(clean).Value[0].Start);
		Assert.Equal(clean["2027-01-05"], AvailabilityRules.Read(AvailabilityRules.Write(clean))["2027-01-05"]);
		Assert.Empty(AvailabilityRules.Clean(null, Monday, false)!);

		foreach (var (day, slot) in new[]
		{
			("2027-01-11", new AvailableSlotDto(0, 60)), ("5/1/2027", new AvailableSlotDto(0, 60)), ("2027-01-05", new AvailableSlotDto(60, 60)),
			("2027-01-05", new AvailableSlotDto(-1, 60)), ("2027-01-05", new AvailableSlotDto(0, 1441))
		})
		{
			Assert.Null(AvailabilityRules.Clean(new Dictionary<string, List<AvailableSlotDto>> { [day] = [slot] }, Monday, false));
		}
	}

	///	<summary>Whoever is missing is reminded the day before and in the last hours, the masters when time is up: each once.</summary>
	[Fact]
	public void EachReminderOfTheDeadlineGoesOnce()
	{
		const AvailabilityReminders none = AvailabilityReminders.None;
		Assert.Equal(none, AvailabilityRules.Due(null, none, Now));
		Assert.Equal(none, AvailabilityRules.Due(Now.AddHours(30), none, Now));
		Assert.Equal(AvailabilityReminders.Day, AvailabilityRules.Due(Now.AddHours(23), none, Now));
		Assert.Equal(none, AvailabilityRules.Due(Now.AddHours(23), AvailabilityReminders.Day, Now));
		Assert.Equal(AvailabilityReminders.Hours, AvailabilityRules.Due(Now.AddHours(2), AvailabilityReminders.Day, Now));
		Assert.Equal(AvailabilityReminders.Over, AvailabilityRules.Due(Now, AvailabilityReminders.Day | AvailabilityReminders.Hours, Now));
		Assert.Equal(none, AvailabilityRules.Due(Now, AvailabilityReminders.Over, Now));
		//	A deadline of tonight has just been told: only the last hours remind of it
		Assert.Equal(none, AvailabilityRules.Due(Now.AddHours(8), AvailabilityRules.Covered(Now.AddHours(8), Now), Now));
		Assert.Equal(AvailabilityReminders.Hours, AvailabilityRules.Due(Now.AddHours(8), AvailabilityRules.Covered(Now.AddHours(8), Now), Now.AddHours(6)));
	}

	///	<summary>A name is tidied up; an empty or endless one is refused.</summary>
	[Fact]
	public void ANameIsTidiedUp()
	{
		Assert.Equal("Anna la Rossa", AvailabilityRules.CleanName("  Anna   la Rossa\n"));
		Assert.Null(AvailabilityRules.CleanName("   "));
		Assert.Null(AvailabilityRules.CleanName(new string('a', 41)));
	}

	///	<summary>After signing in one can go back to the search, and only there on the scheduler.</summary>
	[Fact]
	public void SigningInGoesBackToTheSearch()
	{
		Assert.NotNull(SignInReturn.Safe("scheduler/index.html?table=0123456789abcdef0123"));
		Assert.True(SignInReturn.IsOutsideApp("scheduler/index.html?table=0123456789abcdef0123"));
		Assert.False(SignInReturn.IsOutsideApp("campaigns/x"));
		Assert.Null(SignInReturn.Safe("scheduler/index.html?table=x&data=y"));
		Assert.Null(SignInReturn.Safe("scheduler/../account"));
	}
}
