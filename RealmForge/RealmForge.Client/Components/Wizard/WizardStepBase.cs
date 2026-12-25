using Microsoft.AspNetCore.Components;
using RealmForge.Client.Pages;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Components.Wizard
{
	///	<summary>
	///	A step of the character wizard: it reads and changes the character through the wizard, which recomputes it.
	///	</summary>
	public abstract class WizardStepBase : ComponentBase
	{
		[Parameter, EditorRequired] public CharacterWizard W { get; set; } = default!;

		//	The reader's language
		protected LanguageCode Lang => W.Lang;

		//	The edition of the character
		protected RulesetVersion Ruleset => W.Ruleset;

		//	Whether the edition is 2024
		protected bool Is2024 => W.Is2024;

		//	Every rules choice of the character
		protected CharacterBuild Build => W.Build;

		//	The character as computed now
		protected ComputedCharacter Computed => W.Computed;

		//	The compendium of the edition
		protected CharacterContextDto Context => W.Context!;
	}
}
