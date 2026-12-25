using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the ready-made heroes: the choice in the wizard and their page for the admins.</summary>
	public static partial class UiText
	{
		public static string HeroesTitle(LanguageCode lang) => T(lang, "Nessuna idea? Parti da un eroe pronto", "No idea yet? Start from a ready-made hero");
		public static string HeroesHint(LanguageCode lang) => T(lang,
			"Tutte le scelte sono già fatte: puoi cambiarle in ogni passaggio prima di salvare.",
			"Every choice is already made: you can change any of them in each step before saving.");
		public static string HeroUnavailable(LanguageCode lang) => T(lang, "Questo eroe non si può usare in questo momento.", "This hero cannot be used right now.");

		public static string AdminTabHeroes(LanguageCode lang) => T(lang, "Eroi pronti", "Ready-made heroes");
		public static string AdminHeroesHint(LanguageCode lang) => T(lang,
			"Gli eroi che i giocatori possono scegliere creando un personaggio. Per cambiarne uno: le regole si prendono da un tuo personaggio di livello 1 della stessa edizione, poi i testi in italiano e inglese, poi il nome dell'eroe da riscrivere per confermare.",
			"The heroes players can pick when creating a character. To change one: the rules come from one of your level 1 characters of the same edition, then the texts in Italian and English, then the hero's name typed again to confirm.");
		public static string AdminHeroCustomized(LanguageCode lang) => T(lang, "Modificato", "Changed");
		public static string AdminHeroInvalid(LanguageCode lang) => T(lang, "Da sistemare", "Needs fixing");
		public static string AdminHeroChanged(DateTimeOffset at, string? by, LanguageCode lang) => by is null
			? T(lang, $"modificato il {FormatDateTime(at, lang)}", $"changed on {FormatDateTime(at, lang)}")
			: T(lang, $"modificato da {by} il {FormatDateTime(at, lang)}", $"changed by {by} on {FormatDateTime(at, lang)}");
		public static string AdminHeroReset(LanguageCode lang) => T(lang, "Ripristina originale", "Restore original");
		public static string AdminHeroResetConfirm(string name, LanguageCode lang) => T(lang,
			$"L'eroe torna alla versione originale: regole e testi modificati vanno persi. Scrivi «{name}» per confermare.",
			$"The hero goes back to its original version: the changed rules and texts are lost. Type \"{name}\" to confirm.");
		public static string AdminHeroEditTitle(string name, LanguageCode lang) => T(lang, $"Modifica eroe: {name}", $"Edit hero: {name}");
		public static string AdminHeroStep(int step, LanguageCode lang) => step switch
		{
			1 => T(lang, "Regole", "Rules"),
			2 => T(lang, "Testi", "Texts"),
			_ => T(lang, "Conferma", "Confirm")
		};
		public static string AdminHeroRulesHint(LanguageCode lang) => T(lang,
			"Scegli da quale personaggio prendere specie, classe, background, caratteristiche, competenze, incantesimi ed equipaggiamento. Il personaggio non viene toccato.",
			"Choose the character to take species, class, background, abilities, proficiencies, spells and equipment from. The character is not changed.");
		public static string AdminHeroKeepRules(LanguageCode lang) => T(lang, "Mantieni le regole attuali (cambio solo i testi)", "Keep the current rules (change the texts only)");
		public static string AdminHeroNoCharacters(RulesetVersion ruleset, LanguageCode lang) => T(lang,
			$"Non hai personaggi di livello 1 in {FormatRuleset(ruleset, lang)}: creane uno per usarne le regole.",
			$"You have no level 1 characters in {FormatRuleset(ruleset, lang)}: create one to use its rules.");
		public static string AdminHeroSourceFailed(LanguageCode lang) => T(lang, "Non riesco a leggere questo personaggio.", "This character cannot be read.");
		public static string AdminHeroHomebrew(LanguageCode lang) => T(lang,
			"Questo personaggio usa contenuti Homebrew: un eroe pronto può usare solo i contenuti di base.",
			"This character uses Homebrew content: a ready-made hero can only use Base content.");
		public static string AdminHeroNamesNeeded(LanguageCode lang) => T(lang, "Serve un nome in entrambe le lingue.", "A name is needed in both languages.");
		public static string AdminHeroNext(LanguageCode lang) => T(lang, "Avanti", "Next");
		public static string AdminHeroSave(LanguageCode lang) => T(lang, "Salva eroe", "Save hero");
		public static string AdminHeroSameRules(LanguageCode lang) => T(lang, "Le regole restano quelle attuali; cambiano solo i testi.", "The rules stay as they are; only the texts change.");
		public static string AdminHeroNewRules(string character, LanguageCode lang) => T(lang,
			$"Le regole dell'eroe saranno sostituite con quelle di «{character}».",
			$"The hero's rules will be replaced with the ones of \"{character}\".");
		public static string AdminHeroConfirm(string name, LanguageCode lang) => T(lang, $"Scrivi «{name}» per confermare", $"Type \"{name}\" to confirm");
		public static string AdminHeroConcept(LanguageCode lang) => T(lang, "In una riga", "In one line");
		public static string AdminHeroAppearance(LanguageCode lang) => T(lang, "Aspetto", "Appearance");
		public static string AdminHeroBackstory(LanguageCode lang) => T(lang, "Storia", "Backstory");
		public static string AdminHeroPersonality(LanguageCode lang) => T(lang, "Personalità", "Personality");
		public static string AdminHeroTraits(LanguageCode lang) => T(lang, "Tratti", "Traits");
		public static string AdminHeroIdeals(LanguageCode lang) => T(lang, "Ideali", "Ideals");
		public static string AdminHeroBonds(LanguageCode lang) => T(lang, "Legami", "Bonds");
		public static string AdminHeroFlaws(LanguageCode lang) => T(lang, "Difetti", "Flaws");
	}
}
