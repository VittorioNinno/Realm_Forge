using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the roll macros of the sheet: the card with their buttons and the editor of a macro and its steps.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The title "Macros", in the reader's language.</summary>
		public static string MacrosTitle(LanguageCode lang) => T(lang, "Macro", "Macros");

		///	<summary>The text of an empty list "No macro yet…", in the reader's language.</summary>
		public static string MacrosEmpty(LanguageCode lang) => T(lang,
			"Nessuna macro: crea un pulsante che tira più dadi in fila, come «Attacco + Punizione» o «Furtività con vantaggio».",
			"No macro yet: make a button that rolls several dice in a row, such as “Attack + Smite” or “Stealth with advantage”.");

		///	<summary>The label of the button "New macro", in the reader's language.</summary>
		public static string BtnNewMacro(LanguageCode lang) => T(lang, "Nuova macro", "New macro");

		///	<summary>The tooltip of the button that edits a macro, with its name, in the reader's language.</summary>
		public static string MacroEditTooltip(string name, LanguageCode lang) => T(lang, $"Modifica «{name}»", $"Edit “{name}”");

		///	<summary>The title "Edit the macro" or "New macro", in the reader's language.</summary>
		public static string MacroEditorTitle(bool editing, LanguageCode lang) => editing ? T(lang, "Modifica la macro", "Edit the macro") : T(lang, "Nuova macro", "New macro");

		///	<summary>The label "Name", in the reader's language.</summary>
		public static string MacroName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The placeholder "e.g. Attack + Smite", in the reader's language.</summary>
		public static string MacroNamePlaceholder(LanguageCode lang) => T(lang, "Es. Attacco + Punizione", "e.g. Attack + Smite");

		///	<summary>The title "Rolls, in order", in the reader's language.</summary>
		public static string MacroSteps(LanguageCode lang) => T(lang, "Tiri, in ordine", "Rolls, in order");

		///	<summary>The label of the button "Save the macro", in the reader's language.</summary>
		public static string BtnSaveMacro(LanguageCode lang) => T(lang, "Salva la macro", "Save the macro");

		///	<summary>The label of the button "Add a roll", in the reader's language.</summary>
		public static string BtnAddMacroStep(LanguageCode lang) => T(lang, "Aggiungi un tiro", "Add a roll");

		///	<summary>The tooltip of the button that removes a roll, in the reader's language.</summary>
		public static string MacroStepRemove(LanguageCode lang) => T(lang, "Togli questo tiro", "Remove this roll");

		///	<summary>The name of each kind of macro step, in the reader's language.</summary>
		public static string MacroStepKindName(MacroStepKind kind, LanguageCode lang) => kind switch
		{
			MacroStepKind.Check => T(lang, "Prova di caratteristica", "Ability check"),
			MacroStepKind.Save => T(lang, "Tiro salvezza", "Saving throw"),
			MacroStepKind.Skill => T(lang, "Prova di abilità", "Skill check"),
			MacroStepKind.Attack => T(lang, "Attacco con un'arma", "Weapon attack"),
			MacroStepKind.Initiative => T(lang, "Iniziativa", "Initiative"),
			_ => T(lang, "Dadi", "Dice")
		};

		///	<summary>The name of each way a macro step rolls its d20, in the reader's language.</summary>
		public static string MacroModeName(int mode, LanguageCode lang) => mode switch
		{
			1 => T(lang, "Con vantaggio", "With advantage"),
			-1 => T(lang, "Con svantaggio", "With disadvantage"),
			_ => T(lang, "Come impostato sulla scheda", "As set on the sheet")
		};

		///	<summary>The placeholder "Label shown on the roll (optional)", in the reader's language.</summary>
		public static string MacroLabelPlaceholder(LanguageCode lang) => T(lang, "Etichetta del tiro (facoltativa)", "Label shown on the roll (optional)");

		///	<summary>The placeholder "e.g. 2d8 or 1d20+DEX+PB", in the reader's language.</summary>
		public static string MacroDicePlaceholder(LanguageCode lang) => T(lang, "Es. 2d8 o 1d20+DES+BC", "e.g. 2d8 or 1d20+DEX+PB");

		///	<summary>The hint on the words a dice roll of a macro can use, in the reader's language.</summary>
		public static string MacroDiceHint(LanguageCode lang) => T(lang,
			"Puoi usare FOR, DES, COS, INT, SAG, CAR per i modificatori, BC per il bonus di competenza e LIV per il livello; 2d20kh1 tira con vantaggio.",
			"You can use STR, DEX, CON, INT, WIS, CHA for the modifiers, PB for the proficiency bonus and LV for the level; 2d20kh1 rolls with advantage.");

		///	<summary>The error "These dice cannot be read", in the reader's language.</summary>
		public static string MacroDiceInvalid(LanguageCode lang) => T(lang, "Questi dadi non si possono leggere.", "These dice cannot be read.");

		///	<summary>The text "Damage too", for an attack step, in the reader's language.</summary>
		public static string MacroWithDamage(LanguageCode lang) => T(lang, "Tira anche i danni", "Roll the damage too");

		///	<summary>The text "Choose…", in the reader's language.</summary>
		public static string MacroChoose(LanguageCode lang) => T(lang, "Scegli…", "Choose…");

		///	<summary>The error "Give the macro a name and at least one roll that can be made", in the reader's language.</summary>
		public static string MacroInvalid(LanguageCode lang) => T(lang,
			"Dai un nome alla macro e almeno un tiro completo.",
			"Give the macro a name and at least one complete roll.");

		///	<summary>The error "The sheet keeps at most {max} macros", in the reader's language.</summary>
		public static string MacroTooMany(int max, LanguageCode lang) => T(lang, $"La scheda tiene al massimo {max} macro.", $"The sheet keeps at most {max} macros.");

		///	<summary>The text "The weapon of this roll is no longer carried", in the reader's language.</summary>
		public static string MacroWeaponMissing(LanguageCode lang) => T(lang, "L'arma di questo tiro non è più nell'equipaggiamento.", "The weapon of this roll is no longer carried.");

		///	<summary>The confirmation "Delete the macro "{name}"?", with name, in the reader's language.</summary>
		public static string MacroDeleteConfirm(string name, LanguageCode lang) => T(lang, $"Eliminare la macro «{name}»?", $"Delete the macro “{name}”?");
	}
}
