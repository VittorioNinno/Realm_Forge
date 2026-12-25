using System.Text;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Shared.Characters.Import;

///	<summary>
///	What an imported sheet became: the character's input for the wizard, what the compendium does not have (left out)
///	and the parts the sheet could not say for sure (to check in the wizard: "abilities", "skills", "spells"…).
///	</summary>
public sealed class CharacterImportResult
{
	//	The edition the character was read as
	public RulesetVersion Ruleset { get; set; }

	//	The character input built from the sheet
	public CharacterInput Input { get; set; } = new();

	//	What the sheet has and could not be imported
	public List<string> NotImported { get; set; } = new();

	//	What was imported by a guess and needs checking
	public List<string> ToCheck { get; set; } = new();
}

///	<summary>
///	A D&amp;D Beyond sheet as a RealmForge character: every name matched to the Base content of the edition by its
///	English name (the keys are the English names in kebab case), the subclass found from its features, the base
///	scores worked back from the final ones. What cannot be matched is listed, never guessed.
///	</summary>
public static class DdbImporter
{
	private static readonly string[] AbilityNames = { "Strength", "Dexterity", "Constitution", "Intelligence", "Wisdom", "Charisma" };

	///	<summary>"Hunter's Mark" → "hunters-mark", "Protection from Evil and Good" → "protection-from-evil-and-good"</summary>
	public static string KeyOf(string name)
	{
		var text = new StringBuilder();
		foreach (var c in name.Trim().ToLowerInvariant().Replace("’", string.Empty).Replace("'", string.Empty))
		{
			text.Append(char.IsLetterOrDigit(c) ? c : '-');
		}
		var key = text.ToString();
		while (key.Contains("--", StringComparison.Ordinal))
		{
			key = key.Replace("--", "-");
		}
		return key.Trim('-');
	}

	///	<param name="subclassOf">The subclass of a class whose features carry these names (null: none found)</param>
	public static CharacterImportResult Map(DdbSheet sheet, CharacterContextDto context, Func<Guid, IReadOnlyCollection<string>, Guid?> subclassOf)
	{
		var result = new CharacterImportResult { Ruleset = context.Ruleset };
		var ruleset = context.Ruleset;
		var is2024 = ruleset == RulesetVersion.Dnd5e_2024;
		var input = new CharacterInput { Ruleset = ruleset, Name = sheet.Name };
		var build = input.Build;
		result.Input = input;
		void Missing(string what)
		{
			if (!string.IsNullOrWhiteSpace(what) && !result.NotImported.Contains(what))
			{
				result.NotImported.Add(what);
			}
		}
		void Check(string area)
		{
			if (!result.ToCheck.Contains(area))
			{
				result.ToCheck.Add(area);
			}
		}

		// ===== Species, lineage, background =====
		var species = context.Species.FirstOrDefault(s => s.Key == KeyOf(sheet.Species));
		if (species is null)
		{
			Missing(sheet.Species);
		}
		input.SpeciesId = species?.Id ?? Guid.Empty;
		ContextSubspecies? subspecies = null;
		if (species is { Subspecies.Count: > 0 })
		{
			foreach (var choice in sheet.Choices.Concat(sheet.Features))
			{
				var plain = choice.Replace(" Lineage", string.Empty).Replace(" Legacy", string.Empty).Replace(" Ancestry", string.Empty);
				subspecies = species.Subspecies.FirstOrDefault(x => x.Key == KeyOf(plain) || x.Key == KeyOf(choice));
				if (subspecies is not null)
				{
					break;
				}
			}
			if (subspecies is null)
			{
				Check("species");
			}
		}
		input.SubspeciesId = subspecies?.Id;
		//	"High Elf - Intelligence": the ability of the lineage's spells
		foreach (var choice in sheet.Choices)
		{
			var dash = choice.LastIndexOf(" - ", StringComparison.Ordinal);
			if (dash > 0 && Ability(choice[(dash + 3)..]) is { } ability)
			{
				build.SpeciesSpellAbility = ability;
			}
		}

		var background = context.Backgrounds.FirstOrDefault(b => b.Key == KeyOf(sheet.Background));
		if (background is null)
		{
			Missing(sheet.Background);
		}
		input.BackgroundId = background?.Id ?? Guid.Empty;

		// ===== Classes and levels =====
		foreach (var (name, level) in sheet.Classes)
		{
			var cls = context.Classes.FirstOrDefault(c => c.Key == KeyOf(name));
			if (cls is null)
			{
				Missing(name);
				continue;
			}
			var classBuild = new CharacterClassBuild { ClassId = cls.Id };
			if (level >= cls.SubclassLevel && cls.Subclasses.Count > 0)
			{
				classBuild.SubclassId = subclassOf(cls.Id, sheet.Features.Concat(sheet.Choices).ToList());
				if (classBuild.SubclassId is null)
				{
					Check("class");
				}
			}
			build.Classes.Add(classBuild);
			for (var i = 0; i < Math.Max(1, level); i++)
			{
				build.Levels.Add(new CharacterLevelBuild { ClassId = cls.Id });
			}
			if (level >= 4)
			{
				//	The increases and feats of the later levels are not on the sheet
				Check("progression");
			}
		}
		var start = build.Classes.FirstOrDefault();
		var startClass = start is null ? null : context.Classes.First(c => c.Id == start.ClassId);

		// ===== Feats: the background's, the species' one, a fighting style =====
		var featIds = new List<(string Name, ContextFeat Feat)>();
		foreach (var name in sheet.Feats.Concat(sheet.Choices))
		{
			var plain = name.Contains('(') ? name[..name.IndexOf('(')].Trim() : name;
			if (context.Feats.FirstOrDefault(f => f.Key == KeyOf(plain)) is { } feat && featIds.All(x => x.Feat.Id != feat.Id))
			{
				featIds.Add((name, feat));
			}
		}
		FeatChoice? Slot(ContextFeat feat) =>
			background?.OriginFeatId == feat.Id ? build.OriginFeat : build.SpeciesFeatId == feat.Id ? build.SpeciesFeat : null;
		if (CharacterRules.SpeciesGrantsFeat(ruleset, species, subspecies))
		{
			var speciesFeat = featIds.FirstOrDefault(x => x.Feat.Id != background?.OriginFeatId && x.Feat.Category == FeatCategory.Origin);
			build.SpeciesFeatId = speciesFeat.Feat?.Id;
			if (speciesFeat.Feat is null)
			{
				Check("species");
			}
		}
		if (start is not null && startClass is not null)
		{
			if (featIds.FirstOrDefault(x => x.Feat.Category == FeatCategory.FightingStyle) is { Feat: { } style })
			{
				start.FightingStyleFeatId = style.Id;
			}
			else if (is2024 && CharacterRules.StyleAlternative2024(startClass) is { } alternative && sheet.Choices.Concat(sheet.Features).Any(c => KeyOf(c) == alternative.Key))
			{
				start.FightingStyle = alternative.Key;
			}
			else if (!is2024 && CharacterRules.FightingStyles2014(startClass).FirstOrDefault(o => sheet.Choices.Concat(sheet.Features).Any(c => KeyOf(c) == o.Key)) is { } style2014)
			{
				start.FightingStyle = style2014.Key;
			}
			if (is2024 && CharacterRules.Orders2024(startClass).FirstOrDefault(o => sheet.Choices.Any(c => KeyOf(c) == o.Key)) is { } order)
			{
				start.Order = order.Key;
			}
			//	"Longsword (Sap)": the weapons of Weapon Mastery
			foreach (var choice in sheet.Choices)
			{
				var paren = choice.IndexOf(" (", StringComparison.Ordinal);
				if (paren > 0 && context.Items.FirstOrDefault(i => i.Mastery is not null && string.Equals(i.EnglishName, choice[..paren].Trim(), StringComparison.OrdinalIgnoreCase)) is { } weapon
					&& !start.WeaponMasteries.Contains(weapon.Id))
				{
					start.WeaponMasteries.Add(weapon.Id);
				}
			}
		}

		// ===== Abilities: the final scores less the increases of species and background =====
		var finals = sheet.Scores.Select(s => s ?? 10).ToArray();
		Abilities(sheet, background, species, ruleset, finals, build, Check);

		// ===== Skills: the background's and the species' first, then the class, the rest to check =====
		var proficient = sheet.Proficient.ToList();
		proficient.RemoveAll(s => background?.Skills.Contains(s) == true);
		var (speciesFixed, speciesCount, speciesOptions) = CharacterRules.SpeciesSkills(ruleset, species, subspecies);
		proficient.RemoveAll(speciesFixed.Contains);
		if (startClass is not null && start is not null)
		{
			var options = CharacterRules.ClassSkillOptions(startClass);
			start.Skills = proficient.Where(options.Contains).Take(startClass.SkillChoiceCount).ToList();
			proficient.RemoveAll(start.Skills.Contains);
			start.Expertise = sheet.Expertise.ToList();
		}
		build.SpeciesSkills = proficient.Where(s => speciesOptions is null || speciesOptions.Contains(s)).Take(speciesCount).ToList();
		proficient.RemoveAll(build.SpeciesSkills.Contains);
		if (proficient.Count > 0)
		{
			//	From a feat (Skilled) or a feature the sheet does not say: kept on the sheet as extra proficiencies
			input.Sheet.ExtraSkills = proficient;
			Check("skills");
		}

		// ===== Languages: the chosen ones (Common and the secret class languages come by themselves) =====
		foreach (var language in sheet.Languages)
		{
			var key = KeyOf(language);
			if (key is CharacterLanguages.Common or "thieves-cant" or "druidic")
			{
				continue;
			}
			if (CharacterLanguages.IsKnown(ruleset, key))
			{
				build.Languages.Add(key);
			}
			else
			{
				Missing(language);
			}
		}

		// ===== Spells, by where they come from =====
		foreach (var (name, source) in sheet.Spells)
		{
			var spell = context.Spells.FirstOrDefault(s => s.Key == KeyOf(name));
			if (spell is null)
			{
				Missing(name);
				continue;
			}
			var classIndex = sheet.Classes.FindIndex(c => string.Equals(c.Class, source.Trim(), StringComparison.OrdinalIgnoreCase));
			if (classIndex >= 0 && classIndex < build.Classes.Count)
			{
				var target = build.Classes[classIndex];
				var cls = context.Classes.First(c => c.Id == target.ClassId);
				if (spell.Level == 0)
				{
					Add(target.Cantrips, spell.Id);
				}
				else
				{
					if (cls.Key == "wizard")
					{
						Add(target.Spellbook, spell.Id);
					}
					Add(target.Spells, spell.Id);
				}
				continue;
			}
			if (source.StartsWith("Magic Initiate", StringComparison.OrdinalIgnoreCase))
			{
				var initiate = featIds.FirstOrDefault(x => x.Feat.Key == "magic-initiate" && x.Name == source.Trim()).Feat
					?? featIds.FirstOrDefault(x => x.Feat.Key == "magic-initiate").Feat;
				if (initiate is not null && Slot(initiate) is { } slot)
				{
					var list = source[(source.IndexOf('(') + 1)..].TrimEnd(')').Trim();
					if (Enum.TryParse<SpellcastingClass>(list, true, out var spellList))
					{
						slot.SpellList = spellList;
					}
					slot.SpellcastingAbility ??= sheet.Choices.Select(Ability).FirstOrDefault(a => a is not null);
					Add(spell.Level == 0 ? slot.Cantrips : slot.Spells, spell.Id);
				}
				continue;
			}
			if (source.Equals("Fighting Style", StringComparison.OrdinalIgnoreCase) && start is not null)
			{
				Add(start.StyleCantrips, spell.Id);
			}
			//	Lineage, subclass and always prepared spells come with their feature
		}
		if (build.Classes.Any(c => c.Spells.Count > 0 || c.Cantrips.Count > 0))
		{
			//	The sheet lists the spells a caster can prepare, not always the ones prepared
			Check("spells");
		}

		// ===== Sheet: equipment, coins, details =====
		foreach (var (name, quantity) in sheet.Equipment)
		{
			if (quantity <= 0)
			{
				continue;
			}
			var item = context.Items.FirstOrDefault(i => string.Equals(i.EnglishName, name, StringComparison.OrdinalIgnoreCase));
			var same = input.Sheet.Inventory.FirstOrDefault(i => item is not null ? i.EquipmentId == item.Id : i.EquipmentId is null && i.Name == name);
			if (same is not null)
			{
				same.Quantity += quantity;
			}
			else
			{
				input.Sheet.Inventory.Add(new InventoryItem { EquipmentId = item?.Id, Name = item is null ? name : null, Quantity = quantity });
			}
		}
		input.Sheet.Coins = new CoinPurse { Cp = sheet.Coins[0], Sp = sheet.Coins[1], Ep = sheet.Coins[2], Gp = sheet.Coins[3], Pp = sheet.Coins[4] };
		input.Sheet.Experience = sheet.Experience;
		input.Sheet.Age = sheet.Age;
		input.Sheet.Gender = sheet.Gender;
		input.Sheet.Faith = sheet.Faith;
		input.Sheet.Height = sheet.Height;
		input.Sheet.Weight = sheet.Weight;
		var looks = new[] { sheet.Skin is null ? null : $"Skin: {sheet.Skin}", sheet.Eyes is null ? null : $"Eyes: {sheet.Eyes}", sheet.Hair is null ? null : $"Hair: {sheet.Hair}" }
			.Where(x => x is not null).ToList();
		input.Sheet.Appearance = string.Join("\n\n", new[] { looks.Count > 0 ? string.Join(" · ", looks) : null, sheet.Appearance }.Where(x => x is not null));
		input.Sheet.Traits = sheet.Traits;
		input.Sheet.Ideals = sheet.Ideals;
		input.Sheet.Bonds = sheet.Bonds;
		input.Sheet.Flaws = sheet.Flaws;
		input.Sheet.Backstory = sheet.Backstory;
		input.Sheet.Allies = sheet.Allies;
		input.Sheet.Notes = sheet.Notes;
		if (sheet.Alignment is { } alignment && Enum.TryParse<Alignment>(alignment.Replace(" ", string.Empty), true, out var parsed))
		{
			build.Alignment = parsed;
		}
		if (species is { Sizes.Count: > 0 })
		{
			build.Size = species.Sizes[0];
		}

		//	Eldritch Invocations by name; what the sheet chose in its features and the compendium has no place for (maneuvers…)
		var invoker = build.Classes.FirstOrDefault(b => context.Classes.FirstOrDefault(c => c.Id == b.ClassId)?.Invocations is { Count: > 0 });
		var invocationOptions = invoker is null ? new List<ContextOption>() : context.Classes.First(c => c.Id == invoker.ClassId).Invocations!;
		var invocationMax = invoker is null ? 0 : CharacterMath.TableValue(context.Classes.First(c => c.Id == invoker.ClassId).ProgressionTable,
			build.Levels.Count(l => l.ClassId == invoker.ClassId), h => h.Contains("invocation") || h.Contains("suppliche"));
		foreach (var choice in sheet.Choices)
		{
			var slug = System.Text.RegularExpressions.Regex.Replace(choice.ToLowerInvariant().Replace("'", string.Empty).Replace("’", string.Empty), "[^a-z0-9]+", "-").Trim('-');
			if (invoker is not null && invoker.Invocations.Count < invocationMax && invocationOptions.FirstOrDefault(o => o.Key == slug || string.Equals(o.Name, choice, StringComparison.OrdinalIgnoreCase)) is { } invocation)
			{
				invoker.Invocations.Add(invocation.Key);
				continue;
			}
			if (Ability(choice) is null && !choice.Contains(" - ", StringComparison.Ordinal) && !choice.Contains(':', StringComparison.Ordinal)
				&& !choice.Contains('/', StringComparison.Ordinal) && !choice.StartsWith("Increase ", StringComparison.Ordinal) && !Used(choice))
			{
				Missing(choice);
			}
		}
		//	The scores the rules give back: what is still off (the 2014 species' increases, a feat) is taken off the base
		var computed = CharacterCalculator.Compute(input, context);
		var off = computed.FinalScores.Select((score, i) => score - finals[i]).ToArray();
		if (off.Any(d => d != 0) && build.BaseScores.Count == 6)
		{
			build.BaseScores = build.BaseScores.Select((score, i) => Math.Clamp(score - off[i], 3, 18)).ToList();
			if (!CharacterMath.AreValidBaseScores(build.AbilityMethod, build.BaseScores))
			{
				build.AbilityMethod = AbilityMethod.Roll;
			}
			Check("abilities");
		}
		return result;

		bool Used(string choice) =>
			KeyOf(choice) == KeyOf(subspecies?.Name ?? string.Empty)
			|| species?.Subspecies.Any(x => KeyOf(choice).StartsWith(x.Key ?? "~", StringComparison.Ordinal)) == true
			|| featIds.Any(x => x.Name == choice)
			|| build.Classes.Any(c => c.FightingStyle == KeyOf(choice) || c.Order == KeyOf(choice))
			|| (choice.Contains(" (", StringComparison.Ordinal) && context.Items.Any(i => string.Equals(i.EnglishName, choice[..choice.IndexOf(" (", StringComparison.Ordinal)].Trim(), StringComparison.OrdinalIgnoreCase)));
	}

	private static void Add(List<Guid> list, Guid id)
	{
		if (!list.Contains(id))
		{
			list.Add(id);
		}
	}

	private static AbilityScore? Ability(string text) =>
		Array.FindIndex(AbilityNames, a => string.Equals(a, text.Trim(), StringComparison.OrdinalIgnoreCase)) is var i and >= 0 ? (AbilityScore)(i + 1) : null;

	///	<summary>
	///	The base scores and the origin increases. 2024: the background's increase (+2/+1 or +1/+1/+1) put where the base
	///	scores come out most plausible (the standard array, then a point buy, then rolled); 2014: the species' increases
	///	taken off. Marked to check whenever more than one way fits.
	///	</summary>
	private static void Abilities(DdbSheet sheet, ContextBackground? background, ContextSpecies? species, RulesetVersion ruleset, int[] finals,
		CharacterBuild build, Action<string> check)
	{
		if (ruleset == RulesetVersion.Dnd5e_2014)
		{
			//	The species' increases are rule effects of the species: not undone here, the scores are taken as rolled
			build.AbilityMethod = AbilityMethod.Roll;
			build.BaseScores = finals.Select(s => Math.Clamp(s, 3, 18)).ToList();
			build.BonusMode = AbilityBonusMode.AllOnes;
			check("abilities");
			return;
		}

		var three = sheet.Choices.Any(c => c.Contains("three scores", StringComparison.OrdinalIgnoreCase));
		var allowed = background is { AbilityOptions.Count: > 0 } ? background.AbilityOptions : Enum.GetValues<AbilityScore>().ToList();
		var candidates = new List<(int[] Base, List<AbilityScore> Choices, AbilityBonusMode Mode)>();
		if (three)
		{
			var bonus = new int[6];
			foreach (var a in allowed.Take(3))
			{
				bonus[(int)a - 1] = 1;
			}
			candidates.Add((finals.Select((s, i) => s - bonus[i]).ToArray(), allowed.Take(3).ToList(), AbilityBonusMode.ThreeOnes));
		}
		else
		{
			foreach (var two in allowed)
			{
				foreach (var one in allowed.Where(a => a != two))
				{
					var scores = finals.ToArray();
					scores[(int)two - 1] -= 2;
					scores[(int)one - 1] -= 1;
					candidates.Add((scores, new List<AbilityScore> { two, one }, AbilityBonusMode.TwoAndOne));
				}
			}
		}

		var array = candidates.FirstOrDefault(c => CharacterMath.AreValidBaseScores(AbilityMethod.StandardArray, c.Base));
		var points = candidates.Where(c => CharacterMath.AreValidBaseScores(AbilityMethod.PointBuy, c.Base)).ToList();
		var rolled = candidates.FirstOrDefault(c => CharacterMath.AreValidBaseScores(AbilityMethod.Roll, c.Base));
		var (pick, method, ways) = array.Base is not null
			? (array, AbilityMethod.StandardArray, candidates.Count(c => CharacterMath.AreValidBaseScores(AbilityMethod.StandardArray, c.Base)))
			: points.Count > 0
				? (points[0], AbilityMethod.PointBuy, points.Count)
				: (rolled.Base is not null ? rolled : candidates.FirstOrDefault(), AbilityMethod.Roll, 2);
		if (pick.Base is null)
		{
			build.AbilityMethod = AbilityMethod.Roll;
			build.BaseScores = finals.ToList();
			check("abilities");
			return;
		}
		build.AbilityMethod = method;
		build.BaseScores = pick.Base.Select(s => Math.Clamp(s, 3, 18)).ToList();
		build.BonusMode = pick.Mode;
		build.BonusChoices = pick.Choices;
		if (ways != 1 || sheet.Classes.Sum(c => c.Level) >= 4)
		{
			check("abilities");
		}
	}
}
