using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.SpellsData;

///	<summary>
///	Minor Illusion (2024 ruleset). SRD 5.2 text (CC BY 4.0) in English; the Italian text is a RealmForge translation that uses the official Italian game terms.
///	</summary>
public static class MinorIllusion2024Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid SpellId = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "minor-illusion");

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
			Level = 0,
			School = SpellSchool.Illusion,
			Classes = new List<SpellcastingClass> { SpellcastingClass.Bard, SpellcastingClass.Sorcerer, SpellcastingClass.Warlock, SpellcastingClass.Wizard },
			Ritual = false,
			Concentration = false,
			Verbal = false,
			Somatic = true,
			Material = true,
			Translations = new List<SpellTranslation>
			{
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "minor-illusion", "en"),
					Language = LanguageCode.En,
					Name = "Minor Illusion",
					CastingTime = "Action",
					Range = "30 feet",
					Duration = "1 minute",
					MaterialComponent = "a bit of fleece",
					Description = "You create a sound or an image of an object within range that lasts for the duration. See the descriptions below for the effects of each. The illusion ends if you cast this spell again.\n\nIf a creature takes a Study action to examine the sound or image, the creature can determine that it is an illusion with a successful Intelligence (Investigation) check against your spell save DC. If a creature discerns the illusion for what it is, the illusion becomes faint to the creature.\n\n***Sound.*** If you create a sound, its volume can range from a whisper to a scream. It can be your voice, someone else's voice, a lion's roar, a beating of drums, or any other sound you choose. The sound continues unabated throughout the duration, or you can make discrete sounds at different times before the spell ends.\n\n***Image.*** If you create an image of an object—such as a chair, muddy footprints, or a small chest—it must be no larger than a 5-foot Cube. The image can't create sound, light, smell, or any other sensory effect. Physical interaction with the image reveals it to be an illusion, since things can pass through it.",
					HigherLevels = null
				},
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "minor-illusion", "it"),
					Language = LanguageCode.It,
					Name = "Illusione Minore",
					CastingTime = "Azione",
					Range = "9 metri",
					Duration = "1 minuto",
					MaterialComponent = "un pezzetto di vello",
					Description = "L'incantatore crea entro gittata un suono o l'immagine di un oggetto che permane per la durata. Gli effetti di ciascuna opzione sono descritti sotto. L'illusione termina se l'incantatore lancia di nuovo questo incantesimo.\n\nSe una creatura effettua l'azione di Studio per esaminare il suono o l'immagine, può capire che si tratta di un'illusione superando una prova di Intelligenza (Indagare) contro la CD del tiro salvezza degli incantesimi dell'incantatore. Se una creatura riconosce l'illusione per ciò che è, l'illusione si affievolisce per quella creatura.\n\n***Suono.*** Se l'incantatore crea un suono, il suo volume può variare da un sussurro a un urlo. Può trattarsi della voce dell'incantatore, della voce di qualcun altro, del ruggito di un leone, di un rullo di tamburi o di qualsiasi altro suono a sua scelta. Il suono prosegue senza interruzioni per tutta la durata, oppure l'incantatore può produrre suoni distinti in momenti diversi prima che l'incantesimo termini.\n\n***Immagine.*** Se l'incantatore crea l'immagine di un oggetto (come una sedia, delle impronte fangose o un piccolo scrigno), l'immagine non deve essere più grande di un cubo con spigolo di 1,5 metri. L'immagine non può produrre suoni, luce, odori o altri effetti sensoriali. L'interazione fisica con l'immagine rivela che si tratta di un'illusione, perché le cose possono attraversarla.",
					HigherLevels = null
				}
			}
		};
	}
}
