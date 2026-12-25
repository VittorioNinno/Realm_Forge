using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;
using static RealmForge.Infrastructure.Persistence.Seeding.MonsterSeeder;

namespace RealmForge.Infrastructure.Persistence.Seeding.MonstersData;

///	<summary>
///	Swarm of Spiders (2014 ruleset). SRD 5.1 statblock (CC BY 4.0): English text of the SRD, Italian text of the Italian SRD.
///	</summary>
public static class SwarmOfSpiders2014Seeder
{
	///	<summary>
	///	The monster of this file as Base content: inserted at startup when missing, brought back to this version when
	///	changed.
	///	</summary>
	public static Monster Build() => Create("swarm-of-spiders", "swarm-of-insects", ContentSource.Srd51, CreatureSize.Medium, CreatureType.Beast,
		12, 22, "5d8", 20, new[] { 3, 13, 10, 1, 7, 1 }, 0.5m, 100, 2, 8,
		new Text(
			"Sciame di ragni",
			null,
			"Sciame Medio di bestie Minuscole, senza allineamento",
			"12 (armatura naturale)",
			"6 m, scalare 6 m",
			"",
			"",
			"",
			"contundenti, perforanti, taglienti",
			"",
			"affascinato, afferrato, paralizzato, pietrificato, prono, spaventato, stordito, trattenuto",
			"Percezione passiva 8, vista cieca 3 m",
			"—",
			"***Sciame.*** Lo sciame può occupare lo spazio di un'altra creatura e viceversa, e può muoversi attraverso qualsiasi apertura sufficientemente larga da far passare un insetto Minuscolo. Lo sciame non può recuperare punti ferita, né ottenere punti ferita temporanei.\n\n***Arrampicatele.*** Lo sciame ignora le restrizioni di movimento causate dalle ragnatele.\n\n***Movimenti del ragno.*** Lo sciame può scalare le superfici difficili, inclusi i soffitti (lungo i quali si muove a testa in giù), senza effettuare una prova di caratteristica.\n\n***Percezione della ragnatela.*** Finché è in contatto con una ragnatela, lo sciame conosce l'ubicazione esatta di ogni altra creatura a contatto con la stessa ragnatela.",
			"***Morsi.*** *Attacco con arma da mischia:* +3 al tiro per colpire, portata 0 m, un bersaglio nello spazio dello sciame. *Colpito:* 10 (4d4) danni perforanti o 5 (2d4) danni perforanti se lo sciame ha la metà dei suoi punti ferita o meno.",
			"",
			"",
			"",
			""),
		new Text(
			"Swarm of Spiders",
			null,
			"Medium swarm of Tiny beasts, unaligned",
			"12 (natural armor)",
			"20 ft., climb 20 ft.",
			"",
			"",
			"",
			"bludgeoning, piercing, slashing",
			"",
			"charmed, frightened, grappled, paralyzed, petrified, prone, restrained, stunned",
			"blindsight 10 ft., passive Perception 8",
			"—",
			"***Swarm.*** The swarm can occupy another creature's space and vice versa, and the swarm can move through any opening large enough for a Tiny insect. The swarm can't regain hit points or gain temporary hit points.\n\n***Spider Climb.*** The swarm can climb difficult surfaces, including upside down on ceilings, without needing to make an ability check.\n\n***Web Sense.*** While in contact with a web, the swarm knows the exact location of any other creature in contact with the same web.\n\n***Web Walker.*** The swarm ignores movement restrictions caused by webbing.",
			"***Bites.*** *Melee Weapon Attack:* +3 to hit, reach 0 ft., one target in the swarm's space. *Hit:* 10 (4d4) piercing damage, or 5 (2d4) piercing damage if the swarm has half of its hit points or fewer.",
			"",
			"",
			"",
			""));
}
