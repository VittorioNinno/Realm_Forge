using RealmForge.Shared.Campaigns;

namespace RealmForge.Domain.Entities
{
	///	<summary>
	///	The search for the date of the next session: the week or the month everyone is asked about, until when, and the
	///	link to answer from. One for each campaign: a new period starts over with the same link.
	///	</summary>
	public class CampaignAvailability
	{
		//	The campaign it belongs to (the primary key too)
		public Guid CampaignId { get; set; }

		//	The campaign it belongs to (navigation)
		public Campaign Campaign { get; set; } = null!;

		//	The secret part of the link: whoever has it can answer
		public string Token { get; set; } = string.Empty;

		//	A whole month, or a week from Monday to Sunday
		public bool Monthly { get; set; }

		//	The first day of the period
		public DateOnly StartsOn { get; set; }

		//	Until when it can be answered; null when there is no deadline
		public DateTimeOffset? DueAt { get; set; }

		//	The session created from the answers: the search is over
		public Guid? SessionId { get; set; }

		//	The reminders already sent
		public AvailabilityReminders Reminded { get; set; }

		//	When the masters last reminded by hand whoever is missing
		public DateTimeOffset? NudgedAt { get; set; }

		//	When the period was asked about
		public DateTimeOffset StartedAt { get; set; } = DateTimeOffset.UtcNow;

		//	The people who answered at least once, now or for an earlier period
		public List<CampaignAvailabilityAnswer> Answers { get; set; } = new();
	}

	///	<summary>When a person can play in the period asked about: a member of the campaign, or someone who only has the link.</summary>
	public class CampaignAvailabilityAnswer
	{
		//	The primary key
		public Guid Id { get; set; } = Guid.NewGuid();

		//	The search it answers
		public Guid CampaignId { get; set; }

		//	The account; null for someone who answered without signing in
		public string? UserId { get; set; }

		//	What the browser of someone without an account shows to change their answer; null for an account
		public string? Key { get; set; }

		//	The name given by someone without an account (an account has its nickname)
		public string Name { get; set; } = string.Empty;

		//	Whether they answered for the period asked about now
		public bool Answered { get; set; }

		//	The free times by day (see AvailabilityDays), as JSON
		public string Days { get; set; } = "{}";

		//	The minutes between UTC and their time in the period, as browsers give them (Rome in winter: -60)
		public int Offset { get; set; }

		//	When it was last changed
		public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
	}
}
