using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.SpellsData;

///	<summary>
///	Sequester (2024 ruleset). SRD 5.2 text (CC BY 4.0) in English; the Italian text is a RealmForge translation that uses the official Italian game terms.
///	</summary>
public static class Sequester2024Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid SpellId = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "sequester");

	///	<summary>
	///	The spell of this file as Base content: inserted at startup when missing, brought back to this version when
	///	changed.
	///	</summary>
	public static Spell Build()
	{
		return new Spell
		{
			Id = SpellId,
			Ruleset = RulesetVersion.Dnd5e_2024,
			IsOfficialSRD = true,
			Source = ContentSource.Srd52,
			Level = 7,
			School = SpellSchool.Transmutation,
			Classes = new List<SpellcastingClass> { SpellcastingClass.Wizard },
			Ritual = false,
			Concentration = false,
			Verbal = true,
			Somatic = true,
			Material = true,
			Translations = new List<SpellTranslation>
			{
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "sequester", "en"),
					Language = LanguageCode.En,
					Name = "Sequester",
					CastingTime = "Action",
					Range = "Touch",
					Duration = "Until dispelled",
					MaterialComponent = "gem dust worth 5,000+ GP, which the spell consumes",
					Description = "With a touch, you magically sequester an object or a willing creature. For the duration, the target has the Invisible condition and can't be targeted by Divination spells, detected by magic, or viewed remotely with magic.\n\nIf the target is a creature, it enters a state of suspended animation; it has the Unconscious condition, doesn't age, and doesn't need food, water, or air.\n\nYou can set a condition for the spell to end early. The condition can be anything you choose, but it must occur or be visible within 1 mile of the target. Examples include \"after 1,000 years\" or \"when the tarrasque awakens.\" This spell also ends if the target takes any damage.",
					HigherLevels = null
				},
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "sequester", "it"),
					Language = LanguageCode.It,
					Name = "Celare",
					CastingTime = "Azione",
					Range = "Contatto",
					Duration = "Finché non viene dissolto",
					MaterialComponent = "polvere di gemme del valore di almeno 5.000 mo, che l'incantesimo consuma",
					Description = "Con un tocco, l'incantatore isola magicamente un oggetto o una creatura consenziente. Per la durata, il bersaglio è invisibile e non può essere preso come bersaglio dagli incantesimi di divinazione, individuato dalla magia o osservato a distanza tramite la magia.\n\nSe il bersaglio è una creatura, entra in uno stato di animazione sospesa: è privo di sensi, non invecchia e non ha bisogno di cibo, acqua o aria.\n\nL'incantatore può stabilire una condizione che faccia terminare l'incantesimo prima del tempo. La condizione può essere qualsiasi cosa desideri, ma deve verificarsi o essere visibile entro 1,5 km dal bersaglio. Alcuni esempi sono \"dopo 1.000 anni\" o \"quando il tarrasque si risveglierà\". Questo incantesimo termina anche se il bersaglio subisce danni.",
					HigherLevels = null
				}
			}
		};
	}
}
