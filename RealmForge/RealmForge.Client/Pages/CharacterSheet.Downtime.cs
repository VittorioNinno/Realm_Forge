using RealmForge.Client.Localization;
using RealmForge.Shared.Characters;

namespace RealmForge.Client.Pages
{
	///	<summary>
	///	The downtime activities of the sheet: training, crafting, research and the rest, each with its days spent out of
	///	those it takes and what a day costs, paid from the purse at each day spent.
	///	</summary>
	public partial class CharacterSheet
	{
		//	The activity being written: a copy, saved on the sheet only when confirmed; null when the form is closed
		private DowntimeProject? downtimeDraft;

		//	The cost a day of the activity being written, in gold pieces (the form shows gold, the sheet keeps copper)
		private decimal downtimeGold;

		//	What the last day spent did (paid, or not enough coins)
		private string? downtimeNote;

		private List<DowntimeProject> Downtime => Sheet.Downtime ??= new List<DowntimeProject>();

		private void NewDowntime()
		{
			if (Downtime.Count >= DowntimeRules.MaxProjects)
			{
				downtimeNote = UiText.DowntimeTooMany(DowntimeRules.MaxProjects, Lang);
				return;
			}
			downtimeDraft = new DowntimeProject();
			SetDowntimeKind(DowntimeKind.Training);
			downtimeNote = null;
		}

		private void EditDowntime(DowntimeProject project)
		{
			downtimeDraft = new DowntimeProject
			{
				Id = project.Id, Kind = project.Kind, Name = project.Name, DaysDone = project.DaysDone, DaysNeeded = project.DaysNeeded,
				CopperPerDay = project.CopperPerDay, Notes = project.Notes
			};
			downtimeGold = project.CopperPerDay / 100m;
			downtimeNote = null;
		}

		//	A new kind starts from its usual days and cost
		private void SetDowntimeKind(DowntimeKind kind)
		{
			if (downtimeDraft is not { } draft)
			{
				return;
			}
			draft.Kind = kind;
			var (days, copper) = DowntimeRules.StartingPoint(kind);
			draft.DaysNeeded = days;
			downtimeGold = copper / 100m;
		}

		private void SaveDowntime()
		{
			if (downtimeDraft is not { } draft || string.IsNullOrWhiteSpace(draft.Name))
			{
				return;
			}
			draft.CopperPerDay = (int)Math.Round(Math.Max(0, downtimeGold) * 100);
			var cleaned = DowntimeRules.Clean(new[] { draft })[0];
			var index = Downtime.FindIndex(p => p.Id == cleaned.Id);
			if (index >= 0)
			{
				Downtime[index] = cleaned;
			}
			else
			{
				Downtime.Add(cleaned);
			}
			downtimeDraft = null;
			Changed();
		}

		private void DeleteDowntime(DowntimeProject project)
		{
			Downtime.RemoveAll(p => p.Id == project.Id);
			downtimeDraft = null;
			Changed();
		}

		//	Days spent on an activity, paid from the purse
		private void SpendDowntime(DowntimeProject project, int days)
		{
			var spent = DowntimeRules.Spend(project, Sheet.Coins ??= new CoinPurse(), days);
			downtimeNote = spent > 0
				? UiText.DowntimeSpent(project.Name, spent, project.CopperPerDay * spent, Lang)
				: DowntimeRules.Done(project) ? null : UiText.DowntimeNoCoins(Lang);
			if (spent > 0)
			{
				Changed();
			}
		}
	}
}
