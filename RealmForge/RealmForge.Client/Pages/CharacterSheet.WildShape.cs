using Microsoft.AspNetCore.Components;
using RealmForge.Client.Localization;
using RealmForge.Client.Services;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Pages
{
	///	<summary>
	///	The Wild Shape of a druid: the beasts it can take, the change (which spends a use) and the way back. The numbers of the
	///	form reach the whole sheet and the table through the calculator (WildShapeRules).
	///	</summary>
	public partial class CharacterSheet
	{
		[Inject] private MonsterDataService Beasts { get; set; } = default!;

		//	The list of beasts, read when the choice opens; null before
		private List<MonsterResponseDto>? beasts;
		private bool choosingBeast;
		private bool everyBeast;
		private string beastSearch = string.Empty;

		//	The beast looked at, with its whole statblock
		private MonsterDetailDto? beast;
		private Guid? beastLoading;

		//	The statblock of the form taken, when asked for
		private MonsterDetailDto? formStatblock;

		//	What happened to the form last
		private string? formNote;

		private int DruidLevel => computed?.ClassLevel("druid") ?? 0;
		private bool Moon => computed is not null && WildShapeRules.IsMoon(computed);
		private decimal MaxBeast => character is null ? 0 : WildShapeRules.MaxChallenge(character.Ruleset, DruidLevel, Moon);
		private ClassResource? ShapeResource => ClassResources.FirstOrDefault(r => r.Key == WildShapeRules.ResourceKey);

		//	2014: at level 20 the uses have no limit and there is no resource to spend
		private bool ShapeSpent => ShapeResource is { } resource && ResourceLeft(resource) == 0;

		private bool BeastFits(MonsterResponseDto m) => m.ChallengeRating <= MaxBeast;

		private List<MonsterResponseDto> ShownBeasts => (beasts ?? new())
			.Where(m => everyBeast || BeastFits(m))
			.Where(m => beastSearch.Trim().Length == 0 || m.Name.Contains(beastSearch.Trim(), StringComparison.CurrentCultureIgnoreCase))
			.OrderByDescending(m => m.ChallengeRating).ThenBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

		private async Task OpenBeastsAsync()
		{
			(choosingBeast, beast, formNote) = (true, null, null);
			if (beasts is null)
			{
				//	The bestiaries of both editions: a table of 2024 uses the beasts of 2014 where the new ones are missing
				var all = await Beasts.GetMonstersAsync(Lang);
				var own = character!.Ruleset;
				beasts = all.Where(m => m.Type == CreatureType.Beast && !m.IsNpc).GroupBy(m => m.Name.ToLowerInvariant())
					.SelectMany(g => g.Any(m => m.Ruleset == own) ? g.Where(m => m.Ruleset == own) : g).ToList();
			}
		}

		private async Task LookAtBeastAsync(Guid id)
		{
			if (beast?.Id == id)
			{
				beast = null;
				return;
			}
			beastLoading = id;
			beast = await Beasts.GetMonsterAsync(id, Lang);
			beastLoading = null;
		}

		private static bool Flies(MonsterDetailDto m) => HasWord(m.Text.Speed, "volare", "volo", "fly");

		private static bool Swims(MonsterDetailDto m) => HasWord(m.Text.Speed, "nuotare", "nuoto", "swim");

		private static bool HasWord(string text, params string[] words) => words.Any(w => text.Contains(w, StringComparison.OrdinalIgnoreCase));

		//	Why the beast is too early for this druid; null when it is not
		private string? TooEarly(MonsterDetailDto m) =>
			Flies(m) && !WildShapeRules.CanFly(DruidLevel) ? UiText.WildShapeTooEarly(true, Lang)
			: Swims(m) && !WildShapeRules.CanSwim(character!.Ruleset, DruidLevel) ? UiText.WildShapeTooEarly(false, Lang)
			: null;

		private void TakeForm(MonsterDetailDto m)
		{
			if (character is null || ShapeSpent)
			{
				return;
			}
			if (ShapeResource is { } resource)
			{
				Sheet.ResourceUses[resource.Key] = ResourceSpent(resource) + 1;
			}
			int Score(int index, int fallback) => m.Abilities.Count > index ? m.Abilities[index] : fallback;
			WildShapeRules.Take(Sheet, new WildShapeForm
			{
				MonsterId = m.Id, Name = m.Text.Name, ArmorClass = m.ArmorClass, HitPoints = m.HitPoints, Speed = m.Speed, SpeedText = m.Text.Speed,
				Strength = Score(0, 10), Dexterity = Score(1, 10), Constitution = Score(2, 10),
				Attacks = StatblockText.Entries(m.Text.Actions).Select(StatblockText.FormAttack).OfType<WildShapeAttack>().Take(WildShapeRules.MaxAttacks).ToList()
			}, character.Ruleset, DruidLevel, Moon);
			(choosingBeast, beast, formStatblock, formNote) = (false, null, null, null);
			Changed();
		}

		private void LeaveForm()
		{
			if (character is null)
			{
				return;
			}
			WildShapeRules.Leave(Sheet, character.Ruleset);
			formStatblock = null;
			Changed();
		}

		//	A form whose hit points ran out is taken off the sheet, wherever the damage came from
		private bool EndSpentForm()
		{
			if (character is null || !WildShapeRules.Over(Sheet, character.Ruleset) || Sheet.WildShape is not { } form)
			{
				return false;
			}
			WildShapeRules.Leave(Sheet, character.Ruleset);
			(formStatblock, formNote) = (null, UiText.WildShapeEnded(form.Name, Lang));
			return true;
		}

		private async Task ToggleStatblockAsync()
		{
			formStatblock = formStatblock is null && Sheet.WildShape is { } form ? await Beasts.GetMonsterAsync(form.MonsterId, Lang) : null;
		}
	}
}
