using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Push;
using RealmForge.Api.Security;
using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Push;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	The search for the date of a session: who is expected to answer and who did, and the messages about it, on the
	///	devices of the members (each with the time of its account) and in the Discord channel of the campaign.
	///	</summary>
	public class AvailabilityDesk
	{
		private readonly RealmForgeDbContext _context;
		private readonly PushNotifier _push;
		private readonly DiscordNotifier _discord;
		private readonly IConfiguration _configuration;

		///	<summary>A desk on the database, the push notifications and Discord.</summary>
		public AvailabilityDesk(RealmForgeDbContext context, PushNotifier push, DiscordNotifier discord, IConfiguration configuration)
		{
			_context = context;
			_push = push;
			_discord = discord;
			_configuration = configuration;
		}

		///	<summary>Someone expected to answer: a member (with the account and the role) or a guest who has the link, and their answer.</summary>
		public sealed record Person(string Name, string? UserId, CampaignRole? Role, CampaignAvailabilityAnswer? Answer)
		{
			//	Whether they answered for the period asked about now
			public bool Answered => Answer is { Answered: true };

			///	<summary>The person as the others see them.</summary>
			public AvailabilityPersonDto ToDto() => new(Name, Answered, UserId is not null, UserId is null ? Answer?.Id : null);
		}

		///	<summary>
		///	Everyone the search waits for: the members, then the guests. A guest who gives the name of a member who has not
		///	answered from their account answers for them.
		///	</summary>
		public async Task<List<Person>> PeopleAsync(CampaignAvailability search)
		{
			var members = await _context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == search.CampaignId)
				.OrderBy(m => m.JoinedAt).Select(m => new { m.UserId, m.Role }).ToListAsync();
			var names = await PublicNames.LoadAsync(_context, members.Select(m => m.UserId));
			var guests = search.Answers.Where(a => a.UserId is null).OrderBy(a => a.UpdatedAt).ToList();
			var people = new List<Person>();
			foreach (var member in members)
			{
				var name = names.GetValueOrDefault(member.UserId, "?");
				var answer = search.Answers.FirstOrDefault(a => a.UserId == member.UserId);
				if (answer is not { Answered: true } && guests.FirstOrDefault(g => Same(g.Name, name)) is { } standIn)
				{
					guests.Remove(standIn);
					answer = standIn;
				}
				else
				{
					//	Answered from the account: an older answer with the same name, from another device, no longer counts
					guests.RemoveAll(g => Same(g.Name, name));
				}
				people.Add(new Person(name, member.UserId, member.Role, answer));
			}
			people.AddRange(guests.Select(g => new Person(g.Name, null, null, g)));
			return people;
		}

		///	<summary>The same name, whatever the capitals.</summary>
		public static bool Same(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

		///	<summary>The date chosen from the answers, while its session is there and still on.</summary>
		public async Task<DateTimeOffset?> ChosenAsync(CampaignAvailability search) => search.SessionId is { } id
			? await _context.CampaignSessions.AsNoTracking().Where(s => s.Id == id && s.Status != CampaignSessionStatus.Cancelled).Select(s => s.ScheduledAt).FirstOrDefaultAsync()
			: null;

		///	<summary>Tells the members that a period is asked about, except whoever asks.</summary>
		public async Task OpenedAsync(CampaignAvailability search, string byUserId)
		{
			if (search.Campaign.IsTutorial)
			{
				return;
			}
			var people = await PeopleAsync(search);
			await PushAsync(search, people.Where(p => p.UserId != byUserId && !p.Answered), (due, lang) => lang == LanguageCode.It
				? $"Quando giochiamo? Segna le tue disponibilità per {Period(search, lang)}{(due is null ? null : $", entro {due}")}."
				: $"When do we play? Mark when you are free for {Period(search, lang)}{(due is null ? null : $", by {due}")}.");
			//	Not waited for: the page never hangs on Discord (the notifier keeps its own errors)
			_ = ToDiscordAsync(search, search.Campaign.DiscordLanguage == LanguageCode.It
				? $"quando giochiamo? Segnate le disponibilità per {Period(search, LanguageCode.It)}"
				: $"when do we play? Mark when you are free for {Period(search, LanguageCode.En)}");
		}

		///	<summary>Reminds whoever has not answered, by name in the Discord channel; how many people are missing.</summary>
		public async Task<int> RemindAsync(CampaignAvailability search)
		{
			var missing = (await PeopleAsync(search)).Where(p => !p.Answered).ToList();
			if (missing.Count == 0 || search.Campaign.IsTutorial)
			{
				return missing.Count;
			}
			await PushAsync(search, missing, (due, lang) => lang == LanguageCode.It
				? $"Mancano le tue disponibilità per {Period(search, lang)}{(due is null ? null : $": c'è tempo fino a {due}")}."
				: $"You have not said when you are free for {Period(search, lang)}{(due is null ? null : $": there is time until {due}")}.");
			var names = string.Join(", ", missing.Select(p => DiscordWebhook.Escape(p.Name)));
			await ToDiscordAsync(search, search.Campaign.DiscordLanguage == LanguageCode.It
				? $"mancano ancora le disponibilità di {names} per {Period(search, LanguageCode.It)}"
				: $"{names} still have to say when they are free for {Period(search, LanguageCode.En)}");
			return missing.Count;
		}

		///	<summary>Tells the masters that they can choose: everyone answered, or the deadline has come.</summary>
		public async Task ReadyAsync(CampaignAvailability search)
		{
			if (search.Campaign.IsTutorial)
			{
				return;
			}
			var people = await PeopleAsync(search);
			var missing = people.Where(p => !p.Answered).Select(p => p.Name).ToList();
			await PushAsync(search, people.Where(p => p.Role is { } role && SessionRules.CanManageSessions(role)), (_, lang) => (missing.Count, lang) switch
			{
				(0, LanguageCode.It) => $"Hanno risposto tutti per {Period(search, lang)}: scegli la data.",
				(0, _) => $"Everyone answered for {Period(search, lang)}: choose the date.",
				(_, LanguageCode.It) => $"Tempo scaduto per {Period(search, lang)}: hanno risposto in {people.Count - missing.Count} su {people.Count}. Mancano: {string.Join(", ", missing)}.",
				_ => $"Time is up for {Period(search, lang)}: {people.Count - missing.Count} of {people.Count} answered. Missing: {string.Join(", ", missing)}."
			}, "&view=answers");
		}

		private static string Period(CampaignAvailability search, LanguageCode lang) => AvailabilityRules.PeriodName(search.StartsOn, search.Monthly, lang);

		//	On the devices of these people, each account with the deadline in its own zone; the newest message takes the place
		//	of the one before
		private async Task PushAsync(CampaignAvailability search, IEnumerable<Person> to, Func<string?, LanguageCode, string> text, string view = "")
		{
			var users = to.Select(p => p.UserId).OfType<string>().ToList();
			var zones = await _context.UserDiceStats.AsNoTracking().Where(s => users.Contains(s.UserId)).Select(s => new { s.UserId, s.TimeZone }).ToListAsync();
			var now = DateTimeOffset.UtcNow;
			foreach (var group in users.GroupBy(u => SessionAnnouncer.Zone(zones.FirstOrDefault(z => z.UserId == u)?.TimeZone)))
			{
				string? Due(LanguageCode lang) => search.DueAt is { } due ? SessionNotices.When(due, now, group.Key, lang) : null;
				_push.Notify(group, PushEvents.Sessions, (search.Campaign.Name, search.Campaign.Name),
					(text(Due(LanguageCode.It), LanguageCode.It), text(Due(LanguageCode.En), LanguageCode.En)),
					$"{Path(search)}{view}", $"availability-{search.CampaignId}");
			}
		}

		//	The page of the site that answers (the same address the link shared by the masters has)
		private static string Path(CampaignAvailability search) => $"scheduler/index.html?table={search.Token}";

		private Task ToDiscordAsync(CampaignAvailability search, string what)
		{
			var campaign = search.Campaign;
			if (campaign.DiscordWebhook is null)
			{
				return Task.CompletedTask;
			}
			var due = search.DueAt is { } at
				? campaign.DiscordLanguage == LanguageCode.It ? $", entro <t:{at.ToUnixTimeSeconds()}:F>" : $", by <t:{at.ToUnixTimeSeconds()}:F>"
				: string.Empty;
			var lines = new List<string> { $"**{DiscordWebhook.Escape(campaign.Name)}** · {what}{due}." };
			if (_configuration["Email:ClientBaseUrl"] is { Length: > 0 } site)
			{
				lines.Add($"<{site.TrimEnd('/')}/{Path(search)}>");
			}
			return _discord.SendAsync(campaign.DiscordWebhook, string.Join('\n', lines));
		}

		///	<summary>Sends the reminders of the deadlines due now; how many searches were told about.</summary>
		public async Task<int> RunAsync(DateTimeOffset now, CancellationToken stop = default)
		{
			var until = now + AvailabilityRules.DayBefore;
			//	A deadline gone by more than a day ago is old news (the API was off)
			var since = now - TimeSpan.FromDays(1);
			var searches = await _context.CampaignAvailabilities.Include(a => a.Campaign).Include(a => a.Answers)
				.Where(a => a.SessionId == null && a.DueAt > since && a.DueAt <= until && !a.Campaign.IsTutorial).ToListAsync(stop);
			var due = searches.Select(a => (Search: a, What: AvailabilityRules.Due(a.DueAt, a.Reminded, now))).Where(x => x.What != AvailabilityReminders.None).ToList();
			//	Marked before they go: after a restart nothing is sent twice
			foreach (var (search, what) in due)
			{
				search.Reminded |= what | (what == AvailabilityReminders.Over ? AvailabilityReminders.Day | AvailabilityReminders.Hours : AvailabilityRules.Covered(search.DueAt, now));
			}
			await _context.SaveChangesAsync(stop);
			foreach (var (search, what) in due)
			{
				if (what != AvailabilityReminders.Over)
				{
					await RemindAsync(search);
				}
				else if (!search.Reminded.HasFlag(AvailabilityReminders.Complete))
				{
					await ReadyAsync(search);
				}
			}
			return due.Count;
		}
	}
}
