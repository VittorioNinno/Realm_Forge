using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.SpellsData;

///	<summary>
///	Zone of Truth (2024 ruleset). SRD 5.2 text (CC BY 4.0) in English; the Italian text is a RealmForge translation that uses the official Italian game terms.
///	</summary>
public static class ZoneOfTruth2024Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid SpellId = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "zone-of-truth");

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
			Level = 2,
			School = SpellSchool.Enchantment,
			Classes = new List<SpellcastingClass> { SpellcastingClass.Bard, SpellcastingClass.Cleric, SpellcastingClass.Paladin },
			Ritual = false,
			Concentration = false,
			Verbal = true,
			Somatic = true,
			Material = false,
			Translations = new List<SpellTranslation>
			{
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "zone-of-truth", "en"),
					Language = LanguageCode.En,
					Name = "Zone of Truth",
					CastingTime = "Action",
					Range = "60 feet",
					Duration = "10 minutes",
					MaterialComponent = null,
					Description = "You create a magical zone that guards against deception in a 15-foot-radius Sphere centered on a point within range. Until the spell ends, a creature that enters the spell's area for the first time on a turn or starts its turn there makes a Charisma saving throw. On a failed save, a creature can't speak a deliberate lie while in the radius. You know whether a creature succeeds or fails on this save.\n\nAn affected creature is aware of the spell and can avoid answering questions to which it would normally respond with a lie. Such a creature can be evasive yet must be truthful.",
					HigherLevels = null
				},
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2024, "spell", "zone-of-truth", "it"),
					Language = LanguageCode.It,
					Name = "Zona di Verità",
					CastingTime = "Azione",
					Range = "18 metri",
					Duration = "10 minuti",
					MaterialComponent = null,
					Description = "L'incantatore crea una zona magica che protegge dall'inganno in una sfera del raggio di 4,5 metri centrata su un punto entro gittata. Finché l'incantesimo non termina, una creatura che entra nell'area dell'incantesimo per la prima volta in un turno o vi inizia il proprio turno effettua un tiro salvezza su Carisma. Se lo fallisce, una creatura non può pronunciare una menzogna deliberata finché si trova nel raggio. L'incantatore sa se una creatura supera o fallisce questo tiro salvezza.\n\nUna creatura influenzata è consapevole dell'incantesimo e può evitare di rispondere alle domande a cui normalmente risponderebbe con una menzogna. Una tale creatura può essere evasiva, ma deve dire la verità.",
					HigherLevels = null
				}
			}
		};
	}
}
