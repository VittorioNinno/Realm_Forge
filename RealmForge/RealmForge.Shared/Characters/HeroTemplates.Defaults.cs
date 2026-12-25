using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>
///	The twelve ready-made heroes of RealmForge: one per role (front line, healer, stealth, magic, ranged, support) in each
///	edition, level 1, Base content only. Names and stories are RealmForge's own.
///	</summary>
public static partial class HeroTemplates
{
	//	The ready-made heroes as the code ships them, 2014 first
	public static readonly IReadOnlyList<HeroDefault> Defaults =
	[
		// ===== 2014 =====
		new("hero-2014-fighter", RulesetVersion.Dnd5e_2014, 1, """
			{"speciesId":"species:human","subspeciesId":"subspecies:standard-human","backgroundId":"background:soldier",
			 "build":{"backgroundTools":["item:Dice Set"],"alignment":"LawfulGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[15,13,14,8,12,10],
			  "languages":["dwarvish"],
			  "classes":[{"classId":"class:fighter","skills":["Perception","Survival"],"fightingStyle":"defense"}],
			  "levels":[{"classId":"class:fighter"}],
			  "classEquipment":["a","a","a","b"],
			  "equipmentPicks":[{"slot":"class/1/0/0","items":["item:Longsword"]}]}}
			""",
			new HeroTexts
			{
				Name = "Bren Ardaval", Concept = "Veterano della guardia di confine: scudo alzato, prima linea, sempre l'ultimo a ritirarsi.",
				Age = "34", Height = "1,85 m", Weight = "88 kg",
				Appearance = "Spalle larghe, barba corta brizzolata, una cicatrice che gli taglia il sopracciglio sinistro. La cotta di maglia è vecchia ma tenuta con cura.",
				Traits = "Parla poco e ascolta molto. Controlla le vie di fuga di ogni stanza in cui entra.",
				Ideals = "Responsabilità: chi è più forte deve stare davanti agli altri.",
				Bonds = "Porta al collo la piastrina di un compagno caduto e ha promesso di riportarla a sua figlia.",
				Flaws = "Obbedisce agli ordini anche quando sa che sono sbagliati.",
				Backstory = "Dieci anni di pattuglie sul confine settentrionale gli hanno insegnato a riconoscere un'imboscata dall'odore del fumo. Quando il suo reparto è stato sciolto senza spiegazioni ha deciso di scoprire chi l'ha voluto, una spada al fianco e nessuna fretta."
			},
			new HeroTexts
			{
				Name = "Bren Ardaval", Concept = "Border guard veteran: shield up, front line, always the last to fall back.",
				Age = "34", Height = "6'1\"", Weight = "195 lb",
				Appearance = "Broad shoulders, short greying beard, a scar cutting through his left eyebrow. The chain mail is old but well kept.",
				Traits = "Speaks little and listens a lot. Checks the ways out of every room he enters.",
				Ideals = "Responsibility: the strong stand in front of the others.",
				Bonds = "Wears a fallen comrade's tag around his neck and promised to bring it back to her daughter.",
				Flaws = "Follows orders even when he knows they are wrong.",
				Backstory = "Ten years of patrols on the northern border taught him to tell an ambush from the smell of the smoke. When his unit was disbanded without a reason he set out to find who wanted it, a sword at his side and no hurry."
			}),

		new("hero-2014-cleric", RulesetVersion.Dnd5e_2014, 2, """
			{"speciesId":"species:dwarf","subspeciesId":"subspecies:hill-dwarf","backgroundId":"background:acolyte",
			 "build":{"alignment":"NeutralGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[13,8,14,10,15,12],
			  "languages":["celestial","elvish"],
			  "classes":[{"classId":"class:cleric","subclassId":"subclass:life-domain","skills":["Medicine","Persuasion"],
			    "cantrips":["spell:guidance","spell:sacred-flame","spell:thaumaturgy"],
			    "spells":["spell:healing-word","spell:guiding-bolt","spell:sanctuary","spell:shield-of-faith"]}],
			  "levels":[{"classId":"class:cleric"}],
			  "classEquipment":["a","c","a","a",""]}}
			""",
			new HeroTexts
			{
				Name = "Thora Brannveld", Concept = "Guaritrice delle miniere: cura le ferite, rimette in piedi la compagnia, non arretra davanti ai morti che camminano.",
				Age = "86", Height = "1,30 m", Weight = "70 kg",
				Appearance = "Trecce color rame raccolte sotto l'elmo, mani segnate dal lavoro, un simbolo sacro d'argento a forma di lanterna.",
				Traits = "Canticchia inni mentre benda le ferite. Offre da mangiare a chiunque, anche ai nemici catturati.",
				Ideals = "Carità: nessuno resta indietro, nemmeno chi non lo merita.",
				Bonds = "Il tempio della lanterna nella sua valle natale, che ha giurato di riaccendere.",
				Flaws = "Si fida troppo di chi si dice pentito.",
				Backstory = "Cresciuta tra i minatori, ha imparato a curare prima ancora che a pregare. Quando un crollo ha spento la lanterna sacra del suo tempio, i sacerdoti hanno letto nel buio un presagio e l'hanno mandata nel mondo a cercare una nuova fiamma."
			},
			new HeroTexts
			{
				Name = "Thora Brannveld", Concept = "Healer of the mines: mends wounds, keeps the party standing, never backs down from the walking dead.",
				Age = "86", Height = "4'3\"", Weight = "155 lb",
				Appearance = "Copper braids tucked under her helmet, work-worn hands, a silver holy symbol shaped like a lantern.",
				Traits = "Hums hymns while she bandages wounds. Offers food to anyone, even captured enemies.",
				Ideals = "Charity: nobody is left behind, not even those who don't deserve it.",
				Bonds = "The temple of the lantern in her home valley, which she swore to light again.",
				Flaws = "Trusts too easily anyone who says they regret what they did.",
				Backstory = "Raised among miners, she learned to heal before she learned to pray. When a cave-in put out the sacred lantern of her temple, the priests read an omen in the dark and sent her into the world to find a new flame."
			}),

		new("hero-2014-rogue", RulesetVersion.Dnd5e_2014, 3, """
			{"speciesId":"species:halfling","subspeciesId":"subspecies:lightfoot","backgroundId":"background:criminal",
			 "build":{"backgroundTools":["item:Playing Card Set"],"alignment":"ChaoticGood","size":"Small","abilityMethod":"StandardArray","baseScores":[8,15,13,12,10,14],
			  "classes":[{"classId":"class:rogue","skills":["Acrobatics","Perception","SleightOfHand","Investigation"],"expertise":["Stealth","Perception"]}],
			  "levels":[{"classId":"class:rogue"}],
			  "classEquipment":["a","a","a",""]}}
			""",
			new HeroTexts
			{
				Name = "Pip Lowmeadow", Concept = "Scassinatore gentile: apre serrature, sparisce nell'ombra e colpisce dove fa più male.",
				Age = "27", Height = "0,95 m", Weight = "17 kg",
				Appearance = "Riccioli castani, occhi vivaci, un mantello pieno di tasche cucite all'interno. Sorride sempre, soprattutto quando mente.",
				Traits = "Non resiste a una serratura chiusa. Restituisce sempre il portafoglio, ma senza le monete.",
				Ideals = "Libertà: le porte chiuse sono un invito.",
				Bonds = "La vecchia banda del porto, che lo ha cresciuto quando nessun altro lo voleva.",
				Flaws = "Quando vede qualcosa di luccicante dimentica il piano.",
				Backstory = "Figlio di nessuno, cresciuto tra i moli, ha imparato a leggere le serrature prima delle parole. Un colpo andato storto lo ha messo in debito con la gilda sbagliata: ora cerca un tesoro abbastanza grande da comprarsi la libertà."
			},
			new HeroTexts
			{
				Name = "Pip Lowmeadow", Concept = "Gentle burglar: opens locks, vanishes into the shadows and strikes where it hurts most.",
				Age = "27", Height = "3'1\"", Weight = "38 lb",
				Appearance = "Brown curls, bright eyes, a cloak full of pockets sewn on the inside. Always smiling, especially when lying.",
				Traits = "Can't leave a locked door alone. Always gives the purse back, just without the coins.",
				Ideals = "Freedom: a locked door is an invitation.",
				Bonds = "The old dock crew, who raised him when nobody else wanted him.",
				Flaws = "Forgets the plan the moment something shiny comes into view.",
				Backstory = "A nobody's child raised on the piers, he learned to read locks before words. A job gone wrong left him in debt to the wrong guild: now he is after a treasure big enough to buy his freedom."
			}),

		new("hero-2014-wizard", RulesetVersion.Dnd5e_2014, 4, """
			{"speciesId":"species:elf","subspeciesId":"subspecies:high-elf","backgroundId":"background:sage",
			 "build":{"alignment":"NeutralGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[8,14,13,15,12,10],
			  "speciesCantrips":["spell:prestidigitation"],
			  "languages":["draconic","dwarvish","celestial"],
			  "classes":[{"classId":"class:wizard","skills":["Investigation","Insight"],
			    "cantrips":["spell:fire-bolt","spell:mage-hand","spell:light"],
			    "spellbook":["spell:magic-missile","spell:shield","spell:mage-armor","spell:sleep","spell:detect-magic","spell:burning-hands"],
			    "spells":["spell:magic-missile","spell:shield","spell:mage-armor","spell:sleep"]}],
			  "levels":[{"classId":"class:wizard"}],
			  "classEquipment":["a","b","a",""]}}
			""",
			new HeroTexts
			{
				Name = "Elandriel Vaysse", Concept = "Studioso di magia arcana: fuoco, scudi e incantesimi per ogni problema, purché ci sia tempo di consultare il libro.",
				Age = "142", Height = "1,78 m", Weight = "60 kg",
				Appearance = "Capelli argentei legati con un nastro d'inchiostro, dita macchiate, occhiali sottili che non gli servono ma che ama portare.",
				Traits = "Annota tutto, perfino le battute degli altri. Corregge la pronuncia dei nomi antichi.",
				Ideals = "Conoscenza: ogni segreto merita di essere capito, non per forza usato.",
				Bonds = "Il suo maestro scomparso, che gli ha lasciato un libro di incantesimi con metà delle pagine cifrate.",
				Flaws = "Sottovaluta chi non ha letto i libri giusti.",
				Backstory = "Per un secolo ha catalogato tomi in una biblioteca sulle scogliere. Poi il suo maestro è sparito lasciando solo un libro cifrato e una mappa incompleta: per decifrarli serve viaggiare, e viaggiare richiede compagni."
			},
			new HeroTexts
			{
				Name = "Elandriel Vaysse", Concept = "Scholar of the arcane: fire, shields and a spell for every problem, as long as there is time to check the book.",
				Age = "142", Height = "5'10\"", Weight = "130 lb",
				Appearance = "Silver hair tied with an ink-stained ribbon, stained fingers, thin glasses he doesn't need but loves to wear.",
				Traits = "Writes everything down, even other people's jokes. Corrects the pronunciation of ancient names.",
				Ideals = "Knowledge: every secret deserves to be understood, not necessarily used.",
				Bonds = "His vanished master, who left him a spellbook with half the pages in cipher.",
				Flaws = "Looks down on anyone who hasn't read the right books.",
				Backstory = "For a century he catalogued tomes in a library on the cliffs. Then his master disappeared, leaving only a ciphered book and an unfinished map: reading them means travelling, and travelling needs companions."
			}),

		new("hero-2014-ranger", RulesetVersion.Dnd5e_2014, 5, """
			{"speciesId":"species:elf","subspeciesId":"subspecies:wood-elf","backgroundId":"background:outlander",
			 "build":{"backgroundTools":["item:Flute"],"alignment":"ChaoticGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[12,15,13,8,14,10],
			  "languages":["sylvan","goblin"],
			  "classes":[{"classId":"class:ranger","skills":["Stealth","Nature","AnimalHandling"]}],
			  "levels":[{"classId":"class:ranger"}],
			  "classEquipment":["b","a","b",""]}}
			""",
			new HeroTexts
			{
				Name = "Kaelen Duskleaf", Concept = "Cacciatore dei boschi: colpisce da lontano, segue qualsiasi traccia e conosce ogni sentiero.",
				Age = "96", Height = "1,75 m", Weight = "62 kg",
				Appearance = "Pelle abbronzata, capelli scuri intrecciati con piume, un mantello verde scuro rattoppato con foglie cucite.",
				Traits = "Dorme meglio sotto le stelle che in una locanda. Parla agli animali come a vecchi amici.",
				Ideals = "Equilibrio: si prende dalla foresta solo ciò che serve.",
				Bonds = "Il bosco dove è nato, minacciato da una banda di goblin che taglia gli alberi sacri.",
				Flaws = "Diffida delle città e di chi ci vive.",
				Backstory = "Guardiano di un bosco di confine, ha visto i goblin spingersi ogni anno più a fondo tra gli alberi. Quando hanno bruciato la quercia del suo clan è partito per scoprire chi li guida, l'arco in spalla e due lame al fianco."
			},
			new HeroTexts
			{
				Name = "Kaelen Duskleaf", Concept = "Woodland hunter: strikes from afar, follows any trail and knows every path.",
				Age = "96", Height = "5'9\"", Weight = "135 lb",
				Appearance = "Tanned skin, dark hair braided with feathers, a dark green cloak patched with sewn-in leaves.",
				Traits = "Sleeps better under the stars than in an inn. Talks to animals like old friends.",
				Ideals = "Balance: take from the forest only what you need.",
				Bonds = "The wood he was born in, threatened by a goblin band that fells the sacred trees.",
				Flaws = "Distrusts cities and the people who live in them.",
				Backstory = "Warden of a border wood, he watched the goblins push deeper among the trees every year. When they burned his clan's oak he set out to find who leads them, bow on his back and two blades at his side."
			}),

		new("hero-2014-bard", RulesetVersion.Dnd5e_2014, 6, """
			{"speciesId":"species:half-elf","backgroundId":"background:entertainer",
			 "build":{"backgroundTools":["item:Drum"],"alignment":"ChaoticGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[8,14,13,12,10,15],
			  "bonusChoices":["Dexterity","Constitution"],
			  "speciesSkills":["Persuasion","Insight"],
			  "languages":["halfling"],
			  "classes":[{"classId":"class:bard","tools":["item:Lute","item:Lyre","item:Flute"],"skills":["Deception","History","Investigation"],
			    "cantrips":["spell:vicious-mockery","spell:minor-illusion"],
			    "spells":["spell:healing-word","spell:dissonant-whispers","spell:thunderwave","spell:charm-person"]}],
			  "levels":[{"classId":"class:bard"}],
			  "classEquipment":["a","b","a",""],
			  "equipmentPicks":[{"slot":"background/0/0/0","items":["item:Flute"]}]}}
			""",
			new HeroTexts
			{
				Name = "Seraphine Lark", Concept = "Cantastorie errante: ispira gli alleati, confonde i nemici e trova sempre le parole giuste.",
				Age = "29", Height = "1,68 m", Weight = "55 kg",
				Appearance = "Capelli corvini con una ciocca tinta di blu, orecchie appena appuntite, un liuto dipinto a mano sempre a tracolla.",
				Traits = "Trasforma ogni avventura in una ballata, gonfiando un po' i fatti. Ricorda il nome di chiunque abbia incontrato.",
				Ideals = "Creatività: il mondo ha bisogno di storie nuove.",
				Bonds = "Una compagnia di teatranti itineranti che considera la sua famiglia.",
				Flaws = "Non sa resistere a un pubblico, anche quando dovrebbe stare zitta.",
				Backstory = "Né del tutto elfa né del tutto umana, ha trovato casa su un carro di teatranti. Una notte, durante uno spettacolo, una nobile le ha affidato una lettera da consegnare 'a chi sa leggere tra le righe': da allora la cerca, cantando."
			},
			new HeroTexts
			{
				Name = "Seraphine Lark", Concept = "Wandering storyteller: inspires her allies, confuses her foes and always finds the right words.",
				Age = "29", Height = "5'6\"", Weight = "120 lb",
				Appearance = "Raven hair with a strand dyed blue, slightly pointed ears, a hand-painted lute always on her shoulder.",
				Traits = "Turns every adventure into a ballad, stretching the facts a little. Remembers the name of everyone she has met.",
				Ideals = "Creativity: the world needs new stories.",
				Bonds = "A company of travelling players she considers her family.",
				Flaws = "Can't resist an audience, even when she should keep quiet.",
				Backstory = "Neither fully elf nor fully human, she found a home on a players' wagon. One night, during a show, a noblewoman gave her a letter to deliver 'to whoever can read between the lines': she has been looking for them ever since, singing."
			}),

		// ===== 2024 =====
		new("hero-2024-fighter", RulesetVersion.Dnd5e_2024, 1, """
			{"speciesId":"species:human","backgroundId":"background:soldier",
			 "build":{"backgroundTools":["item:Dice"],"alignment":"LawfulNeutral","size":"Medium","abilityMethod":"StandardArray","baseScores":[15,13,14,8,12,10],
			  "bonusMode":"TwoAndOne","bonusChoices":["Strength","Constitution"],
			  "speciesSkills":["Insight"],"speciesFeatId":"feat:tough",
			  "languages":["dwarvish","orc"],
			  "classes":[{"classId":"class:fighter","skills":["Perception","Survival"],"fightingStyleFeatId":"feat:great-weapon-fighting",
			    "weaponMasteries":["item:Greatsword","item:Flail","item:Javelin"]}],
			  "levels":[{"classId":"class:fighter"}],
			  "backgroundEquipment":"A","classEquipment":["A"]}}
			""",
			new HeroTexts
			{
				Name = "Ilsa Varrow", Concept = "Mercenaria dallo spadone a due mani: tiene la prima linea e non cade facilmente.",
				Age = "31", Height = "1,80 m", Weight = "78 kg",
				Appearance = "Capelli biondo cenere rasati ai lati, braccia piene di tatuaggi di reggimento, uno spadone più alto di molti nani.",
				Traits = "Saluta chiunque con una stretta di mano che fa male. Ride forte, soprattutto in battaglia.",
				Ideals = "Lealtà: chi combatte al mio fianco è la mia famiglia.",
				Bonds = "La sua vecchia compagnia di ventura, dispersa dopo un contratto finito nel sangue.",
				Flaws = "Risolve ogni discussione proponendo di risolverla a pugni.",
				Backstory = "Dieci campagne con la Compagnia del Corvo, finché un datore di lavoro non li ha traditi sul campo. Sopravvissuta per ostinazione, ora accetta contratti per conto suo e cerca, tra un lavoro e l'altro, i compagni dispersi."
			},
			new HeroTexts
			{
				Name = "Ilsa Varrow", Concept = "Greatsword mercenary: holds the front line and does not go down easily.",
				Age = "31", Height = "5'11\"", Weight = "170 lb",
				Appearance = "Ash-blond hair shaved at the sides, arms covered in regiment tattoos, a greatsword taller than most dwarves.",
				Traits = "Greets everyone with a handshake that hurts. Laughs loudly, especially in battle.",
				Ideals = "Loyalty: whoever fights at my side is my family.",
				Bonds = "Her old mercenary company, scattered after a contract that ended in blood.",
				Flaws = "Suggests settling every argument with fists.",
				Backstory = "Ten campaigns with the Raven Company, until an employer betrayed them on the field. Surviving out of sheer stubbornness, she now takes contracts on her own and, between jobs, looks for her scattered comrades."
			}),

		new("hero-2024-cleric", RulesetVersion.Dnd5e_2024, 2, """
			{"speciesId":"species:dwarf","backgroundId":"background:acolyte",
			 "build":{"alignment":"LawfulGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[13,8,14,12,15,10],
			  "bonusMode":"TwoAndOne","bonusChoices":["Wisdom","Charisma"],
			  "originFeat":{"spellList":"Cleric","spellcastingAbility":"Wisdom","cantrips":["spell:light","spell:spare-the-dying"],"spells":["spell:sanctuary"]},
			  "languages":["dwarvish","giant"],
			  "classes":[{"classId":"class:cleric","skills":["Medicine","Persuasion"],"order":"protector",
			    "cantrips":["spell:guidance","spell:sacred-flame","spell:thaumaturgy"],
			    "spells":["spell:bless","spell:cure-wounds","spell:healing-word","spell:shield-of-faith"]}],
			  "levels":[{"classId":"class:cleric"}],
			  "backgroundEquipment":"A","classEquipment":["A"]}}
			""",
			new HeroTexts
			{
				Name = "Borin Ashmantle", Concept = "Sacerdote corazzato della forgia: protegge gli alleati, li rimette in piedi e combatte in prima fila.",
				Age = "112", Height = "1,35 m", Weight = "80 kg",
				Appearance = "Barba nera intrecciata con anelli di ferro, occhi grigi pazienti, un martello da fabbro come simbolo sacro.",
				Traits = "Benedice ogni pasto, anche quelli rubati. Ripara le armature dei compagni senza che glielo chiedano.",
				Ideals = "Dovere: ciò che è stato forgiato con cura va difeso.",
				Bonds = "La grande forgia del suo clan, spenta da quando il fuoco sacro è stato rubato.",
				Flaws = "Testardo come la roccia: ammettere un errore gli costa più di una ferita.",
				Backstory = "Custode della forgia sacra del suo clan, era di guardia la notte in cui il fuoco eterno è stato rubato. Nessuno lo incolpa, tranne lui: è partito con l'armatura del nonno e un giuramento da mantenere."
			},
			new HeroTexts
			{
				Name = "Borin Ashmantle", Concept = "Armored priest of the forge: protects his allies, gets them back on their feet and fights in the front line.",
				Age = "112", Height = "4'5\"", Weight = "175 lb",
				Appearance = "Black beard braided with iron rings, patient grey eyes, a smith's hammer for a holy symbol.",
				Traits = "Blesses every meal, even stolen ones. Mends his companions' armor without being asked.",
				Ideals = "Duty: what was forged with care must be defended.",
				Bonds = "His clan's great forge, cold since the sacred fire was stolen.",
				Flaws = "Stubborn as rock: admitting a mistake hurts him more than a wound.",
				Backstory = "Keeper of his clan's sacred forge, he was on watch the night the eternal fire was stolen. Nobody blames him except himself: he left with his grandfather's armor and an oath to keep."
			}),

		new("hero-2024-rogue", RulesetVersion.Dnd5e_2024, 3, """
			{"speciesId":"species:halfling","backgroundId":"background:criminal",
			 "build":{"alignment":"ChaoticNeutral","size":"Small","abilityMethod":"StandardArray","baseScores":[8,15,13,12,10,14],
			  "bonusMode":"TwoAndOne","bonusChoices":["Dexterity","Constitution"],
			  "languages":["halfling","elvish"],
			  "classes":[{"classId":"class:rogue","skills":["Acrobatics","Deception","Perception","Investigation"],"expertise":["Stealth","Perception"],
			    "weaponMasteries":["item:Dagger","item:Shortbow"]}],
			  "levels":[{"classId":"class:rogue"}],
			  "backgroundEquipment":"A","classEquipment":["A"]}}
			""",
			new HeroTexts
			{
				Name = "Wren Tallowby", Concept = "Ombra dei vicoli: si muove senza rumore, scopre ogni trappola e colpisce per prima.",
				Age = "24", Height = "0,90 m", Weight = "16 kg",
				Appearance = "Capelli rossi corti, lentiggini, un cappuccio grigio e due pugnali dal manico avvolto in cuoio nero.",
				Traits = "Conta le uscite e le guardie appena entra da qualche parte. Fa battute nei momenti peggiori.",
				Ideals = "Indipendenza: nessuno mi dice cosa rubare.",
				Bonds = "Il fratello minore, rimasto in città, che mantiene con i suoi colpi.",
				Flaws = "Non riesce a dire di no a una scommessa.",
				Backstory = "Cresciuta sui tetti di una città di canali, ha fatto la vedetta per una banda di contrabbandieri finché non ha visto qualcosa che non doveva. Ora la cercano in due: la banda e chi la banda serviva."
			},
			new HeroTexts
			{
				Name = "Wren Tallowby", Concept = "Shadow of the alleys: moves without a sound, finds every trap and strikes first.",
				Age = "24", Height = "2'11\"", Weight = "35 lb",
				Appearance = "Short red hair, freckles, a grey hood and two daggers with black leather-wrapped hilts.",
				Traits = "Counts the exits and the guards as soon as she walks in somewhere. Cracks jokes at the worst moments.",
				Ideals = "Independence: nobody tells me what to steal.",
				Bonds = "Her younger brother, back in the city, whom she supports with her jobs.",
				Flaws = "Can't say no to a bet.",
				Backstory = "Raised on the rooftops of a city of canals, she kept watch for a smugglers' crew until she saw something she shouldn't have. Now two are after her: the crew and whoever the crew worked for."
			}),

		new("hero-2024-wizard", RulesetVersion.Dnd5e_2024, 4, """
			{"speciesId":"species:elf","subspeciesId":"subspecies:high-elf","backgroundId":"background:sage",
			 "build":{"alignment":"NeutralGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[8,14,13,15,12,10],
			  "bonusMode":"TwoAndOne","bonusChoices":["Intelligence","Constitution"],
			  "speciesSkills":["Perception"],"speciesSpellAbility":"Intelligence",
			  "originFeat":{"spellList":"Wizard","spellcastingAbility":"Intelligence","cantrips":["spell:ray-of-frost","spell:minor-illusion"],"spells":["spell:find-familiar"]},
			  "languages":["elvish","draconic"],
			  "classes":[{"classId":"class:wizard","skills":["Investigation","Insight"],
			    "cantrips":["spell:fire-bolt","spell:mage-hand","spell:light"],
			    "spellbook":["spell:magic-missile","spell:shield","spell:mage-armor","spell:sleep","spell:detect-magic","spell:burning-hands"],
			    "spells":["spell:magic-missile","spell:shield","spell:mage-armor","spell:sleep"]}],
			  "levels":[{"classId":"class:wizard"}],
			  "backgroundEquipment":"A","classEquipment":["A"]}}
			""",
			new HeroTexts
			{
				Name = "Caelith Orrin", Concept = "Giovane arcanista con un famiglio curioso: dardi incantati, scudi improvvisi e risposte per tutto.",
				Age = "118", Height = "1,72 m", Weight = "57 kg",
				Appearance = "Capelli bianchi tagliati corti, occhi viola, una veste blu piena di bruciature e un gufo che non le scende mai dalla spalla.",
				Traits = "Fa domande a raffica, anche ai nemici. Tiene un diario di ogni incantesimo lanciato, con i risultati.",
				Ideals = "Curiosità: un esperimento fallito insegna più di uno riuscito.",
				Bonds = "L'accademia che l'ha espulsa per un incidente che giura di non aver causato.",
				Flaws = "Tocca tutto ciò che sembra magico, prima di chiedersi se è prudente.",
				Backstory = "Promessa dell'accademia arcana, ne è stata cacciata dopo che un esperimento ha aperto un varco nella torre est. Lei sa che qualcuno ha manomesso il suo cerchio: per dimostrarlo deve trovare il colpevole, ovunque si nasconda."
			},
			new HeroTexts
			{
				Name = "Caelith Orrin", Concept = "Young arcanist with a curious familiar: magic darts, sudden shields and an answer for everything.",
				Age = "118", Height = "5'8\"", Weight = "125 lb",
				Appearance = "Short-cropped white hair, violet eyes, a blue robe covered in scorch marks and an owl that never leaves her shoulder.",
				Traits = "Asks questions non-stop, even of enemies. Keeps a journal of every spell she casts, with the results.",
				Ideals = "Curiosity: a failed experiment teaches more than a successful one.",
				Bonds = "The academy that expelled her over an accident she swears she didn't cause.",
				Flaws = "Touches everything that looks magical before wondering whether it's wise.",
				Backstory = "The rising star of the arcane academy, she was thrown out after an experiment tore a rift in the east tower. She knows someone tampered with her circle: to prove it she has to find the culprit, wherever they hide."
			}),

		new("hero-2024-ranger", RulesetVersion.Dnd5e_2024, 5, """
			{"speciesId":"species:elf","subspeciesId":"subspecies:wood-elf","backgroundId":"background:guide",
			 "build":{"alignment":"NeutralGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[12,15,13,8,14,10],
			  "bonusMode":"TwoAndOne","bonusChoices":["Dexterity","Wisdom"],
			  "speciesSkills":["Perception"],"speciesSpellAbility":"Wisdom",
			  "originFeat":{"spellList":"Druid","spellcastingAbility":"Wisdom","cantrips":["spell:guidance","spell:thorn-whip"],"spells":["spell:speak-with-animals"]},
			  "languages":["elvish","sylvan"],
			  "classes":[{"classId":"class:ranger","skills":["AnimalHandling","Athletics","Nature"],
			    "spells":["spell:cure-wounds","spell:goodberry"],
			    "weaponMasteries":["item:Longbow","item:Scimitar"]}],
			  "levels":[{"classId":"class:ranger"}],
			  "backgroundEquipment":"A","classEquipment":["A"]}}
			""",
			new HeroTexts
			{
				Name = "Nyra Thornwalk", Concept = "Guida delle terre selvagge: arco lungo, frecce precise e la natura dalla sua parte.",
				Age = "104", Height = "1,70 m", Weight = "58 kg",
				Appearance = "Pelle olivastra, capelli castani pieni di rametti, un mantello che cambia colore con le stagioni.",
				Traits = "Si muove scalza quando può. Lascia un'offerta di bacche a ogni albero che la ripara dalla pioggia.",
				Ideals = "Protezione: chi non può difendersi merita qualcuno che lo faccia.",
				Bonds = "Un lupo grigio che la segue da lontano e che chiama 'fratello'.",
				Flaws = "Parte da sola per seguire una traccia senza avvisare nessuno.",
				Backstory = "Per anni ha guidato le carovane attraverso la Foresta Grigia senza perdere un solo viaggiatore. Poi le carovane hanno iniziato a sparire lungo una strada che conosce come le sue tasche: qualcosa di nuovo caccia nel bosco, e lei vuole sapere cosa."
			},
			new HeroTexts
			{
				Name = "Nyra Thornwalk", Concept = "Guide of the wilds: longbow, precise arrows and nature on her side.",
				Age = "104", Height = "5'7\"", Weight = "128 lb",
				Appearance = "Olive skin, brown hair full of twigs, a cloak that changes colour with the seasons.",
				Traits = "Goes barefoot whenever she can. Leaves an offering of berries to every tree that shelters her from the rain.",
				Ideals = "Protection: those who can't defend themselves deserve someone who will.",
				Bonds = "A grey wolf that follows her from afar and that she calls 'brother'.",
				Flaws = "Goes off alone after a trail without telling anyone.",
				Backstory = "For years she led caravans through the Grey Forest without losing a single traveller. Then the caravans began to vanish on a road she knows like her own pockets: something new hunts in the woods, and she wants to know what."
			}),

		new("hero-2024-bard", RulesetVersion.Dnd5e_2024, 6, """
			{"speciesId":"species:tiefling","subspeciesId":"subspecies:infernal","backgroundId":"background:entertainer",
			 "build":{"backgroundTools":["item:Lute"],"alignment":"ChaoticGood","size":"Medium","abilityMethod":"StandardArray","baseScores":[8,14,13,12,10,15],
			  "bonusMode":"TwoAndOne","bonusChoices":["Charisma","Dexterity"],
			  "speciesSpellAbility":"Charisma",
			  "languages":["elvish","halfling"],
			  "classes":[{"classId":"class:bard","tools":["item:Flute","item:Lyre","item:Drum"],"skills":["Persuasion","Deception","Insight"],
			    "cantrips":["spell:vicious-mockery","spell:minor-illusion"],
			    "spells":["spell:healing-word","spell:dissonant-whispers","spell:faerie-fire","spell:charm-person"]}],
			  "levels":[{"classId":"class:bard"}],
			  "backgroundEquipment":"A","classEquipment":["A"],
			  "equipmentPicks":[{"slot":"background/0/0/0","items":["item:Flute"]},{"slot":"class/0/0/2","items":["item:Lute"]}]}}
			""",
			new HeroTexts
			{
				Name = "Vex Calloway", Concept = "Musicista dalle parole taglienti: incanta, cura e mette in ridicolo i nemici a suon di versi.",
				Age = "26", Height = "1,77 m", Weight = "66 kg",
				Appearance = "Pelle color vino, corna arcuate decorate con anelli d'oro, una coda che tiene il tempo mentre suona il liuto.",
				Traits = "Risponde alle minacce con una rima. Non dimentica mai un torto, ma lo trasforma in una canzone.",
				Ideals = "Bellezza: anche nei posti più bui c'è spazio per una melodia.",
				Bonds = "Il teatro abbandonato dove ha cantato la prima volta, che sogna di riaprire.",
				Flaws = "Cerca l'approvazione di tutti, anche di chi non la merita.",
				Backstory = "Guardato con sospetto per le sue corna, ha imparato presto che una buona canzone apre più porte di una spada. Ha cantato in ogni taverna della costa finché un nobile non gli ha chiesto un'esibizione privata... e non è mai tornato a pagarlo."
			},
			new HeroTexts
			{
				Name = "Vex Calloway", Concept = "Sharp-tongued musician: charms, heals and mocks his enemies to pieces in verse.",
				Age = "26", Height = "5'10\"", Weight = "145 lb",
				Appearance = "Wine-coloured skin, curved horns decorated with gold rings, a tail that keeps time while he plays the lute.",
				Traits = "Answers threats with a rhyme. Never forgets a slight, but turns it into a song.",
				Ideals = "Beauty: even in the darkest places there is room for a melody.",
				Bonds = "The abandoned theatre where he first sang, which he dreams of reopening.",
				Flaws = "Seeks everyone's approval, even from those who don't deserve it.",
				Backstory = "Eyed with suspicion for his horns, he learned early that a good song opens more doors than a sword. He sang in every tavern on the coast until a noble asked him for a private performance... and never came back to pay."
			})
	];
}
