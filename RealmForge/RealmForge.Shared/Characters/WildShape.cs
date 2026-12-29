using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>An attack of the beast a druid turned into, read from its statblock.</summary>
public sealed class WildShapeAttack
{
	//	The name of the attack
	public string Name { get; set; } = string.Empty;

	//	The bonus to hit
	public int Bonus { get; set; }

	//	The damage: dice and bonus ("2d6+4"), or a plain number
	public string Damage { get; set; } = string.Empty;

	//	The damage type, in the language of the sheet
	public string? DamageType { get; set; }

	//	Its reach and its range in feet (0: none)
	public int Reach { get; set; } = 5;

	//	The normal range
	public int Range { get; set; }

	//	The long range
	public int LongRange { get; set; }
}

///	<summary>
///	The beast a druid has turned into: the numbers of the statblock that take the place of the character's while the form
///	lasts. The hit points of the form are the temporary hit points of the sheet, so damage from anywhere (the sheet, an
///	encounter, the table) wears the form out first and passes on what is left.
///	</summary>
public sealed class WildShapeForm
{
	//	The statblock
	public Guid MonsterId { get; set; }

	//	The name of the beast
	public string Name { get; set; } = string.Empty;

	//	Its armour class
	public int ArmorClass { get; set; }

	//	Its hit points
	public int HitPoints { get; set; }

	//	Its walking speed in feet
	public int Speed { get; set; }

	//	Every movement it has, as the statblock writes it
	public string? SpeedText { get; set; }

	//	Its Strength
	public int Strength { get; set; } = 10;

	//	Its Dexterity
	public int Dexterity { get; set; } = 10;

	//	Its Constitution
	public int Constitution { get; set; } = 10;

	//	Its attacks
	public List<WildShapeAttack> Attacks { get; set; } = new();

	//	The temporary hit points the character had before (2014: they come back with the character)
	public int TemporaryBefore { get; set; }
}

///	<summary>
///	Wild Shape in the two editions. 2014: the druid takes the hit points of the beast and comes back when they run out.
///	2024: the druid keeps its own and gains temporary hit points equal to its level (three times as many for the Circle of
///	the Moon). In both the mind stays: Intelligence, Wisdom, Charisma and the proficiencies.
///	</summary>
public static class WildShapeRules
{
	//	The class resource the transformation spends
	public const string ResourceKey = "druid-wild-shape";

	//	The most attacks kept from a statblock
	public const int MaxAttacks = 12;

	///	<summary>Whether the druid follows the Circle of the Moon.</summary>
	public static bool IsMoon(ComputedCharacter c) => c.Classes.Any(i => i.Class.Key == "druid" && i.Subclass?.Key == "circle-of-the-moon");

	///	<summary>The highest challenge rating of a form (0: no Wild Shape yet).</summary>
	public static decimal MaxChallenge(RulesetVersion ruleset, int druid, bool moon)
	{
		if (druid < 2)
		{
			return 0;
		}
		if (moon && druid >= (ruleset == RulesetVersion.Dnd5e_2024 ? 3 : 2))
		{
			return Math.Max(1, druid / 3);
		}
		return druid >= 8 ? 1 : druid >= 4 ? 0.5m : 0.25m;
	}

	///	<summary>Whether the druid can take a form that flies.</summary>
	public static bool CanFly(int druid) => druid >= 8;

	///	<summary>Whether the druid can take a form that swims (2024: from the start).</summary>
	public static bool CanSwim(RulesetVersion ruleset, int druid) => ruleset == RulesetVersion.Dnd5e_2024 || druid >= 4;

	///	<summary>How many hours the form lasts.</summary>
	public static int Hours(int druid) => Math.Max(1, druid / 2);

	///	<summary>The temporary hit points the form gives.</summary>
	public static int TemporaryHitPoints(RulesetVersion ruleset, int druid, bool moon, int beast) =>
		ruleset == RulesetVersion.Dnd5e_2024 ? druid * (moon ? 3 : 1) : Math.Max(1, beast);

	///	<summary>The druid turns into a beast: the form is on the sheet with its temporary hit points (the higher ones stay in 2024).</summary>
	public static void Take(CharacterSheetState sheet, WildShapeForm form, RulesetVersion ruleset, int druid, bool moon)
	{
		var given = TemporaryHitPoints(ruleset, druid, moon, form.HitPoints);
		//	From a form straight into another: what the character had before the first one
		form.TemporaryBefore = sheet.WildShape?.TemporaryBefore ?? sheet.TemporaryHitPoints;
		sheet.TemporaryHitPoints = ruleset == RulesetVersion.Dnd5e_2024 ? Math.Max(sheet.TemporaryHitPoints, given) : given;
		sheet.WildShape = form;
	}

	///	<summary>The druid comes back; in 2014 the hit points left to the beast go with it, and the temporary ones from before return.</summary>
	public static void Leave(CharacterSheetState sheet, RulesetVersion ruleset)
	{
		if (sheet.WildShape is not { } form)
		{
			return;
		}
		if (ruleset != RulesetVersion.Dnd5e_2024)
		{
			sheet.TemporaryHitPoints = form.TemporaryBefore;
		}
		sheet.WildShape = null;
	}

	///	<summary>Whether the form is over on its own: its hit points ran out (2014), or the character is at 0.</summary>
	public static bool Over(CharacterSheetState sheet, RulesetVersion ruleset) =>
		sheet.WildShape is not null && (sheet.CurrentHitPoints == 0 || (ruleset != RulesetVersion.Dnd5e_2024 && sheet.TemporaryHitPoints <= 0));

	///	<summary>
	///	The numbers of the form over those of the character, last of all: the physical scores (with the saves and skills that
	///	follow them), the armour class, the speed and the initiative; the weapons are out of reach. The hit points were
	///	worked out before, on the character's own Constitution.
	///	</summary>
	internal static void Apply(ComputedCharacter result, CharacterSheetState sheet)
	{
		if (sheet.WildShape is not { } form || Over(sheet, result.Ruleset))
		{
			return;
		}
		var before = result.Modifier(AbilityScore.Dexterity);
		var scores = result.FinalScores.ToArray();
		scores[(int)AbilityScore.Strength - 1] = form.Strength;
		scores[(int)AbilityScore.Dexterity - 1] = form.Dexterity;
		scores[(int)AbilityScore.Constitution - 1] = form.Constitution;
		result.FinalScores = scores;
		result.Initiative += result.Modifier(AbilityScore.Dexterity) - before;
		//	2024 Circle of the Moon: 13 + Wisdom when it is better than the beast's
		var moon = result.Ruleset == RulesetVersion.Dnd5e_2024 && IsMoon(result) ? 13 + result.Modifier(AbilityScore.Wisdom) : 0;
		result.ArmorClass = Math.Max(form.ArmorClass, moon) + sheet.ArmorClassAdjustment;
		result.Speed = ConditionRules.Speed(result.Ruleset, sheet, form.Speed);
		(result.ClimbSpeed, result.SwimSpeed, result.FlySpeed) = (0, 0, 0);
		result.WornArmor = null;
		result.Shield = null;
		result.Attacks.Clear();
		result.Form = form;
	}

	///	<summary>A form as it is kept on a sheet, whatever was sent; null when it is not one.</summary>
	public static WildShapeForm? Clean(WildShapeForm? form)
	{
		if (form is null || form.MonsterId == Guid.Empty || string.IsNullOrWhiteSpace(form.Name))
		{
			return null;
		}
		static string Cut(string? text, int max) => text is null ? string.Empty : text.Length > max ? text[..max] : text;
		form.Name = Cut(form.Name, 100);
		form.SpeedText = Cut(form.SpeedText, 200);
		form.ArmorClass = Math.Clamp(form.ArmorClass, 1, 30);
		form.HitPoints = Math.Clamp(form.HitPoints, 1, 999);
		form.Speed = Math.Clamp(form.Speed, 0, 200);
		form.Strength = Math.Clamp(form.Strength, 1, 30);
		form.Dexterity = Math.Clamp(form.Dexterity, 1, 30);
		form.Constitution = Math.Clamp(form.Constitution, 1, 30);
		form.TemporaryBefore = Math.Clamp(form.TemporaryBefore, 0, 9999);
		form.Attacks = (form.Attacks ?? new()).Where(a => a is not null && !string.IsNullOrWhiteSpace(a.Name)).Take(MaxAttacks).Select(a =>
		{
			a.Name = Cut(a.Name, 100);
			a.Damage = Cut(a.Damage, 30);
			a.DamageType = a.DamageType is null ? null : Cut(a.DamageType, 40);
			a.Bonus = Math.Clamp(a.Bonus, -10, 30);
			a.Reach = Math.Clamp(a.Reach, 0, 60);
			a.Range = Math.Clamp(a.Range, 0, 600);
			a.LongRange = Math.Clamp(a.LongRange, 0, 1200);
			return a;
		}).ToList();
		return form;
	}
}
