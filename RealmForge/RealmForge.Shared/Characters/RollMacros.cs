using System.Text.RegularExpressions;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Shared.Characters;

///	<summary>
///	What a step of a macro rolls: dice written by the player, an ability check or saving throw, a skill check, an
///	attack of a weapon carried (to hit, then its damage), or the initiative.
///	</summary>
public enum MacroStepKind
{
	Dice = 1,
	Check = 2,
	Save = 3,
	Skill = 4,
	Attack = 5,
	Initiative = 6
}

///	<summary>
///	A roll button of the sheet made by the player ("Attack + Smite", "Stealth with advantage"): a name and the steps it
///	rolls one after the other, each going to the dice log like any roll of the sheet.
///	</summary>
public sealed class RollMacro
{
	//	The id of the macro on the sheet
	public Guid Id { get; set; } = Guid.NewGuid();

	//	The name on its button
	public string Name { get; set; } = string.Empty;

	//	The rolls, in order
	public List<MacroStep> Steps { get; set; } = new();
}

///	<summary>
///	One roll of a macro. Key is the ability (Strength…), the skill (Stealth…) or the inventory entry of the weapon, by
///	kind; Dice the expression of a Dice step, with the words of RollMacros; Mode the d20 roll (1 advantage, -1
///	disadvantage, 0 as the sheet is set); Label the name shown on the roll (empty: the name of what is rolled).
///	</summary>
public sealed class MacroStep
{
	//	What the step rolls
	public MacroStepKind Kind { get; set; } = MacroStepKind.Dice;

	//	The ability, skill or inventory entry rolled, by kind
	public string? Key { get; set; }

	//	The dice of a Dice step ("2d8", "1d20+DEX+PB")
	public string? Dice { get; set; }

	//	1 advantage, -1 disadvantage, 0 as the sheet is set
	public int Mode { get; set; }

	//	The name shown on the roll; empty for the name of what is rolled
	public string? Label { get; set; }

	//	For an attack: whether its damage is rolled after the attack roll
	public bool WithDamage { get; set; } = true;
}

///	<summary>
///	The rules of the macros: their limits, the cleaning of what a sheet sends, and the words a Dice step may use for the
///	numbers of the character (the ability modifiers in English or Italian, PB/BC for the proficiency bonus, LV/LIV for
///	the character level), replaced before rolling.
///	</summary>
public static partial class RollMacros
{
	//	The most macros a sheet keeps
	public const int MaxMacros = 20;

	//	The most steps a macro rolls
	public const int MaxSteps = 6;

	//	The longest name of a macro or label of a step
	public const int MaxName = 40;

	//	The longest dice expression of a step
	public const int MaxDice = 60;

	//	The words of the ability modifiers, English and Italian, with their ability
	private static readonly (string Word, AbilityScore Ability)[] AbilityWords =
	[
		("STR", AbilityScore.Strength), ("FOR", AbilityScore.Strength),
		("DEX", AbilityScore.Dexterity), ("DES", AbilityScore.Dexterity),
		("CON", AbilityScore.Constitution), ("COS", AbilityScore.Constitution),
		("INT", AbilityScore.Intelligence),
		("WIS", AbilityScore.Wisdom), ("SAG", AbilityScore.Wisdom),
		("CHA", AbilityScore.Charisma), ("CAR", AbilityScore.Charisma)
	];

	[GeneratedRegex(@"[A-Za-z]+")]
	private static partial Regex Word();

	[GeneratedRegex(@"([+-]?)\((-?\d+)\)")]
	private static partial Regex Wrapped();

	///	<summary>
	///	The expression of a Dice step with its words replaced by the numbers of the character; null when a word is unknown.
	///	</summary>
	public static string? Resolve(string? dice, Func<AbilityScore, int> modifier, int proficiency, int level)
	{
		if (string.IsNullOrWhiteSpace(dice))
		{
			return null;
		}
		var unknown = false;
		var text = Word().Replace(dice.Replace('−', '-').Replace(" ", string.Empty), m =>
		{
			var word = m.Value.ToUpperInvariant();
			if (word is "D" or "KH" or "KL")
			{
				return m.Value.ToLowerInvariant();
			}
			if (word is "PB" or "BC")
			{
				return proficiency.ToString(System.Globalization.CultureInfo.InvariantCulture);
			}
			if (word is "LV" or "LIV")
			{
				return level.ToString(System.Globalization.CultureInfo.InvariantCulture);
			}
			foreach (var (w, ability) in AbilityWords)
			{
				if (w == word)
				{
					return "(" + modifier(ability).ToString(System.Globalization.CultureInfo.InvariantCulture) + ")";
				}
			}
			unknown = true;
			return m.Value;
		});
		if (unknown)
		{
			return null;
		}
		//	A negative modifier written as "+(-1)" becomes "-1", a positive one "+(2)" becomes "+2"
		text = Wrapped().Replace(text, m =>
		{
			var value = int.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
			var negative = (m.Groups[1].Value == "-") ^ (value < 0);
			var number = Math.Abs(value).ToString(System.Globalization.CultureInfo.InvariantCulture);
			return m.Groups[1].Value.Length == 0 && !negative ? number : (negative ? "-" : "+") + number;
		});
		return text.TrimStart('+');
	}

	///	<summary>Whether a Dice step reads as dice once its words are replaced (any numbers).</summary>
	public static bool ValidDice(string? dice) =>
		dice is { Length: > 0 and <= MaxDice } && Resolve(dice, _ => 2, 2, 5) is { } resolved && DiceNotation.TryParse(resolved, out _);

	///	<summary>
	///	The macros of a sheet as they may be kept: within the limits, names trimmed, unknown kinds and keys dropped, steps
	///	that cannot be rolled left out, and macros without steps dropped.
	///	</summary>
	public static List<RollMacro> Clean(List<RollMacro>? macros)
	{
		static string? Cut(string? text, int max) => string.IsNullOrWhiteSpace(text) ? null : text.Trim().Length > max ? text.Trim()[..max] : text.Trim();
		var result = new List<RollMacro>();
		foreach (var macro in (macros ?? new()).Take(MaxMacros))
		{
			var steps = new List<MacroStep>();
			foreach (var step in (macro.Steps ?? new()).Take(MaxSteps))
			{
				if (!Enum.IsDefined(step.Kind))
				{
					continue;
				}
				step.Label = Cut(step.Label, MaxName);
				step.Mode = Math.Clamp(step.Mode, -1, 1);
				var ok = step.Kind switch
				{
					MacroStepKind.Dice => ValidDice(step.Dice),
					MacroStepKind.Check or MacroStepKind.Save => Enum.TryParse<AbilityScore>(step.Key, out var a) && Enum.IsDefined(a),
					MacroStepKind.Skill => Enum.TryParse<Skill>(step.Key, out var s) && Enum.IsDefined(s),
					MacroStepKind.Attack => Guid.TryParse(step.Key, out _),
					_ => true
				};
				if (!ok)
				{
					continue;
				}
				if (step.Kind != MacroStepKind.Dice)
				{
					step.Dice = null;
				}
				if (step.Kind is MacroStepKind.Dice or MacroStepKind.Initiative)
				{
					step.Key = null;
				}
				steps.Add(step);
			}
			var name = Cut(macro.Name, MaxName);
			if (steps.Count == 0 || name is null)
			{
				continue;
			}
			result.Add(new RollMacro { Id = macro.Id == Guid.Empty ? Guid.NewGuid() : macro.Id, Name = name, Steps = steps });
		}
		return result;
	}
}
