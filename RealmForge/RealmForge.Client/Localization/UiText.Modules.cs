using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Localization;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the Homebrew rule modules and of the rule effects (the editor and the sentences that describe them).
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The title "Rule modules", in the reader's language.</summary>
		public static string ModulesTitle(LanguageCode lang) => T(lang, "Moduli di regole", "Rule modules");

		///	<summary>
		///	The subtitle "House rules made of data: an extra ability, a resource, bonuses, training…", in the
		///	reader's language.
		///	</summary>
		public static string ModulesSubtitle(LanguageCode lang) => T(lang,
			"Regole della casa fatte di dati: una caratteristica in più, una risorsa, bonus, competenze e difese che la scheda calcola da sola",
			"House rules made of data: an extra ability, a resource, bonuses, training and defences the sheet works out on its own");

		///	<summary>
		///	The introduction "A module applies to the characters that pick it when they are created, and…", in the
		///	reader's language.
		///	</summary>
		public static string ModulesIntro(LanguageCode lang) => T(lang,
			"Un modulo vale per i personaggi che lo scelgono nella creazione, e per tutti i personaggi delle campagne con cui lo condividi (una volta approvato dal master).",
			"A module applies to the characters that pick it when they are created, and to every character of the campaigns you share it with (once the master approves it).");

		///	<summary>The label of the button "New module", in the reader's language.</summary>
		public static string BtnAddModule(LanguageCode lang) => T(lang, "Nuovo modulo", "New module");

		///	<summary>The loading message "Loading the modules...", in the reader's language.</summary>
		public static string ModulesLoading(LanguageCode lang) => T(lang, "Caricamento dei moduli...", "Loading the modules...");

		///	<summary>
		///	The text of an empty list "No modules yet. Create the first one: for instance the Luck ability, with…",
		///	in the reader's language.
		///	</summary>
		public static string ModulesEmpty(LanguageCode lang) => T(lang,
			"Nessun modulo ancora. Crea il primo: ad esempio la caratteristica Fortuna, con i suoi punti che si ricaricano col riposo lungo.",
			"No modules yet. Create the first one: for instance the Luck ability, with its points that come back on a long rest.");

		///	<summary>
		///	The title "Edit the module" when edit, else "New rule module", with edit, in the reader's language.
		///	</summary>
		public static string ModuleEditTitle(bool edit, LanguageCode lang) => edit ? T(lang, "Modifica il modulo", "Edit the module") : T(lang, "Nuovo modulo di regole", "New rule module");

		///	<summary>The text "e.g. Fortuna", in the reader's language.</summary>
		public static string ModuleNamePlaceholderIt(LanguageCode lang) => T(lang, "Es. Fortuna", "e.g. Fortuna");

		///	<summary>The text "e.g. Luck", in the reader's language.</summary>
		public static string ModuleNamePlaceholderEn(LanguageCode lang) => T(lang, "Es. Luck", "e.g. Luck");

		///	<summary>The label of the button "SAVE MODULE", in the reader's language.</summary>
		public static string BtnSaveModule(LanguageCode lang) => T(lang, "SALVA MODULO", "SAVE MODULE");

		///	<summary>The title "Effects", in the reader's language.</summary>
		public static string ModuleEffectsTitle(LanguageCode lang) => T(lang, "Effetti", "Effects");

		///	<summary>
		///	The text "No effects: the module does not change the sheet.", in the reader's language.
		///	</summary>
		public static string ModuleNoEffects(LanguageCode lang) => T(lang, "Nessun effetto: il modulo non cambia la scheda.", "No effects: the module does not change the sheet.");

		///	<summary>The text "Module saved.", in the reader's language.</summary>
		public static string ModuleSaved(LanguageCode lang) => T(lang, "Modulo salvato.", "Module saved.");

		///	<summary>
		///	The warning "Delete “{name}”? The characters using it lose its effects; it stays in the…", with name, in
		///	the reader's language.
		///	</summary>
		public static string ModuleDeleteWarning(string name, LanguageCode lang) => T(lang,
			$"Eliminare «{name}»? I personaggi che lo usano perdono i suoi effetti; resta nel cestino per qualche giorno.",
			$"Delete “{name}”? The characters using it lose its effects; it stays in the bin for a few days.");

		///	<summary>The text "1 effetto", with count, in the reader's language.</summary>
		public static string ModuleEffectCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? count == 1 ? "1 effetto" : $"{count} effetti"
			: count == 1 ? "1 effect" : $"{count} effects";

		///	<summary>The text of each value of code, in the reader's language.</summary>
		public static string ModuleError(string? code, LanguageCode lang) => code switch
		{
			"TooManyEffects" => T(lang, $"Al massimo {RuleEffectRules.MaxEffects} effetti per modulo.", $"At most {RuleEffectRules.MaxEffects} effects per module."),
			"ExtraAbility" => T(lang, $"Al massimo {RuleEffectRules.MaxExtraAbilities} caratteristiche nuove, ognuna con un nome diverso.", $"At most {RuleEffectRules.MaxExtraAbilities} new abilities, each with its own name."),
			"Ability" => T(lang, "Scegli la caratteristica di ogni effetto.", "Pick the ability of each effect."),
			"Skill" => T(lang, "Scegli l'abilità di ogni effetto.", "Pick the skill of each effect."),
			"Text" => T(lang, "Scrivi cosa addestra o insegna ogni effetto (arma, armatura, strumento, lingua).", "Write what each effect trains or teaches (weapon, armor, tool, language)."),
			"DamageType" => T(lang, "Scegli il tipo di danno di ogni resistenza o immunità.", "Pick the damage type of each resistance or immunity."),
			"Value" => T(lang, "Un valore è fuori dai limiti (usi da 1 a 50, valore nell'array da 3 a 18, scurovisione fino a 90 m).", "A value is out of range (uses 1 to 50, array value 3 to 18, darkvision up to 300 ft)."),
			"Name" => T(lang, "Dai un nome a ogni caratteristica e risorsa.", "Name every ability and resource."),
			_ => T(lang, "Un effetto non è valido.", "An effect is not valid.")
		};

		///	<summary>
		///	The hint "House rules to apply to this character. Ask the master which ones the table…", in the reader's
		///	language.
		///	</summary>
		public static string WizardModulesHint(LanguageCode lang) => T(lang,
			"Regole della casa da applicare a questo personaggio. Chiedi al master quali usa il tavolo.",
			"House rules to apply to this character. Ask the master which ones the table uses.");

		///	<summary>The text "from the campaign", in the reader's language.</summary>
		public static string WizardModuleFromCampaign(LanguageCode lang) => T(lang, "dalla campagna", "from the campaign");

		///	<summary>The title "House rules", in the reader's language.</summary>
		public static string SheetModulesTitle(LanguageCode lang) => T(lang, "Regole della casa", "House rules");

		///	<summary>The text "Effects on the sheet ({count})", with count, in the reader's language.</summary>
		public static string EffectsOnSheet(int count, LanguageCode lang) => T(lang, $"Effetti sulla scheda ({count})", $"Effects on the sheet ({count})");

		///	<summary>The title "On the sheet", in the reader's language.</summary>
		public static string EffectsOnSheetTitle(LanguageCode lang) => T(lang, "Sulla scheda", "On the sheet");

		///	<summary>
		///	The hint "What the sheet works out on its own for whoever uses it: the text stays…", in the reader's
		///	language.
		///	</summary>
		public static string EffectsOnSheetHint(LanguageCode lang) => T(lang,
			"Quello che la scheda calcola da sola per chi lo usa: il testo resta descrittivo, i numeri vengono da qui.",
			"What the sheet works out on its own for whoever uses it: the text stays descriptive, the numbers come from here.");

		//	Editor
		public static string EffectAdd(LanguageCode lang) => T(lang, "Aggiungi effetto", "Add effect");

		///	<summary>The label "Effect", in the reader's language.</summary>
		public static string EffectKindLabel(LanguageCode lang) => T(lang, "Effetto", "Effect");

		///	<summary>The label "Value", in the reader's language.</summary>
		public static string EffectValueLabel(LanguageCode lang) => T(lang, "Valore", "Value");

		///	<summary>The label "From level", in the reader's language.</summary>
		public static string EffectLevelLabel(LanguageCode lang) => T(lang, "Dal livello", "From level");

		///	<summary>The label "Ability", in the reader's language.</summary>
		public static string EffectAbilityLabel(LanguageCode lang) => T(lang, "Caratteristica", "Ability");

		///	<summary>The label "Skill", in the reader's language.</summary>
		public static string EffectSkillLabel(LanguageCode lang) => T(lang, "Abilità", "Skill");

		///	<summary>The label "Damage type", in the reader's language.</summary>
		public static string EffectDamageLabel(LanguageCode lang) => T(lang, "Tipo di danno", "Damage type");

		///	<summary>The label "Weapons", in the reader's language.</summary>
		public static string EffectWeaponLabel(LanguageCode lang) => T(lang, "Armi", "Weapons");

		///	<summary>The text "A weapon (English name)", in the reader's language.</summary>
		public static string EffectWeaponOther(LanguageCode lang) => T(lang, "Un'arma (nome inglese)", "A weapon (English name)");

		///	<summary>The label "Armor", in the reader's language.</summary>
		public static string EffectArmorLabel(LanguageCode lang) => T(lang, "Armature", "Armor");

		///	<summary>The label "Tool", in the reader's language.</summary>
		public static string EffectToolLabel(LanguageCode lang) => T(lang, "Strumento", "Tool");

		///	<summary>The label "Language", in the reader's language.</summary>
		public static string EffectLanguageLabel(LanguageCode lang) => T(lang, "Lingua", "Language");

		///	<summary>The text "Name (Italian)", in the reader's language.</summary>
		public static string EffectNameIt(LanguageCode lang) => T(lang, "Nome (italiano)", "Name (Italian)");

		///	<summary>The text "Name (English)", in the reader's language.</summary>
		public static string EffectNameEn(LanguageCode lang) => T(lang, "Nome (inglese)", "Name (English)");

		///	<summary>The text "Short IT", in the reader's language.</summary>
		public static string EffectShortIt(LanguageCode lang) => T(lang, "Sigla IT", "Short IT");

		///	<summary>The text "Short EN", in the reader's language.</summary>
		public static string EffectShortEn(LanguageCode lang) => T(lang, "Sigla EN", "Short EN");

		///	<summary>The text "Array value", in the reader's language.</summary>
		public static string EffectArrayValue(LanguageCode lang) => T(lang, "Valore nell'array", "Array value");

		///	<summary>
		///	The hint "It joins the standard array; with point buy it adds the points below, with…", in the reader's
		///	language.
		///	</summary>
		public static string EffectArrayHint(LanguageCode lang) => T(lang,
			"Si aggiunge ai valori della serie standard; col point buy aggiunge i punti indicati, coi dadi si tira come le altre.",
			"It joins the standard array; with point buy it adds the points below, with dice it is rolled like the others.");

		///	<summary>The text "Extra points (point buy)", in the reader's language.</summary>
		public static string EffectPoints(LanguageCode lang) => T(lang, "Punti in più (point buy)", "Extra points (point buy)");

		///	<summary>The text "Has a saving throw", in the reader's language.</summary>
		public static string EffectHasSave(LanguageCode lang) => T(lang, "Ha un tiro salvezza", "Has a saving throw");

		///	<summary>The label "Uses", in the reader's language.</summary>
		public static string EffectUsesLabel(LanguageCode lang) => T(lang, "Usi", "Uses");

		///	<summary>The label "Comes back", in the reader's language.</summary>
		public static string EffectResetLabel(LanguageCode lang) => T(lang, "Si ricarica", "Comes back");

		///	<summary>The text "feet", in the reader's language.</summary>
		public static string EffectSpeedUnit(LanguageCode lang) => T(lang, "metri", "feet");

		///	<summary>The text "Remove", in the reader's language.</summary>
		public static string EffectRemove(LanguageCode lang) => T(lang, "Rimuovi", "Remove");

		///	<summary>The label "Movement", in the reader's language.</summary>
		public static string EffectSpeedModeLabel(LanguageCode lang) => T(lang, "Movimento", "Movement");

		///	<summary>The label "Bonus", in the reader's language.</summary>
		public static string EffectInitiativeLabel(LanguageCode lang) => T(lang, "Bonus", "Bonus");

		///	<summary>The text "A number", in the reader's language.</summary>
		public static string EffectInitiativeFixed(LanguageCode lang) => T(lang, "Un numero", "A number");

		///	<summary>The text "Proficiency Bonus", in the reader's language.</summary>
		public static string EffectInitiativePb(LanguageCode lang) => T(lang, "Bonus di competenza", "Proficiency Bonus");

		///	<summary>The label "Dexterity", in the reader's language.</summary>
		public static string EffectArmorDexLabel(LanguageCode lang) => T(lang, "Destrezza", "Dexterity");

		///	<summary>The text "Plus Dexterity", in the reader's language.</summary>
		public static string EffectArmorPlusDex(LanguageCode lang) => T(lang, "Si somma la Destrezza", "Plus Dexterity");

		///	<summary>The text "Fixed value", in the reader's language.</summary>
		public static string EffectArmorFlat(LanguageCode lang) => T(lang, "Valore fisso", "Fixed value");

		///	<summary>The text "Every saving throw", in the reader's language.</summary>
		public static string EffectAllSaves(LanguageCode lang) => T(lang, "Tutti i tiri salvezza", "Every saving throw");

		///	<summary>The label "Against", in the reader's language.</summary>
		public static string EffectAgainstLabel(LanguageCode lang) => T(lang, "Contro", "Against");

		///	<summary>The text "Always", in the reader's language.</summary>
		public static string EffectAgainstAlways(LanguageCode lang) => T(lang, "Sempre", "Always");

		///	<summary>The name of each value of key, in the reader's language.</summary>
		public static string EffectAgainstName(string key, LanguageCode lang) => key switch
		{
			"spells" => T(lang, "Incantesimi", "Spells"),
			"magic" => T(lang, "Effetti magici", "Magical effects"),
			"exhaustion" => T(lang, "Indebolimento", "Exhaustion"),
			_ => ConditionName(key, lang)
		};

		///	<summary>The text of each value of key, in the reader's language.</summary>
		public static string EffectAgainstText(string key, LanguageCode lang) => key switch
		{
			"spells" => T(lang, "contro gli incantesimi", "against spells"),
			"magic" => T(lang, "contro gli effetti magici", "against magical effects"),
			_ => T(lang, $"per evitare o terminare la condizione {EffectAgainstName(key, lang).ToLowerInvariant()}", $"to avoid or end the {EffectAgainstName(key, lang).ToLowerInvariant()} condition")
		};

		///	<summary>The label "Damage", in the reader's language.</summary>
		public static string EffectUnarmedDieLabel(LanguageCode lang) => T(lang, "Danni", "Damage");

		///	<summary>The label "Kind of tool", in the reader's language.</summary>
		public static string EffectToolKindLabel(LanguageCode lang) => T(lang, "Tipo di strumento", "Kind of tool");

		///	<summary>The text "Any tool", in the reader's language.</summary>
		public static string EffectAnyTool(LanguageCode lang) => T(lang, "Qualsiasi strumento", "Any tool");

		///	<summary>The text "Saving throw advantages", in the reader's language.</summary>
		public static string SheetSaveAdvantages(LanguageCode lang) => T(lang, "Vantaggi ai tiri salvezza", "Saving throw advantages");

		///	<summary>The name of each value of mode, in the reader's language.</summary>
		public static string EffectSpeedModeName(string mode, LanguageCode lang) => mode switch
		{
			"climb" => T(lang, "Scalata", "Climb"),
			"swim" => T(lang, "Nuoto", "Swim"),
			"fly" => T(lang, "Volo", "Fly"),
			_ => mode
		};

		///	<summary>The hint "0: equal to the walking Speed.", in the reader's language.</summary>
		public static string EffectSpeedModeHint(LanguageCode lang) => T(lang, "0: pari alla velocità sul terreno.", "0: equal to the walking Speed.");

		///	<summary>The label "Among which skills", in the reader's language.</summary>
		public static string EffectSkillChoiceLabel(LanguageCode lang) => T(lang, "Tra quali abilità", "Among which skills");

		///	<summary>The hint "None selected: any skill.", in the reader's language.</summary>
		public static string EffectSkillChoiceHint(LanguageCode lang) => T(lang, "Nessuna selezionata: qualsiasi abilità.", "None selected: any skill.");

		///	<summary>The label "Which feat", in the reader's language.</summary>
		public static string EffectFeatChoiceLabel(LanguageCode lang) => T(lang, "Quale talento", "Which feat");

		///	<summary>The text "An Origin feat", in the reader's language.</summary>
		public static string EffectFeatOrigin(LanguageCode lang) => T(lang, "Un talento delle origini", "An Origin feat");

		///	<summary>The text "Any feat", in the reader's language.</summary>
		public static string EffectFeatAny(LanguageCode lang) => T(lang, "Qualsiasi talento", "Any feat");

		///	<summary>The label "Spell", in the reader's language.</summary>
		public static string EffectSpellLabel(LanguageCode lang) => T(lang, "Incantesimo", "Spell");

		///	<summary>The label "List", in the reader's language.</summary>
		public static string EffectSpellListLabel(LanguageCode lang) => T(lang, "Lista", "List");

		///	<summary>The text "Chosen (Int, Wis or Cha)", in the reader's language.</summary>
		public static string EffectAbilityChosen(LanguageCode lang) => T(lang, "A scelta (Int, Sag o Car)", "Chosen (Int, Wis or Cha)");

		///	<summary>The text of each value of group, in the reader's language.</summary>
		public static string EffectGroup(int group, LanguageCode lang) => group switch
		{
			1 => T(lang, "Bonus +N", "+N bonus"),
			2 => T(lang, "Competenze", "Training"),
			3 => T(lang, "Difese, sensi e movimento", "Defences, senses and movement"),
			5 => T(lang, "Automazioni", "Automations"),
			6 => T(lang, "Scelte e incantesimi della specie", "Species choices and spells"),
			_ => T(lang, "Caratteristiche e risorse", "Abilities and resources")
		};

		///	<summary>The group of the effect editor a kind of effect belongs to.</summary>
		public static int EffectGroupOf(RuleEffectKind kind) => (int)kind switch
		{
			< 20 => 1,
			< 30 => 2,
			< 40 => 3,
			< 50 => 4,
			< 60 => 5,
			_ => 6
		};

		///	<summary>The name of each rule effect kind, in the reader's language.</summary>
		public static string EffectKindName(RuleEffectKind kind, LanguageCode lang) => kind switch
		{
			RuleEffectKind.ArmorClass => T(lang, "+N alla Classe Armatura", "+N to Armor Class"),
			RuleEffectKind.SavingThrows => T(lang, "+N a tutti i tiri salvezza", "+N to all saving throws"),
			RuleEffectKind.AbilityChecks => T(lang, "+N a tutte le prove di caratteristica", "+N to all ability checks"),
			RuleEffectKind.Initiative => T(lang, "+N all'Iniziativa", "+N to Initiative"),
			RuleEffectKind.Speed => T(lang, "+N alla velocità", "+N to Speed"),
			RuleEffectKind.MaxHitPoints => T(lang, "+N ai punti ferita massimi", "+N to hit point maximum"),
			RuleEffectKind.MaxHitPointsPerLevel => T(lang, "+N punti ferita massimi per livello", "+N hit point maximum per level"),
			RuleEffectKind.SpellAttack => T(lang, "+N al tiro per colpire degli incantesimi", "+N to spell attacks"),
			RuleEffectKind.SpellSaveDc => T(lang, "+N alla CD degli incantesimi", "+N to spell save DC"),
			RuleEffectKind.AbilityScore => T(lang, "+N a un punteggio di caratteristica", "+N to an ability score"),
			RuleEffectKind.Skill => T(lang, "+N a un'abilità", "+N to a skill"),
			RuleEffectKind.SavingThrow => T(lang, "+N a un tiro salvezza", "+N to one saving throw"),
			RuleEffectKind.SkillProficiency => T(lang, "Competenza in un'abilità", "Skill proficiency"),
			RuleEffectKind.Expertise => T(lang, "Maestria in un'abilità", "Skill expertise"),
			RuleEffectKind.SaveProficiency => T(lang, "Competenza in un tiro salvezza", "Saving throw proficiency"),
			RuleEffectKind.WeaponTraining => T(lang, "Addestramento nelle armi", "Weapon training"),
			RuleEffectKind.ArmorTraining => T(lang, "Addestramento nelle armature", "Armor training"),
			RuleEffectKind.ToolProficiency => T(lang, "Competenza in uno strumento", "Tool proficiency"),
			RuleEffectKind.Language => T(lang, "Una lingua", "A language"),
			RuleEffectKind.Resistance => T(lang, "Resistenza a un tipo di danno", "Damage resistance"),
			RuleEffectKind.Immunity => T(lang, "Immunità a un tipo di danno", "Damage immunity"),
			RuleEffectKind.Darkvision => T(lang, "Scurovisione", "Darkvision"),
			RuleEffectKind.ExtraAbility => T(lang, "Una caratteristica in più", "An extra ability score"),
			RuleEffectKind.Resource => T(lang, "Una risorsa con usi che si ricaricano", "A resource with uses that come back"),
			RuleEffectKind.Ability => T(lang, "Capacità da usare al tavolo (dadi, cura, risorsa)", "A feature to use at the table (dice, healing, resource)"),
			RuleEffectKind.OnHitDamage => T(lang, "Danni in più sui colpi", "Extra damage on a hit"),
			RuleEffectKind.SpeedMode => T(lang, "Velocità di scalata, nuoto o volo", "Climb, swim or fly Speed"),
			RuleEffectKind.NaturalArmor => T(lang, "Armatura naturale", "Natural armor"),
			RuleEffectKind.SaveAdvantage => T(lang, "Vantaggio ai tiri salvezza", "Advantage on saving throws"),
			RuleEffectKind.UnarmedStrike => T(lang, "Arma naturale (colpo senz'armi)", "Natural weapon (Unarmed Strike)"),
			RuleEffectKind.ToolChoice => T(lang, "Strumenti a scelta", "Tools to choose"),
			RuleEffectKind.SkillChoice => T(lang, "Abilità a scelta", "Skills to choose"),
			RuleEffectKind.FeatChoice => T(lang, "Un talento a scelta", "A feat to choose"),
			RuleEffectKind.InnateSpell => T(lang, "Incantesimo innato", "Innate spell"),
			RuleEffectKind.CantripChoice => T(lang, "Trucchetti a scelta", "Cantrips to choose"),
			_ => kind.ToString()
		};

		///	<summary>The name of each resource uses, in the reader's language.</summary>
		public static string EffectUsesName(ResourceUses uses, LanguageCode lang) => uses switch
		{
			ResourceUses.AbilityModifier => T(lang, "Modificatore di caratteristica + N", "Ability modifier + N"),
			ResourceUses.ProficiencyBonus => T(lang, "Bonus di competenza + N", "Proficiency bonus + N"),
			ResourceUses.CharacterLevel => T(lang, "Livello del personaggio + N", "Character level + N"),
			_ => T(lang, "Numero fisso", "Fixed number")
		};

		///	<summary>The name of each value of text, in the reader's language.</summary>
		public static string EffectArmorName(string text, LanguageCode lang) => text switch
		{
			"light" => T(lang, "armature leggere", "light armor"),
			"medium" => T(lang, "armature medie", "medium armor"),
			"heavy" => T(lang, "armature pesanti", "heavy armor"),
			"shield" => T(lang, "scudi", "shields"),
			_ => text
		};

		///	<summary>The name of each value of text, in the reader's language.</summary>
		public static string EffectWeaponName(string text, LanguageCode lang) => text switch
		{
			"simple" => T(lang, "armi semplici", "simple weapons"),
			"martial" => T(lang, "armi da guerra", "martial weapons"),
			_ => text
		};

		//	Distances: stored in feet, shown in metres in Italian (5 ft = 1,5 m)
		public static string Distance(int feet, LanguageCode lang) => lang == LanguageCode.It
			? $"{(feet * 0.3m).ToString("0.#", System.Globalization.CultureInfo.GetCultureInfo("it-IT"))} m"
			: $"{feet} ft";

		private static string Signed(int value) => value >= 0 ? $"+{value}" : $"−{-value}";

		///	<summary>
		///	One effect as a sentence ("+2 all'Iniziativa", "Resistenza ai danni da fuoco", "Nuova caratteristica: Fortuna (FRT)").
		///	The added abilities of the same list name the ability keys.
		///	</summary>
		public static string EffectText(RuleEffect e, IEnumerable<RuleEffect>? siblings, LanguageCode lang)
		{
			var it = lang == LanguageCode.It;
			string Ability()
			{
				if (e.Ability is { } a && Enum.IsDefined(a))
				{
					return FeatPrerequisiteFormatter.AbilityName(a, lang);
				}
				var extra = siblings?.FirstOrDefault(x => x.Kind == RuleEffectKind.ExtraAbility && string.Equals(x.Key, e.AbilityKey, StringComparison.OrdinalIgnoreCase));
				return extra?.Name(lang) ?? e.AbilityKey ?? "?";
			}
			var skill = e.Skill is { } s ? GameTerms.SkillName(s, lang) : "?";
			var damage = e.DamageType is { } d ? EquipmentTerms.DamageTypeName(d, lang) : "?";
			var text = e.Kind switch
			{
				RuleEffectKind.ArmorClass => T(lang, $"{Signed(e.Value)} alla Classe Armatura", $"{Signed(e.Value)} to Armor Class"),
				RuleEffectKind.SavingThrows => T(lang, $"{Signed(e.Value)} a tutti i tiri salvezza", $"{Signed(e.Value)} to all saving throws"),
				RuleEffectKind.AbilityChecks => T(lang, $"{Signed(e.Value)} a tutte le prove di caratteristica", $"{Signed(e.Value)} to all ability checks"),
				RuleEffectKind.Initiative => e.Text == HomebrewChoices.ProficiencyBonus
					? T(lang, "Bonus di competenza all'Iniziativa", "Proficiency Bonus to Initiative")
					: T(lang, $"{Signed(e.Value)} all'Iniziativa", $"{Signed(e.Value)} to Initiative"),
				RuleEffectKind.NaturalArmor => e.Text == "dex"
					? T(lang, $"CA base {e.Value} + Destrezza senza armatura (o se migliore)", $"Base AC {e.Value} + Dexterity without armor (or when better)")
					: T(lang, $"CA base {e.Value} (la Destrezza non conta)", $"Base AC {e.Value} (Dexterity does not count)"),
				RuleEffectKind.SaveAdvantage => T(lang,
					$"Vantaggio ai tiri salvezza{(e.Ability is { } sa ? $" su {FeatPrerequisiteFormatter.AbilityName(sa, lang)}" : string.Empty)}{(string.IsNullOrEmpty(e.Text) ? string.Empty : $" {EffectAgainstText(e.Text, lang)}")}",
					$"Advantage on {(e.Ability is { } sa2 ? FeatPrerequisiteFormatter.AbilityName(sa2, lang) + " " : string.Empty)}saving throws{(string.IsNullOrEmpty(e.Text) ? string.Empty : $" {EffectAgainstText(e.Text, lang)}")}"),
				RuleEffectKind.UnarmedStrike => T(lang, $"Colpo senz'armi ({e.Name(lang)}): {e.Roll} + Forza, danni {damage.ToLowerInvariant()}",
					$"Unarmed Strike ({e.Name(lang)}): {e.Roll} + Strength {damage.ToLowerInvariant()} damage"),
				RuleEffectKind.ToolChoice => T(lang, $"Competenza in {e.Value} strumento/i a scelta ({ToolKinds()})", $"Proficiency with {e.Value} tool(s) of your choice ({ToolKinds()})"),
				RuleEffectKind.Speed => T(lang, $"{(e.Value >= 0 ? "+" : "−")}{Distance(Math.Abs(e.Value), lang)} alla velocità", $"{(e.Value >= 0 ? "+" : "−")}{Distance(Math.Abs(e.Value), lang)} to Speed"),
				RuleEffectKind.MaxHitPoints => T(lang, $"{Signed(e.Value)} ai punti ferita massimi", $"{Signed(e.Value)} to hit point maximum"),
				RuleEffectKind.MaxHitPointsPerLevel => T(lang, $"{Signed(e.Value)} punti ferita massimi per livello", $"{Signed(e.Value)} hit point maximum per level"),
				RuleEffectKind.SpellAttack => T(lang, $"{Signed(e.Value)} al tiro per colpire degli incantesimi", $"{Signed(e.Value)} to spell attacks"),
				RuleEffectKind.SpellSaveDc => T(lang, $"{Signed(e.Value)} alla CD degli incantesimi", $"{Signed(e.Value)} to spell save DC"),
				RuleEffectKind.AbilityScore => T(lang, $"{Signed(e.Value)} a {Ability()}", $"{Signed(e.Value)} to {Ability()}"),
				RuleEffectKind.Skill => T(lang, $"{Signed(e.Value)} a {skill}", $"{Signed(e.Value)} to {skill}"),
				RuleEffectKind.SavingThrow => T(lang, $"{Signed(e.Value)} ai tiri salvezza su {Ability()}", $"{Signed(e.Value)} to {Ability()} saving throws"),
				RuleEffectKind.SkillProficiency => T(lang, $"Competenza in {skill}", $"Proficiency in {skill}"),
				RuleEffectKind.Expertise => T(lang, $"Maestria in {skill}", $"Expertise in {skill}"),
				RuleEffectKind.SaveProficiency => T(lang, $"Competenza nei tiri salvezza su {Ability()}", $"Proficiency in {Ability()} saving throws"),
				RuleEffectKind.WeaponTraining => T(lang, $"Addestramento: {EffectWeaponName(e.Text ?? "?", lang)}", $"Training: {EffectWeaponName(e.Text ?? "?", lang)}"),
				RuleEffectKind.ArmorTraining => T(lang, $"Addestramento: {EffectArmorName(e.Text ?? "?", lang)}", $"Training: {EffectArmorName(e.Text ?? "?", lang)}"),
				RuleEffectKind.ToolProficiency => T(lang, $"Competenza: {e.Text}", $"Proficiency: {e.Text}"),
				RuleEffectKind.Language => T(lang, $"Lingua: {e.Text}", $"Language: {e.Text}"),
				RuleEffectKind.Resistance => T(lang, $"Resistenza ai danni {damage}", $"Resistance to {damage} damage"),
				RuleEffectKind.Immunity => T(lang, $"Immunità ai danni {damage}", $"Immunity to {damage} damage"),
				RuleEffectKind.Darkvision => T(lang, $"Scurovisione {Distance(e.Value, lang)}", $"Darkvision {Distance(e.Value, lang)}"),
				RuleEffectKind.ExtraAbility => T(lang, $"Nuova caratteristica: {e.Name(lang)} ({e.Short(lang)})", $"New ability score: {e.Name(lang)} ({e.Short(lang)})")
					+ (e.Save ? T(lang, ", con tiro salvezza", ", with a saving throw") : string.Empty),
				RuleEffectKind.Resource => T(lang, $"Risorsa: {e.Name(lang)}, {UsesText(e, Ability, lang)}, si ricarica con {ResetText(e.Reset, lang)}",
					$"Resource: {e.Name(lang)}, {UsesText(e, Ability, lang)}, comes back on {ResetText(e.Reset, lang)}"),
				RuleEffectKind.Ability => T(lang, $"Capacità: {e.Name(lang)} ({EffectSlotName(e.Slot ?? FeatureSlot.Action, lang)})", $"Feature: {e.Name(lang)} ({EffectSlotName(e.Slot ?? FeatureSlot.Action, lang)})")
					+ (string.IsNullOrWhiteSpace(e.Roll) ? string.Empty : T(lang, $", tira {e.Roll}", $", rolls {e.Roll}"))
					+ (e.Outcome == "heal" ? T(lang, " e recupera punti ferita", " and heals") : e.Outcome == "temp" ? T(lang, " in punti ferita temporanei", " as temporary hit points") : string.Empty)
					+ (e.Resource is { } spends ? T(lang, $", spende un uso di {spends}", $", spends one use of {spends}") : string.Empty),
				RuleEffectKind.OnHitDamage => T(lang, $"{e.Name(lang)}: +{e.Roll} danni{(e.DamageType is null ? string.Empty : $" {damage}")} sui colpi {AttacksName(e.Attacks, lang)}",
						$"{e.Name(lang)}: +{e.Roll}{(e.DamageType is null ? string.Empty : $" {damage}")} damage on {AttacksName(e.Attacks, lang)} hits")
					+ (e.OncePerTurn ? T(lang, ", una volta per turno", ", once per turn") : string.Empty)
					+ (e.Automatic && e.Resource is null ? T(lang, ", sempre", ", always") : T(lang, ", a scelta", ", when chosen"))
					+ (e.Resource is { } paid ? T(lang, $", spende un uso di {paid}", $", spends one use of {paid}") : string.Empty),
				RuleEffectKind.SpeedMode => T(lang, $"Velocità di {EffectSpeedModeName(e.Text ?? "?", lang).ToLowerInvariant()} {(e.Value > 0 ? Distance(e.Value, lang) : "pari alla velocità")}",
					$"{EffectSpeedModeName(e.Text ?? "?", lang)} Speed {(e.Value > 0 ? Distance(e.Value, lang) : "equal to your Speed")}"),
				RuleEffectKind.SkillChoice => HomebrewChoices.SkillsOf(e.Text).Skills is { Count: > 0 } skills
					? T(lang, $"Competenza in {e.Value} abilità a scelta tra {string.Join(", ", skills.Select(x => GameTerms.SkillName(x, lang)))}",
						$"Proficiency in {e.Value} skill(s) of your choice among {string.Join(", ", skills.Select(x => GameTerms.SkillName(x, lang)))}")
					: T(lang, $"Competenza in {e.Value} abilità a scelta", $"Proficiency in {e.Value} skill(s) of your choice"),
				RuleEffectKind.FeatChoice => e.Text == "origin" ? T(lang, "Un talento delle origini a scelta", "An Origin feat of your choice") : T(lang, "Un talento a scelta", "A feat of your choice"),
				RuleEffectKind.InnateSpell => T(lang, $"Incantesimo: {SpellName()}, con {SpellAbility()}", $"Spell: {SpellName()}, with {SpellAbility()}"),
				RuleEffectKind.CantripChoice => T(lang, $"{e.Value} trucchetti a scelta dalla lista {ListName()}, con {SpellAbility()}",
					$"{e.Value} cantrip(s) of your choice from the {ListName()} list, with {SpellAbility()}"),
				_ => e.Kind.ToString()
			};
			string ToolKinds() => string.IsNullOrEmpty(e.Text) ? EffectAnyTool(lang).ToLowerInvariant()
				: string.Join(", ", (HomebrewChoices.ToolCategoriesOf(e.Text) ?? Array.Empty<ToolCategory>()).Select(c => EquipmentTerms.ToolCategoryName(c, lang).ToLowerInvariant()));
			string SpellName() => string.IsNullOrWhiteSpace(e.NameIt ?? e.NameEn) ? e.Text ?? "?" : e.Name(lang);
			string SpellAbility() => e.AbilityKey == HomebrewChoices.ChosenAbility ? EffectAbilityChosen(lang).ToLowerInvariant() : Ability();
			string ListName() => HomebrewChoices.ListOf(e.Text) is { } list ? GameTerms.ClassName(list, lang) : "?";
			return e.Level > 1 ? text + T(lang, $" (dal {e.Level}° livello)", $" (from level {e.Level})") : text;
		}

		///	<summary>The name of each feature slot, in the reader's language.</summary>
		public static string EffectSlotName(FeatureSlot slot, LanguageCode lang) => slot switch
		{
			FeatureSlot.Bonus => T(lang, "azione bonus", "bonus action"),
			FeatureSlot.Reaction => T(lang, "reazione", "reaction"),
			FeatureSlot.Free => T(lang, "senza azione", "no action"),
			_ => T(lang, "azione", "action")
		};

		///	<summary>The name of each attack reach filter, in the reader's language.</summary>
		public static string AttacksName(AttackReachFilter attacks, LanguageCode lang) => attacks switch
		{
			AttackReachFilter.Melee => T(lang, "in mischia", "melee"),
			AttackReachFilter.Ranged => T(lang, "a distanza", "ranged"),
			_ => T(lang, "con armi e colpi senz'armi", "weapon and unarmed")
		};

		///	<summary>The name of each value of outcome, in the reader's language.</summary>
		public static string EffectOutcomeName(string? outcome, LanguageCode lang) => outcome switch
		{
			"heal" => T(lang, "Recupera punti ferita", "Heals"),
			"temp" => T(lang, "Punti ferita temporanei", "Temporary hit points"),
			_ => T(lang, "Solo il tiro (danni o altro)", "Just the roll (damage or else)")
		};

		///	<summary>The label "Dice", in the reader's language.</summary>
		public static string EffectRollLabel(LanguageCode lang) => T(lang, "Dadi", "Dice");

		///	<summary>
		///	The hint "E.g. 2d6+MOD, PBd4, 1d10+LV (MOD: modifier, PB: proficiency bonus, LV: level)", in the reader's
		///	language.
		///	</summary>
		public static string EffectRollHint(LanguageCode lang) => T(lang, "Es. 2d6+MOD, PBd4, 1d10+LV (MOD: modificatore, PB: bonus di competenza, LV: livello)", "E.g. 2d6+MOD, PBd4, 1d10+LV (MOD: modifier, PB: proficiency bonus, LV: level)");

		///	<summary>The label "When", in the reader's language.</summary>
		public static string EffectSlotLabel(LanguageCode lang) => T(lang, "Quando", "When");

		///	<summary>The label "The roll", in the reader's language.</summary>
		public static string EffectOutcomeLabel(LanguageCode lang) => T(lang, "Il tiro", "The roll");

		///	<summary>The label "Spends one use of", in the reader's language.</summary>
		public static string EffectResourceLabel(LanguageCode lang) => T(lang, "Spende un uso di", "Spends one use of");

		///	<summary>The text "No resource", in the reader's language.</summary>
		public static string EffectNoResource(LanguageCode lang) => T(lang, "Nessuna risorsa", "No resource");

		///	<summary>The label "On attacks", in the reader's language.</summary>
		public static string EffectAttacksLabel(LanguageCode lang) => T(lang, "Sugli attacchi", "On attacks");

		///	<summary>The text "Once per turn", in the reader's language.</summary>
		public static string EffectOncePerTurn(LanguageCode lang) => T(lang, "Una volta per turno", "Once per turn");

		///	<summary>The text "Always added (without asking)", in the reader's language.</summary>
		public static string EffectAutomatic(LanguageCode lang) => T(lang, "Sempre aggiunto (senza chiedere)", "Always added (without asking)");

		///	<summary>The label "Note for the table", in the reader's language.</summary>
		public static string EffectNoteLabel(LanguageCode lang) => T(lang, "Nota per il tavolo", "Note for the table");

		///	<summary>
		///	The hint "Features show in the quick sheet of the table with their dice and uses;…", in the reader's
		///	language.
		///	</summary>
		public static string EffectAutomationHint(LanguageCode lang) => T(lang,
			"Le capacità compaiono nella scheda rapida del tavolo con i loro dadi e gli usi; i danni in più si scelgono prima di tirare i danni di un attacco.",
			"Features show in the quick sheet of the table with their dice and uses; extra damage is chosen before rolling the damage of an attack.");

		private static string UsesText(RuleEffect e, Func<string> ability, LanguageCode lang)
		{
			var plus = e.Value == 0 ? string.Empty : $" {Signed(e.Value)}";
			return e.Uses switch
			{
				ResourceUses.AbilityModifier => T(lang, $"usi pari al modificatore di {ability()}{plus}", $"uses equal to the {ability()} modifier{plus}"),
				ResourceUses.ProficiencyBonus => T(lang, $"usi pari al bonus di competenza{plus}", $"uses equal to the proficiency bonus{plus}"),
				ResourceUses.CharacterLevel => T(lang, $"usi pari al livello{plus}", $"uses equal to the level{plus}"),
				_ => T(lang, e.Value == 1 ? "1 uso" : $"{e.Value} usi", e.Value == 1 ? "1 use" : $"{e.Value} uses")
			};
		}

		private static string ResetText(ResourceReset reset, LanguageCode lang) => reset switch
		{
			ResourceReset.ShortRest => ResetShortRest(lang),
			ResourceReset.OneOnShortRest => ResetOneOnShortRest(lang),
			_ => ResetLongRest(lang)
		};
	}
}
