using RealmForge.Domain.Entities;
using RealmForge.Infrastructure.Persistence.Seeding;
using RealmForge.Infrastructure.Persistence.Seeding.BackgroundsData;
using RealmForge.Infrastructure.Persistence.Seeding.FeatsData;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the Base backgrounds: the source label of each one, and the proficiencies, tables and variants of the 2014 ones.
///	</summary>
public class BackgroundSeedDataTests
{
	private static readonly IReadOnlyList<Background> Backgrounds = BackgroundSeeder.GetDefinitions();

	///	<summary>Checks that sRD backgrounds are labelled and the others are RealmForge text.</summary>
	[Fact]
	public void SRD_backgrounds_are_labelled_and_the_others_are_RealmForge_text()
	{
		//	SRD 5.1 contains a single background (Acolyte); every other 2014 background is text written for RealmForge
		var srd51 = Assert.Single(Backgrounds, b => b.Source == ContentSource.Srd51);
		Assert.Equal(Acolyte2014Seeder.BackgroundId, srd51.Id);
		Assert.All(Backgrounds.Where(b => b.Ruleset == RulesetVersion.Dnd5e_2014 && b.Id != srd51.Id),
			b => Assert.Equal(ContentSource.RealmForge, b.Source));
	}

	///	<summary>Checks that charlatan has its proficiencies and tables.</summary>
	[Fact]
	public void Charlatan_has_its_proficiencies_and_tables()
	{
		var charlatan = Assert.Single(Backgrounds, b => b.Id == Charlatan2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Deception, Skill.SleightOfHand }, charlatan.SkillProficiencies);

		foreach (var tr in charlatan.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.False(string.IsNullOrWhiteSpace(tr.ToolProficiencies));
			Assert.Contains("| 6 |", tr.Description);
		}
	}

	///	<summary>Checks that criminal has its proficiencies tables and spy variant.</summary>
	[Fact]
	public void Criminal_has_its_proficiencies_tables_and_spy_variant()
	{
		var criminal = Assert.Single(Backgrounds, b => b.Id == Criminal2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Deception, Skill.Stealth }, criminal.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, criminal.Source);

		foreach (var tr in criminal.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Contains("| 8 |", tr.Description);
			Assert.Equal(3, tr.Equipment!.Split('\n').Length);
		}

		Assert.Contains("Variant: Spy", criminal.Translations.Single(t => t.Language == LanguageCode.En).Description);
		Assert.Contains("Variante: Spia", criminal.Translations.Single(t => t.Language == LanguageCode.It).Description);
	}

	///	<summary>Checks that entertainer has its proficiencies tables and gladiator variant.</summary>
	[Fact]
	public void Entertainer_has_its_proficiencies_tables_and_gladiator_variant()
	{
		var entertainer = Assert.Single(Backgrounds, b => b.Id == Entertainer2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Acrobatics, Skill.Performance }, entertainer.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, entertainer.Source);

		foreach (var tr in entertainer.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Contains("| 10 |", tr.Description);
			Assert.Equal(4, tr.Equipment!.Split('\n').Length);
		}

		Assert.Contains("Variant: Gladiator", entertainer.Translations.Single(t => t.Language == LanguageCode.En).Description);
		Assert.Contains("Variante: Gladiatore", entertainer.Translations.Single(t => t.Language == LanguageCode.It).Description);
	}

	///	<summary>Checks that folk hero has its proficiencies and tables.</summary>
	[Fact]
	public void Folk_hero_has_its_proficiencies_and_tables()
	{
		var folkHero = Assert.Single(Backgrounds, b => b.Id == FolkHero2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.AnimalHandling, Skill.Survival }, folkHero.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, folkHero.Source);

		foreach (var tr in folkHero.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Contains("| 10 |", tr.Description);
			Assert.Equal(5, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that guild artisan has its proficiencies and tables.</summary>
	[Fact]
	public void Guild_artisan_has_its_proficiencies_and_tables()
	{
		var artisan = Assert.Single(Backgrounds, b => b.Id == GuildArtisan2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Insight, Skill.Persuasion }, artisan.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, artisan.Source);

		foreach (var tr in artisan.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Contains("| 20 |", tr.Description);
			Assert.False(string.IsNullOrWhiteSpace(tr.Languages));
			Assert.Equal(4, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that hermit has its proficiencies and tables.</summary>
	[Fact]
	public void Hermit_has_its_proficiencies_and_tables()
	{
		var hermit = Assert.Single(Backgrounds, b => b.Id == Hermit2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Medicine, Skill.Religion }, hermit.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, hermit.Source);

		foreach (var tr in hermit.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Contains("| 8 |", tr.Description);
			Assert.False(string.IsNullOrWhiteSpace(tr.Languages));
			Assert.Equal(5, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that noble has its proficiencies and variants.</summary>
	[Fact]
	public void Noble_has_its_proficiencies_and_variants()
	{
		var noble = Assert.Single(Backgrounds, b => b.Id == Noble2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.History, Skill.Persuasion }, noble.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, noble.Source);

		foreach (var tr in noble.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Equal(3, tr.Description.Split("\n### ").Length - 1);
			Assert.False(string.IsNullOrWhiteSpace(tr.Languages));
			Assert.Equal(4, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that outlander has its proficiencies and tables.</summary>
	[Fact]
	public void Outlander_has_its_proficiencies_and_tables()
	{
		var outlander = Assert.Single(Backgrounds, b => b.Id == Outlander2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Athletics, Skill.Survival }, outlander.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, outlander.Source);

		foreach (var tr in outlander.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Contains("| 10 |", tr.Description);
			Assert.False(string.IsNullOrWhiteSpace(tr.Languages));
			Assert.Equal(5, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that sage has its proficiencies and tables.</summary>
	[Fact]
	public void Sage_has_its_proficiencies_and_tables()
	{
		var sage = Assert.Single(Backgrounds, b => b.Id == Sage2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Arcana, Skill.History }, sage.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, sage.Source);

		foreach (var tr in sage.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Contains("| 8 |", tr.Description);
			Assert.Null(tr.ToolProficiencies);
			Assert.Equal(6, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that sailor has its proficiencies and variants.</summary>
	[Fact]
	public void Sailor_has_its_proficiencies_and_variants()
	{
		var sailor = Assert.Single(Backgrounds, b => b.Id == Sailor2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Athletics, Skill.Perception }, sailor.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, sailor.Source);

		foreach (var tr in sailor.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Equal(3, tr.Description.Split("\n### ").Length - 1);
			Assert.Null(tr.Languages);
			Assert.Equal(5, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that soldier has its proficiencies and tables.</summary>
	[Fact]
	public void Soldier_has_its_proficiencies_and_tables()
	{
		var soldier = Assert.Single(Backgrounds, b => b.Id == Soldier2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.Athletics, Skill.Intimidation }, soldier.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, soldier.Source);

		foreach (var tr in soldier.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Contains("| 8 |", tr.Description);
			Assert.Null(tr.Languages);
			Assert.Equal(5, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that urchin has its proficiencies and tables.</summary>
	[Fact]
	public void Urchin_has_its_proficiencies_and_tables()
	{
		var urchin = Assert.Single(Backgrounds, b => b.Id == Urchin2014Seeder.BackgroundId);
		Assert.Equal(new[] { Skill.SleightOfHand, Skill.Stealth }, urchin.SkillProficiencies);
		Assert.Equal(ContentSource.RealmForge, urchin.Source);

		foreach (var tr in urchin.Translations)
		{
			Assert.Equal((8, 6, 6, 6), (tr.PersonalityTraits.Count, tr.Ideals.Count, tr.Bonds.Count, tr.Flaws.Count));
			Assert.Null(tr.Languages);
			Assert.Equal(6, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that all thirteen 2014 base backgrounds are seeded.</summary>
	[Fact]
	public void All_thirteen_2014_base_backgrounds_are_seeded()
	{
		Assert.Equal(13, Backgrounds.Count(b => b.Ruleset == RulesetVersion.Dnd5e_2014 && b.IsOfficialSRD));
	}

	///	<summary>Checks that acolyte 2024 comes from SRD 5 2 with magic initiate.</summary>
	[Fact]
	public void Acolyte_2024_comes_from_SRD_5_2_with_magic_initiate()
	{
		var acolyte = Assert.Single(Backgrounds, b => b.Id == Acolyte2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.Srd52, acolyte.Source);
		Assert.Equal(new[] { AbilityScore.Intelligence, AbilityScore.Wisdom, AbilityScore.Charisma }, acolyte.AbilityOptions);
		Assert.Equal(new[] { Skill.Insight, Skill.Religion }, acolyte.SkillProficiencies);
		Assert.Equal(MagicInitiate2024Seeder.FeatId, acolyte.OriginFeatId);
		Assert.Equal(50, acolyte.EquipmentGoldAlternative);

		foreach (var tr in acolyte.Translations)
		{
			Assert.False(string.IsNullOrWhiteSpace(tr.OriginFeatNote));
			Assert.Null(tr.FeatureName);
			Assert.Equal(6, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that artisan 2024 has crafter and its proficiencies.</summary>
	[Fact]
	public void Artisan_2024_has_crafter_and_its_proficiencies()
	{
		var artisan = Assert.Single(Backgrounds, b => b.Id == Artisan2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, artisan.Source);
		Assert.Equal(new[] { AbilityScore.Strength, AbilityScore.Dexterity, AbilityScore.Intelligence }, artisan.AbilityOptions);
		Assert.Equal(new[] { Skill.Investigation, Skill.Persuasion }, artisan.SkillProficiencies);
		Assert.Equal(Crafter2024Seeder.FeatId, artisan.OriginFeatId);
		Assert.Equal(50, artisan.EquipmentGoldAlternative);

		foreach (var tr in artisan.Translations)
		{
			Assert.Null(tr.OriginFeatNote);
			Assert.Equal(4, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that charlatan 2024 has skilled and its proficiencies.</summary>
	[Fact]
	public void Charlatan_2024_has_skilled_and_its_proficiencies()
	{
		var charlatan = Assert.Single(Backgrounds, b => b.Id == Charlatan2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, charlatan.Source);
		Assert.Equal(new[] { AbilityScore.Dexterity, AbilityScore.Constitution, AbilityScore.Charisma }, charlatan.AbilityOptions);
		Assert.Equal(new[] { Skill.Deception, Skill.SleightOfHand }, charlatan.SkillProficiencies);
		Assert.Equal(Skilled2024Seeder.FeatId, charlatan.OriginFeatId);
		Assert.Equal(50, charlatan.EquipmentGoldAlternative);

		foreach (var tr in charlatan.Translations)
		{
			Assert.Equal(4, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that criminal 2024 comes from SRD 5 2 with alert.</summary>
	[Fact]
	public void Criminal_2024_comes_from_SRD_5_2_with_alert()
	{
		var criminal = Assert.Single(Backgrounds, b => b.Id == Criminal2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.Srd52, criminal.Source);
		Assert.Equal(new[] { AbilityScore.Dexterity, AbilityScore.Constitution, AbilityScore.Intelligence }, criminal.AbilityOptions);
		Assert.Equal(new[] { Skill.SleightOfHand, Skill.Stealth }, criminal.SkillProficiencies);
		Assert.Equal(Alert2024Seeder.FeatId, criminal.OriginFeatId);
		Assert.Equal(50, criminal.EquipmentGoldAlternative);

		foreach (var tr in criminal.Translations)
		{
			Assert.Equal(6, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that entertainer 2024 has musician and its proficiencies.</summary>
	[Fact]
	public void Entertainer_2024_has_musician_and_its_proficiencies()
	{
		var entertainer = Assert.Single(Backgrounds, b => b.Id == Entertainer2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, entertainer.Source);
		Assert.Equal(new[] { AbilityScore.Strength, AbilityScore.Dexterity, AbilityScore.Charisma }, entertainer.AbilityOptions);
		Assert.Equal(new[] { Skill.Acrobatics, Skill.Performance }, entertainer.SkillProficiencies);
		Assert.Equal(Musician2024Seeder.FeatId, entertainer.OriginFeatId);
		Assert.Equal(50, entertainer.EquipmentGoldAlternative);

		foreach (var tr in entertainer.Translations)
		{
			Assert.Equal(6, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that farmer 2024 has tough and its proficiencies.</summary>
	[Fact]
	public void Farmer_2024_has_tough_and_its_proficiencies()
	{
		var farmer = Assert.Single(Backgrounds, b => b.Id == Farmer2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, farmer.Source);
		Assert.Equal(new[] { AbilityScore.Strength, AbilityScore.Constitution, AbilityScore.Wisdom }, farmer.AbilityOptions);
		Assert.Equal(new[] { Skill.AnimalHandling, Skill.Nature }, farmer.SkillProficiencies);
		Assert.Equal(Tough2024Seeder.FeatId, farmer.OriginFeatId);
		Assert.Equal(50, farmer.EquipmentGoldAlternative);

		foreach (var tr in farmer.Translations)
		{
			Assert.Equal(7, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that guard 2024 has alert and its proficiencies.</summary>
	[Fact]
	public void Guard_2024_has_alert_and_its_proficiencies()
	{
		var guard = Assert.Single(Backgrounds, b => b.Id == Guard2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, guard.Source);
		Assert.Equal(new[] { AbilityScore.Strength, AbilityScore.Intelligence, AbilityScore.Wisdom }, guard.AbilityOptions);
		Assert.Equal(new[] { Skill.Athletics, Skill.Perception }, guard.SkillProficiencies);
		Assert.Equal(Alert2024Seeder.FeatId, guard.OriginFeatId);
		Assert.Equal(50, guard.EquipmentGoldAlternative);

		foreach (var tr in guard.Translations)
		{
			Assert.Equal(9, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that guide 2024 has magic initiate druid and its proficiencies.</summary>
	[Fact]
	public void Guide_2024_has_magic_initiate_druid_and_its_proficiencies()
	{
		var guide = Assert.Single(Backgrounds, b => b.Id == Guide2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, guide.Source);
		Assert.Equal(new[] { AbilityScore.Dexterity, AbilityScore.Constitution, AbilityScore.Wisdom }, guide.AbilityOptions);
		Assert.Equal(new[] { Skill.Stealth, Skill.Survival }, guide.SkillProficiencies);
		Assert.Equal(MagicInitiate2024Seeder.FeatId, guide.OriginFeatId);
		Assert.Equal(50, guide.EquipmentGoldAlternative);
		Assert.Equal(new[] { "Druid", "Druido" }, guide.Translations.OrderBy(t => t.Language).Select(t => t.OriginFeatNote));

		foreach (var tr in guide.Translations)
		{
			Assert.Equal(8, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that hermit 2024 has healer and its proficiencies.</summary>
	[Fact]
	public void Hermit_2024_has_healer_and_its_proficiencies()
	{
		var hermit = Assert.Single(Backgrounds, b => b.Id == Hermit2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, hermit.Source);
		Assert.Equal(new[] { AbilityScore.Constitution, AbilityScore.Wisdom, AbilityScore.Charisma }, hermit.AbilityOptions);
		Assert.Equal(new[] { Skill.Medicine, Skill.Religion }, hermit.SkillProficiencies);
		Assert.Equal(Healer2024Seeder.FeatId, hermit.OriginFeatId);
		Assert.Equal(50, hermit.EquipmentGoldAlternative);

		foreach (var tr in hermit.Translations)
		{
			Assert.Equal(8, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that merchant 2024 has lucky and its proficiencies.</summary>
	[Fact]
	public void Merchant_2024_has_lucky_and_its_proficiencies()
	{
		var merchant = Assert.Single(Backgrounds, b => b.Id == Merchant2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, merchant.Source);
		Assert.Equal(new[] { AbilityScore.Constitution, AbilityScore.Intelligence, AbilityScore.Charisma }, merchant.AbilityOptions);
		Assert.Equal(new[] { Skill.AnimalHandling, Skill.Persuasion }, merchant.SkillProficiencies);
		Assert.Equal(Lucky2024Seeder.FeatId, merchant.OriginFeatId);
		Assert.Equal(50, merchant.EquipmentGoldAlternative);

		foreach (var tr in merchant.Translations)
		{
			Assert.Equal(4, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that noble 2024 has skilled and its proficiencies.</summary>
	[Fact]
	public void Noble_2024_has_skilled_and_its_proficiencies()
	{
		var noble = Assert.Single(Backgrounds, b => b.Id == Noble2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, noble.Source);
		Assert.Equal(new[] { AbilityScore.Strength, AbilityScore.Intelligence, AbilityScore.Charisma }, noble.AbilityOptions);
		Assert.Equal(new[] { Skill.History, Skill.Persuasion }, noble.SkillProficiencies);
		Assert.Equal(Skilled2024Seeder.FeatId, noble.OriginFeatId);
		Assert.Equal(50, noble.EquipmentGoldAlternative);

		foreach (var tr in noble.Translations)
		{
			Assert.Equal(4, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that sage 2024 comes from SRD 5 2 with magic initiate wizard.</summary>
	[Fact]
	public void Sage_2024_comes_from_SRD_5_2_with_magic_initiate_wizard()
	{
		var sage = Assert.Single(Backgrounds, b => b.Id == Sage2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.Srd52, sage.Source);
		Assert.Equal(new[] { AbilityScore.Constitution, AbilityScore.Intelligence, AbilityScore.Wisdom }, sage.AbilityOptions);
		Assert.Equal(new[] { Skill.Arcana, Skill.History }, sage.SkillProficiencies);
		Assert.Equal(MagicInitiate2024Seeder.FeatId, sage.OriginFeatId);
		Assert.Equal(50, sage.EquipmentGoldAlternative);
		Assert.Equal(new[] { "Wizard", "Mago" }, sage.Translations.OrderBy(t => t.Language).Select(t => t.OriginFeatNote));

		foreach (var tr in sage.Translations)
		{
			Assert.Equal(6, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that sailor 2024 has tavern brawler and its proficiencies.</summary>
	[Fact]
	public void Sailor_2024_has_tavern_brawler_and_its_proficiencies()
	{
		var sailor = Assert.Single(Backgrounds, b => b.Id == Sailor2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, sailor.Source);
		Assert.Equal(new[] { AbilityScore.Strength, AbilityScore.Dexterity, AbilityScore.Wisdom }, sailor.AbilityOptions);
		Assert.Equal(new[] { Skill.Acrobatics, Skill.Perception }, sailor.SkillProficiencies);
		Assert.Equal(TavernBrawler2024Seeder.FeatId, sailor.OriginFeatId);
		Assert.Equal(50, sailor.EquipmentGoldAlternative);

		foreach (var tr in sailor.Translations)
		{
			Assert.Equal(5, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that scribe 2024 has skilled and its proficiencies.</summary>
	[Fact]
	public void Scribe_2024_has_skilled_and_its_proficiencies()
	{
		var scribe = Assert.Single(Backgrounds, b => b.Id == Scribe2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, scribe.Source);
		Assert.Equal(new[] { AbilityScore.Dexterity, AbilityScore.Intelligence, AbilityScore.Wisdom }, scribe.AbilityOptions);
		Assert.Equal(new[] { Skill.Investigation, Skill.Perception }, scribe.SkillProficiencies);
		Assert.Equal(Skilled2024Seeder.FeatId, scribe.OriginFeatId);
		Assert.Equal(50, scribe.EquipmentGoldAlternative);

		foreach (var tr in scribe.Translations)
		{
			Assert.Equal(6, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that soldier 2024 comes from SRD 5 2 with savage attacker.</summary>
	[Fact]
	public void Soldier_2024_comes_from_SRD_5_2_with_savage_attacker()
	{
		var soldier = Assert.Single(Backgrounds, b => b.Id == Soldier2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.Srd52, soldier.Source);
		Assert.Equal(new[] { AbilityScore.Strength, AbilityScore.Dexterity, AbilityScore.Constitution }, soldier.AbilityOptions);
		Assert.Equal(new[] { Skill.Athletics, Skill.Intimidation }, soldier.SkillProficiencies);
		Assert.Equal(SavageAttacker2024Seeder.FeatId, soldier.OriginFeatId);
		Assert.Equal(50, soldier.EquipmentGoldAlternative);

		foreach (var tr in soldier.Translations)
		{
			Assert.Equal(8, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that wayfarer 2024 has lucky and its proficiencies.</summary>
	[Fact]
	public void Wayfarer_2024_has_lucky_and_its_proficiencies()
	{
		var wayfarer = Assert.Single(Backgrounds, b => b.Id == Wayfarer2024Seeder.BackgroundId);
		Assert.Equal(ContentSource.RealmForge, wayfarer.Source);
		Assert.Equal(new[] { AbilityScore.Dexterity, AbilityScore.Wisdom, AbilityScore.Charisma }, wayfarer.AbilityOptions);
		Assert.Equal(new[] { Skill.Insight, Skill.Stealth }, wayfarer.SkillProficiencies);
		Assert.Equal(Lucky2024Seeder.FeatId, wayfarer.OriginFeatId);
		Assert.Equal(50, wayfarer.EquipmentGoldAlternative);

		foreach (var tr in wayfarer.Translations)
		{
			Assert.Equal(7, tr.Equipment!.Split('\n').Length);
		}
	}

	///	<summary>Checks that all sixteen 2024 base backgrounds are seeded and four come from SRD 5 2.</summary>
	[Fact]
	public void All_sixteen_2024_base_backgrounds_are_seeded_and_four_come_from_SRD_5_2()
	{
		var base2024 = Backgrounds.Where(b => b.Ruleset == RulesetVersion.Dnd5e_2024 && b.IsOfficialSRD).ToList();
		Assert.Equal(16, base2024.Count);
		Assert.Equal(4, base2024.Count(b => b.Source == ContentSource.Srd52));
		Assert.All(base2024, b => Assert.Equal(50, b.EquipmentGoldAlternative));
	}

	///	<summary>Checks that ids are unique and identical on every build.</summary>
	[Fact]
	public void Ids_are_unique_and_identical_on_every_build()
	{
		BackgroundSeeder.EnsureUniqueIds(Backgrounds);

		var first = Backgrounds.SelectMany(b => b.Translations.Select(t => t.Id).Prepend(b.Id)).ToList();
		var second = BackgroundSeeder.GetDefinitions().SelectMany(b => b.Translations.Select(t => t.Id).Prepend(b.Id)).ToList();
		Assert.Equal(first, second);
	}

	///	<summary>Checks that every background is official and has both languages.</summary>
	[Fact]
	public void Every_background_is_official_and_has_both_languages()
	{
		foreach (var background in Backgrounds)
		{
			Assert.True(background.IsOfficialSRD, $"{background.Id} is not marked as SRD");

			foreach (var lang in new[] { LanguageCode.It, LanguageCode.En })
			{
				var tr = Assert.Single(background.Translations, t => t.Language == lang);
				Assert.False(string.IsNullOrWhiteSpace(tr.Name), $"{background.Id} has no {lang} name");
				Assert.False(string.IsNullOrWhiteSpace(tr.Description), $"{background.Id} has no {lang} description");
			}
		}
	}

	///	<summary>Checks that characteristic tables have the same size in both languages.</summary>
	[Fact]
	public void Characteristic_tables_have_the_same_size_in_both_languages()
	{
		foreach (var background in Backgrounds)
		{
			var it = background.Translations.Single(t => t.Language == LanguageCode.It);
			var en = background.Translations.Single(t => t.Language == LanguageCode.En);

			Assert.Equal(en.PersonalityTraits.Count, it.PersonalityTraits.Count);
			Assert.Equal(en.Ideals.Count, it.Ideals.Count);
			Assert.Equal(en.Bonds.Count, it.Bonds.Count);
			Assert.Equal(en.Flaws.Count, it.Flaws.Count);
		}
	}

	///	<summary>Checks that origin feats exist in the feat seed data.</summary>
	[Fact]
	public void Origin_feats_exist_in_the_feat_seed_data()
	{
		var featIds = FeatSeeder.GetDefinitions().Select(f => f.Id).ToHashSet();

		foreach (var background in Backgrounds.Where(b => b.OriginFeatId.HasValue))
		{
			Assert.Contains(background.OriginFeatId!.Value, featIds);
		}
	}

	///	<summary>Checks that backgrounds 2024 have three abilities and an origin feat.</summary>
	[Fact]
	public void Backgrounds_2024_have_three_abilities_and_an_origin_feat()
	{
		foreach (var background in Backgrounds.Where(b => b.Ruleset == RulesetVersion.Dnd5e_2024))
		{
			Assert.Equal(3, background.AbilityOptions.Distinct().Count());
			Assert.NotNull(background.OriginFeatId);
		}
	}
}
