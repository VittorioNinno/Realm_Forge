using System.Globalization;
using System.Text;
using System.Text.Json;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	Writes the draft recap of a session from what happened at the table in a span of time: how long it lasted and who
	///	rolled, the fights (rounds, foes defeated), the rolls worth telling (natural 20s and 1s, the highest checks, the
	///	checks by kind), the treasure found and the journal pages written. Only what the players saw: hidden rolls,
	///	hidden foes and the masters' notes stay out. Plain Markdown, for the masters to review.
	///	</summary>
	public static class SessionSummary
	{
		private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

		///	<summary>
		///	A roll of the session as the summary lists it: who rolled, what for, the total and whether it was a natural 20 or 1.
		///	</summary>
		public sealed record Roll(string Name, string Label, int Total, bool Twenty, bool One, DateTimeOffset At);

		///	<summary>The draft recap of a session in Markdown, from what happened at the table between two times.</summary>
		public static string Write(CampaignSession session, DateTimeOffset from, DateTimeOffset to, TimeZoneInfo zone, LanguageCode lang,
			IReadOnlyList<CampaignRoll> rolls, IReadOnlyList<CampaignEncounter> encounters, IReadOnlyList<CampaignLoot> loot, IReadOnlyList<CampaignNote> journal, IReadOnlyList<string>? snapshots = null)
		{
			string T(string it, string en) => lang == LanguageCode.En ? en : it;
			var culture = CultureInfo.GetCultureInfo(lang == LanguageCode.En ? "en-GB" : "it-IT");
			string Time(DateTimeOffset at) => TimeZoneInfo.ConvertTime(at, zone).ToString("HH:mm", culture);
			string Day(DateTimeOffset at) => TimeZoneInfo.ConvertTime(at, zone).ToString(lang == LanguageCode.En ? "dddd d MMMM yyyy" : "dddd d MMMM yyyy", culture);

			var shown = rolls.Where(r => !r.Hidden).Select(Read).OrderBy(r => r.At).ToList();
			var md = new StringBuilder();
			md.AppendLine(T($"## Riepilogo dal tavolo — sessione {session.Number}", $"## Table recap — session {session.Number}"));
			md.AppendLine();

			if (shown.Count > 0)
			{
				var start = shown[0].At;
				var end = shown[^1].At;
				var minutes = (int)Math.Round((end - start).TotalMinutes);
				var length = minutes >= 60 ? $"{minutes / 60} h {minutes % 60:00} min" : $"{minutes} min";
				md.AppendLine(T($"*{Day(start)}, dalle {Time(start)} alle {Time(end)} ({length}) · {shown.Count} tiri*",
					$"*{Day(start)}, from {Time(start)} to {Time(end)} ({length}) · {shown.Count} rolls*"));
				var who = shown.GroupBy(r => r.Name).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} ({g.Count()})");
				md.AppendLine();
				md.AppendLine(T($"**Al tavolo:** {string.Join(", ", who)}", $"**At the table:** {string.Join(", ", who)}"));
				md.AppendLine();
			}
			else
			{
				md.AppendLine(T($"*Nessun tiro tra le {Time(from)} e le {Time(to)} del {Day(from)}.*", $"*No rolls between {Time(from)} and {Time(to)} on {Day(from)}.*"));
				md.AppendLine();
			}

			//	Fights: the encounters run in the span, with the rounds and the foes that fell
			var fights = encounters.Where(e => e.Status != EncounterStatus.Planned || e.Round > 0).OrderBy(e => e.UpdatedAt).ToList();
			if (fights.Count > 0)
			{
				md.AppendLine(T("### Combattimenti", "### Fights"));
				foreach (var e in fights)
				{
					var combatants = Combatants(e.Combatants).Where(c => !c.Hidden).ToList();
					var fallen = combatants.Where(c => c.Kind != CombatantKind.Character && c.MaxHp > 0 && c.Hp <= 0)
						.GroupBy(c => Plain(c.Name)).Select(g => g.Count() > 1 ? $"{g.Key} ×{g.Count()}" : g.Key).ToList();
					var down = combatants.Where(c => c.Kind == CombatantKind.Character && c.MaxHp > 0 && c.Hp <= 0).Select(c => c.Name).ToList();
					var line = new StringBuilder($"- **{e.Name}**");
					if (e.Round > 0)
					{
						line.Append(T($" · {e.Round} round", $" · {e.Round} round{(e.Round == 1 ? "" : "s")}"));
					}
					if (fallen.Count > 0)
					{
						line.Append(T($" · sconfitti: {string.Join(", ", fallen)}", $" · defeated: {string.Join(", ", fallen)}"));
					}
					if (down.Count > 0)
					{
						line.Append(T($" · a terra: {string.Join(", ", down)}", $" · down: {string.Join(", ", down)}"));
					}
					md.AppendLine(line.ToString());
				}
				md.AppendLine();
			}

			//	The rolls worth telling
			if (shown.Count > 0)
			{
				var twenties = shown.Where(r => r.Twenty).ToList();
				var ones = shown.Where(r => r.One).ToList();
				var best = shown.Where(r => r.Label.Length > 0).OrderByDescending(r => r.Total).Take(3).ToList();
				if (twenties.Count + ones.Count + best.Count > 0)
				{
					md.AppendLine(T("### Momenti da ricordare", "### Moments to remember"));
					foreach (var r in twenties)
					{
						md.AppendLine(T($"- 🎯 **{r.Name}**: 20 naturale{Of(r)} → {r.Total}", $"- 🎯 **{r.Name}**: natural 20{Of(r)} → {r.Total}"));
					}
					foreach (var r in ones)
					{
						md.AppendLine(T($"- 💀 **{r.Name}**: 1 naturale{Of(r)} → {r.Total}", $"- 💀 **{r.Name}**: natural 1{Of(r)} → {r.Total}"));
					}
					foreach (var r in best.Where(b => !b.Twenty))
					{
						md.AppendLine(T($"- **{r.Name}**: {r.Total}{Of(r)}", $"- **{r.Name}**: {r.Total}{Of(r)}"));
					}
					md.AppendLine();
				}

				//	The checks by kind: who rolled what for the same purpose
				var kinds = shown.Where(r => r.Label.Length > 0).GroupBy(r => r.Label, StringComparer.OrdinalIgnoreCase)
					.OrderByDescending(g => g.Count()).ThenBy(g => g.Key).Take(12).ToList();
				if (kinds.Count > 0)
				{
					md.AppendLine(T("### Prove e tiri", "### Checks and rolls"));
					foreach (var g in kinds)
					{
						var results = g.OrderByDescending(r => r.Total).Take(8).Select(r => $"{r.Name} {r.Total}");
						md.AppendLine($"- **{g.First().Label}** ({g.Count()}): {string.Join(", ", results)}");
					}
					md.AppendLine();
				}
			}

			if (loot.Count > 0)
			{
				md.AppendLine(T("### Tesoro trovato", "### Treasure found"));
				foreach (var item in loot.OrderBy(l => l.CreatedAt))
				{
					//	An unidentified free item is told by its look: its name is what it really is
					var name = item.Identified || item.EquipmentId is not null || item.MagicItemId is not null ? item.Name
						: item.Appearance.Length > 0 ? item.Appearance : T("Oggetto sconosciuto", "Unknown item");
					md.AppendLine(item.Quantity > 1 ? $"- {name} ×{item.Quantity}" : $"- {name}");
				}
				md.AppendLine();
			}

			if (journal.Count > 0)
			{
				md.AppendLine(T("### Diario", "### Journal"));
				foreach (var note in journal.OrderBy(n => n.UpdatedAt))
				{
					md.AppendLine($"- {(string.IsNullOrWhiteSpace(note.Title) ? T("(senza titolo)", "(untitled)") : note.Title)}");
				}
				md.AppendLine();
			}

			if (snapshots is { Count: > 0 })
			{
				//	The pictures themselves show in the session history and in the "previously on" of the next game
				md.AppendLine(T("### Istantanee del tavolo", "### Table snapshots"));
				foreach (var caption in snapshots)
				{
					md.AppendLine($"- {caption}");
				}
				md.AppendLine();
			}

			md.AppendLine(T("### Cosa è successo", "### What happened"));
			md.AppendLine(T("*Racconta qui la storia della serata: i tiri e i fatti qui sopra sono già pronti.*",
				"*Tell the story of the evening here: the rolls and facts above are ready.*"));
			return md.ToString().TrimEnd() + "\n";

			string Of(Roll r) => r.Label.Length > 0 ? T($" su {r.Label}", $" on {r.Label}") : string.Empty;
		}

		private static Roll Read(CampaignRoll r)
		{
			List<RollDieDto> dice;
			try
			{
				dice = JsonSerializer.Deserialize<List<RollDieDto>>(r.Dice, Json) ?? new();
			}
			catch (JsonException)
			{
				dice = new();
			}
			var d20s = dice.Where(d => d.Sides == 20 && !d.Dropped).ToList();
			var single = d20s.Count == 1;
			var label = string.IsNullOrWhiteSpace(r.Label) ? string.Empty : r.Label.Trim();
			return new Roll(string.IsNullOrWhiteSpace(r.CharacterName) ? r.Roller : r.CharacterName!, label, r.Total,
				single && d20s[0].Value == 20, single && d20s[0].Value == 1, r.CreatedAt);
		}

		private static List<EncounterCombatant> Combatants(string json)
		{
			try
			{
				return JsonSerializer.Deserialize<List<EncounterCombatant>>(json, Json) ?? new();
			}
			catch (JsonException)
			{
				return new();
			}
		}

		//	"Goblin 2" → "Goblin": numbered copies of a creature counted together
		private static string Plain(string name)
		{
			var trimmed = name.Trim();
			var space = trimmed.LastIndexOf(' ');
			return space > 0 && int.TryParse(trimmed[(space + 1)..], out _) ? trimmed[..space] : trimmed;
		}
	}
}
