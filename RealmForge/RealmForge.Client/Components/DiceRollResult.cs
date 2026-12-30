using RealmForge.Shared.Characters;
using RealmForge.Shared.Rules;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	One die of a roll: its number of sides, the face it landed on, and whether it was dropped (advantage, disadvantage, 4d6 drop lowest).
	///	</summary>
	public sealed record DieFace(int Sides, int Value, bool Dropped = false);

	///	<summary>
	///	A finished roll: the dice with their faces (a dropped die for advantage and disadvantage), the modifier and
	///	the total; the note says what it means (critical, success…).
	///	</summary>
	public sealed record DiceRollResult(string Label, List<DieFace> Dice, int Modifier, int Total, string? Note = null)
	{
		//	The coin that shows the roll in place of its die: the risk of a magic item
		public CoinFace? Coin { get; init; }

		//	The roll in one line: the label, the dice kept, the modifier and the total
		public string Text => $"{Label}: {string.Join(" + ", Dice.Where(d => !d.Dropped).Select(d => d.Value))}"
			+ (Modifier == 0 ? string.Empty : $" {CharacterMath.FormatModifier(Modifier)}") + $" = {Total}" + (Note is null ? string.Empty : $" · {Note}");
	}
}
