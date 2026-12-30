using RealmForge.Client.Components;
using RealmForge.Client.Localization;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Rolls the risks of the magic items: the number first, then the side of the coin that shows it, the same way on the
	///	sheet and at the table.
	///	</summary>
	public static class RiskRolls
	{
		///	<summary>
		///	What came out: the side of the coin (null: there was nothing to risk) and the roll to show, null when nothing had
		///	to be rolled because the risk always comes true.
		///	</summary>
		public sealed record Outcome(CoinFace? Face, DiceRollResult? Result);

		///	<summary>Rolls a risk of an item and counts this use.</summary>
		public static Outcome Roll(CharacterSheetState sheet, InventoryItem item, ItemRisk risk, string name, LanguageCode lang)
		{
			var chance = ItemRiskRules.ChanceNow(sheet, item, risk);
			ItemRiskRules.Count(sheet, item, risk);
			if (!ItemRiskRules.Rolls(risk, chance))
			{
				return new Outcome(chance > 0 ? CoinFace.Chaos : null, null);
			}
			var roll = DiceRandom.Roll(risk.Die);
			var face = ItemRiskRules.Judge(risk, chance, roll);
			var told = face switch
			{
				CoinFace.Chaos => What(risk, lang),
				CoinFace.Boon => UiText.RiskLucky(risk.BoonDice!, lang),
				_ => UiText.RiskNothing(lang)
			};
			var note = chance > 0 ? $"{told.TrimEnd('.')} · {UiText.RiskAgainst(chance, lang)}" : told;
			return new Outcome(face, new DiceRollResult($"{name} · {UiText.RiskWord(lang)}", new List<DieFace> { new(risk.Die, roll) }, 0, roll, note) { Coin = face });
		}

		///	<summary>
		///	Rolls a percentage that no item brings (a spell, a creature that calls another), told with the same coin; nothing is
		///	rolled when it cannot happen.
		///	</summary>
		public static Outcome Percent(string name, int chance, string broken, string calm, LanguageCode lang, int? rolled = null)
		{
			if (chance <= 0)
			{
				return new Outcome(null, null);
			}
			var roll = rolled ?? DiceRandom.Roll(100);
			var face = roll <= chance ? CoinFace.Chaos : CoinFace.Calm;
			var note = $"{(face == CoinFace.Chaos ? broken : calm).TrimEnd('.')} · {UiText.RiskAgainst(chance, lang)}";
			return new Outcome(face, new DiceRollResult($"{name} · {UiText.RiskWord(lang)}", new List<DieFace> { new(100, roll) }, 0, roll, note) { Coin = face });
		}

		///	<summary>Whether Slow (2014) holds a spell back: a d20, the high results are the bad ones.</summary>
		public static Outcome Delay(string name, LanguageCode lang)
		{
			var roll = DiceRandom.Roll(20);
			var face = roll >= SpellRiskRules.SlowDelayFrom ? CoinFace.Chaos : CoinFace.Calm;
			var note = $"{(face == CoinFace.Chaos ? UiText.SlowDelayed(lang) : UiText.SlowTold(lang).Calm)} · {UiText.SlowDelayRange(lang)}";
			return new Outcome(face, new DiceRollResult($"{name} · {UiText.RiskWord(lang)}", new List<DieFace> { new(20, roll) }, 0, roll, note) { Coin = face });
		}

		///	<summary>What happens when the risk comes true.</summary>
		public static string What(ItemRisk risk, LanguageCode lang) => risk.Text(lang) ?? UiText.RiskHappens(risk.Effect, lang);

		///	<summary>The roll as the log of a campaign takes it.</summary>
		public static NewCampaignRollDto ToDto(DiceRollResult roll, Guid? characterId) => new()
		{
			Label = roll.Label.Length > 120 ? roll.Label[..120] : roll.Label,
			CharacterId = characterId,
			Dice = roll.Dice.Select(d => new RollDieDto(d.Sides, d.Value, d.Dropped)).ToList(),
			Coin = roll.Coin,
			Modifier = roll.Modifier,
			Total = roll.Total,
			Note = roll.Note is { Length: > 200 } note ? note[..200] : roll.Note
		};
	}
}
