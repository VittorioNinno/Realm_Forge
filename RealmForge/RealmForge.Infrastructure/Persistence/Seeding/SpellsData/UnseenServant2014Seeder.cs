using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;

namespace RealmForge.Infrastructure.Persistence.Seeding.SpellsData;

///	<summary>
///	Unseen Servant (2014 ruleset). SRD 5.1 text (CC BY 4.0) in English; the Italian text is a RealmForge translation that uses the official Italian game terms.
///	</summary>
public static class UnseenServant2014Seeder
{
	//	Fixed id from DeterministicGuid: the same in every database, so that references to it never break
	public static readonly Guid SpellId = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "spell", "unseen-servant");

	///	<summary>
	///	The spell of this file as Base content: inserted at startup when missing, brought back to this version when
	///	changed.
	///	</summary>
	public static Spell Build()
	{
		return new Spell
		{
			Id = SpellId,
			Ruleset = RulesetVersion.Dnd5e_2014,
			IsOfficialSRD = true,
			Source = ContentSource.Srd51,
			Level = 1,
			School = SpellSchool.Conjuration,
			Classes = new List<SpellcastingClass> { SpellcastingClass.Bard, SpellcastingClass.Warlock, SpellcastingClass.Wizard },
			Ritual = true,
			Concentration = false,
			Verbal = true,
			Somatic = true,
			Material = true,
			Translations = new List<SpellTranslation>
			{
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "spell", "unseen-servant", "en"),
					Language = LanguageCode.En,
					Name = "Unseen Servant",
					CastingTime = "1 action",
					Range = "60 feet",
					Duration = "1 hour",
					MaterialComponent = "a piece of string and a bit of wood",
					Description = "This spell creates an invisible, mindless, shapeless force that performs simple tasks at your command until the spell ends. The servant springs into existence in an unoccupied space on the ground within range. It has AC 10, 1 hit point, and a Strength of 2, and it can't attack. If it drops to 0 hit points, the spell ends.\n\nOnce on each of your turns as a bonus action, you can mentally command the servant to move up to 15 feet and interact with an object. The servant can perform simple tasks that a human servant could do, such as fetching things, cleaning, mending, folding clothes, lighting fires, serving food, and pouring wine. Once you give the command, the servant performs the task to the best of its ability until it completes the task, then waits for your next command.\n\nIf you command the servant to perform a task that would move it more than 60 feet away from you, the spell ends.",
					HigherLevels = null
				},
				new SpellTranslation
				{
					Id = DeterministicGuid.ForSrd(RulesetVersion.Dnd5e_2014, "spell", "unseen-servant", "it"),
					Language = LanguageCode.It,
					Name = "Servitore Inosservato",
					CastingTime = "1 azione",
					Range = "18 metri",
					Duration = "1 ora",
					MaterialComponent = "un pezzo di spago e un pezzetto di legno",
					Description = "Questo incantesimo crea una forza invisibile, priva di mente e di forma, che svolge compiti semplici al comando dell'incantatore finché l'incantesimo non termina. Il servitore si materializza in uno spazio libero sul terreno entro gittata. Ha CA 10, 1 punto ferita e Forza 2, e non può attaccare. Se scende a 0 punti ferita, l'incantesimo termina.\n\nUna volta in ognuno dei suoi turni, come azione bonus, l'incantatore può ordinare mentalmente al servitore di muoversi di un massimo di 4,5 metri e di interagire con un oggetto. Il servitore può svolgere i compiti semplici che svolgerebbe un servitore umano, come prendere oggetti, pulire, rammendare, piegare abiti, accendere fuochi, servire cibo e versare vino. Una volta ricevuto il comando, il servitore svolge il compito al meglio delle sue capacità finché non lo porta a termine, poi attende il comando successivo dell'incantatore.\n\nSe l'incantatore ordina al servitore di svolgere un compito che lo porterebbe ad allontanarsi di più di 18 metri da lui, l'incantesimo termina.",
					HigherLevels = null
				}
			}
		};
	}
}
