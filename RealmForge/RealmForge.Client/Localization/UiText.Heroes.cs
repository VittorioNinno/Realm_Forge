using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the ready-made heroes: the choice in the wizard and their page for the admins.</summary>
	public static partial class UiText
	{
		///	<summary>The title "No idea yet? Start from a ready-made hero", in the reader's language.</summary>
		public static string HeroesTitle(LanguageCode lang) => T(lang, "Nessuna idea? Parti da un eroe pronto", "No idea yet? Start from a ready-made hero");

		///	<summary>
		///	The hint "Every choice is already made: you can change any of them in each step before…", in the reader's
		///	language.
		///	</summary>
		public static string HeroesHint(LanguageCode lang) => T(lang,
			"Tutte le scelte sono già fatte: puoi cambiarle in ogni passaggio prima di salvare.",
			"Every choice is already made: you can change any of them in each step before saving.");

		///	<summary>The text "This hero cannot be used right now.", in the reader's language.</summary>
		public static string HeroUnavailable(LanguageCode lang) => T(lang, "Questo eroe non si può usare in questo momento.", "This hero cannot be used right now.");

		///	<summary>The text "Ready-made heroes", in the reader's language.</summary>
		public static string AdminTabHeroes(LanguageCode lang) => T(lang, "Eroi pronti", "Ready-made heroes");

		///	<summary>
		///	The hint "The heroes players can pick when creating a character. To change one: the…", in the reader's
		///	language.
		///	</summary>
		public static string AdminHeroesHint(LanguageCode lang) => T(lang,
			"Gli eroi che i giocatori possono scegliere creando un personaggio. Per cambiarne uno: le regole si prendono da un tuo personaggio di livello 1 della stessa edizione, poi i testi in italiano e inglese, poi il nome dell'eroe da riscrivere per confermare.",
			"The heroes players can pick when creating a character. To change one: the rules come from one of your level 1 characters of the same edition, then the texts in Italian and English, then the hero's name typed again to confirm.");

		///	<summary>The text "Changed", in the reader's language.</summary>
		public static string AdminHeroCustomized(LanguageCode lang) => T(lang, "Modificato", "Changed");

		///	<summary>The text "Needs fixing", in the reader's language.</summary>
		public static string AdminHeroInvalid(LanguageCode lang) => T(lang, "Da sistemare", "Needs fixing");

		///	<summary>
		///	The text "changed on {at}" when by is null, else "changed by {by} on {at}", with at and by, in the
		///	reader's language.
		///	</summary>
		public static string AdminHeroChanged(DateTimeOffset at, string? by, LanguageCode lang) => by is null
			? T(lang, $"modificato il {FormatDateTime(at, lang)}", $"changed on {FormatDateTime(at, lang)}")
			: T(lang, $"modificato da {by} il {FormatDateTime(at, lang)}", $"changed by {by} on {FormatDateTime(at, lang)}");

		///	<summary>The text "Restore original", in the reader's language.</summary>
		public static string AdminHeroReset(LanguageCode lang) => T(lang, "Ripristina originale", "Restore original");

		///	<summary>
		///	The confirmation "The hero goes back to its original version: the changed rules and texts are…", with
		///	name, in the reader's language.
		///	</summary>
		public static string AdminHeroResetConfirm(string name, LanguageCode lang) => T(lang,
			$"L'eroe torna alla versione originale: regole e testi modificati vanno persi. Scrivi «{name}» per confermare.",
			$"The hero goes back to its original version: the changed rules and texts are lost. Type \"{name}\" to confirm.");

		///	<summary>The title "Edit hero: {name}", with name, in the reader's language.</summary>
		public static string AdminHeroEditTitle(string name, LanguageCode lang) => T(lang, $"Modifica eroe: {name}", $"Edit hero: {name}");

		///	<summary>The text of each value of step, in the reader's language.</summary>
		public static string AdminHeroStep(int step, LanguageCode lang) => step switch
		{
			1 => T(lang, "Regole", "Rules"),
			2 => T(lang, "Testi", "Texts"),
			_ => T(lang, "Conferma", "Confirm")
		};

		///	<summary>
		///	The hint "Choose the character to take species, class, background, abilities,…", in the reader's
		///	language.
		///	</summary>
		public static string AdminHeroRulesHint(LanguageCode lang) => T(lang,
			"Scegli da quale personaggio prendere specie, classe, background, caratteristiche, competenze, incantesimi ed equipaggiamento. Il personaggio non viene toccato.",
			"Choose the character to take species, class, background, abilities, proficiencies, spells and equipment from. The character is not changed.");

		///	<summary>The text "Keep the current rules (change the texts only)", in the reader's language.</summary>
		public static string AdminHeroKeepRules(LanguageCode lang) => T(lang, "Mantieni le regole attuali (cambio solo i testi)", "Keep the current rules (change the texts only)");

		///	<summary>
		///	The text "You have no level 1 characters in {ruleset}: create one to use its rules.", with ruleset, in
		///	the reader's language.
		///	</summary>
		public static string AdminHeroNoCharacters(RulesetVersion ruleset, LanguageCode lang) => T(lang,
			$"Non hai personaggi di livello 1 in {FormatRuleset(ruleset, lang)}: creane uno per usarne le regole.",
			$"You have no level 1 characters in {FormatRuleset(ruleset, lang)}: create one to use its rules.");

		///	<summary>The error "This character cannot be read.", in the reader's language.</summary>
		public static string AdminHeroSourceFailed(LanguageCode lang) => T(lang, "Non riesco a leggere questo personaggio.", "This character cannot be read.");

		///	<summary>
		///	The text "This character uses Homebrew content: a ready-made hero can only use Base…", in the reader's
		///	language.
		///	</summary>
		public static string AdminHeroHomebrew(LanguageCode lang) => T(lang,
			"Questo personaggio usa contenuti Homebrew: un eroe pronto può usare solo i contenuti di base.",
			"This character uses Homebrew content: a ready-made hero can only use Base content.");

		///	<summary>The text "A name is needed in both languages.", in the reader's language.</summary>
		public static string AdminHeroNamesNeeded(LanguageCode lang) => T(lang, "Serve un nome in entrambe le lingue.", "A name is needed in both languages.");

		///	<summary>The text "Next", in the reader's language.</summary>
		public static string AdminHeroNext(LanguageCode lang) => T(lang, "Avanti", "Next");

		///	<summary>The text "Save hero", in the reader's language.</summary>
		public static string AdminHeroSave(LanguageCode lang) => T(lang, "Salva eroe", "Save hero");

		///	<summary>
		///	The text "The rules stay as they are; only the texts change.", in the reader's language.
		///	</summary>
		public static string AdminHeroSameRules(LanguageCode lang) => T(lang, "Le regole restano quelle attuali; cambiano solo i testi.", "The rules stay as they are; only the texts change.");

		///	<summary>
		///	The text "The hero's rules will be replaced with the ones of “{character}”.", with character, in the
		///	reader's language.
		///	</summary>
		public static string AdminHeroNewRules(string character, LanguageCode lang) => T(lang,
			$"Le regole dell'eroe saranno sostituite con quelle di «{character}».",
			$"The hero's rules will be replaced with the ones of \"{character}\".");

		///	<summary>The confirmation "Type “{name}” to confirm", with name, in the reader's language.</summary>
		public static string AdminHeroConfirm(string name, LanguageCode lang) => T(lang, $"Scrivi «{name}» per confermare", $"Type \"{name}\" to confirm");

		///	<summary>The text "In one line", in the reader's language.</summary>
		public static string AdminHeroConcept(LanguageCode lang) => T(lang, "In una riga", "In one line");

		///	<summary>The text "Appearance", in the reader's language.</summary>
		public static string AdminHeroAppearance(LanguageCode lang) => T(lang, "Aspetto", "Appearance");

		///	<summary>The text "Backstory", in the reader's language.</summary>
		public static string AdminHeroBackstory(LanguageCode lang) => T(lang, "Storia", "Backstory");

		///	<summary>The text "Personality", in the reader's language.</summary>
		public static string AdminHeroPersonality(LanguageCode lang) => T(lang, "Personalità", "Personality");

		///	<summary>The text "Traits", in the reader's language.</summary>
		public static string AdminHeroTraits(LanguageCode lang) => T(lang, "Tratti", "Traits");

		///	<summary>The text "Ideals", in the reader's language.</summary>
		public static string AdminHeroIdeals(LanguageCode lang) => T(lang, "Ideali", "Ideals");

		///	<summary>The text "Bonds", in the reader's language.</summary>
		public static string AdminHeroBonds(LanguageCode lang) => T(lang, "Legami", "Bonds");

		///	<summary>The text "Flaws", in the reader's language.</summary>
		public static string AdminHeroFlaws(LanguageCode lang) => T(lang, "Difetti", "Flaws");
	}
}
