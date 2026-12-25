using Microsoft.EntityFrameworkCore;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Enums;
using RealmForge.Shared.Tables;

namespace RealmForge.Infrastructure.Persistence.Seeding;

///	<summary>
///	The Base random tables, written for RealmForge in Italian and English: missing ones are inserted, existing Base ones
///	are brought back to their definition, Homebrew is never touched. Ids from DeterministicGuid ("table" kind).
///	</summary>
public static class RandomTableSeeder
{
	///	<summary>
	///	The definition of a Base random table: key, category, die expression, Italian and English texts and its results in both languages.
	///	</summary>
	private sealed record Def(string Key, RandomTableCategory Category, string Dice, (string Name, string Description) It, (string Name, string Description) En,
		(string It, string En)[] Results);

	private static readonly Def[] Tables =
	[
		new("tavern-rumors", RandomTableCategory.Rumors, "1d10",
			("Dicerie della taverna", "Quello che si sente dire davanti a un boccale: alcune voci sono vere, altre a metà, altre inventate di sana pianta. Sta al master decidere quali."),
			("Tavern rumors", "What people say over a tankard: some rumors are true, some half true, some made up from nothing. The master decides which."),
			[
				("Il mugnaio giura di aver visto luci azzurre muoversi nel vecchio cimitero, sempre a mezzanotte.", "The miller swears he saw blue lights moving in the old graveyard, always at midnight."),
				("Una carovana di spezie non è mai arrivata in città: i mercanti offrono una ricompensa a chi la ritrova.", "A spice caravan never reached town: the merchants offer a reward to whoever finds it."),
				("Il capitano della guardia gioca a dadi ogni notte e perde sempre; qualcuno gli sta pagando i debiti.", "The captain of the guard plays dice every night and always loses; someone is paying his debts."),
				("Nel pozzo della piazza si sente cantare quando piove. I bambini non ci si avvicinano più.", "When it rains, singing rises from the well in the square. The children no longer go near it."),
				("Una nobile cerca guardie del corpo per un viaggio di cui non vuole dire la meta.", "A noblewoman is hiring bodyguards for a journey whose destination she will not name."),
				("Il fabbro ha forgiato una lama per uno straniero incappucciato che l'ha pagata con monete antichissime.", "The smith forged a blade for a hooded stranger who paid with very old coins."),
				("Sulle colline a nord è comparsa una torre in una sola notte.", "A tower appeared overnight on the hills to the north."),
				("Il locandiere annacqua la birra, ma solo per chi porta il mantello verde.", "The innkeeper waters down the ale, but only for those wearing a green cloak."),
				("Un cacciatore è tornato dal bosco senza ombra, e nessuno sa spiegare perché.", "A hunter came back from the woods without a shadow, and no one can say why."),
				("Il tempio sta svuotando i sotterranei di notte: carri coperti partono prima dell'alba.", "The temple is emptying its cellars at night: covered carts leave before dawn.")
			]),
		new("pockets-and-purses", RandomTableCategory.Loot, "1d12",
			("Tasche e borse", "Cosa si trova frugando un viandante, una guardia o un bandito qualunque. I numeri tra doppie parentesi quadre vengono tirati quando esce il risultato."),
			("Pockets and purses", "What turns up when searching a traveller, a guard or a common bandit. Numbers in double square brackets are rolled when the result comes up."),
			[
				("[[2d6]] monete di rame e un bottone d'osso.", "[[2d6]] copper pieces and a bone button."),
				("[[1d6]] monete d'argento avvolte in un fazzoletto ricamato con un'iniziale.", "[[1d6]] silver pieces wrapped in a handkerchief embroidered with an initial."),
				("Un dado truccato che cade quasi sempre sul 6.", "A loaded die that almost always lands on 6."),
				("Una lettera d'amore mai consegnata, con un indirizzo in città.", "A love letter never delivered, with an address in town."),
				("[[1d4]] monete d'oro cucite nell'orlo del mantello.", "[[1d4]] gold pieces sewn into the hem of the cloak."),
				("Una chiave di ferro con un'etichetta: «cantina, terzo barile».", "An iron key with a tag: \"cellar, third barrel\"."),
				("Un pezzo di pane secco e un coltello ben affilato.", "A piece of stale bread and a well-honed knife."),
				("Una mappa disegnata a carboncino, con una croce vicino a un mulino.", "A charcoal map with a cross near a mill."),
				("Un pendente d'argento a forma di luna, del valore di [[2d10]] mo.", "A silver moon-shaped pendant worth [[2d10]] gp."),
				("Una boccetta di liquido verde senza etichetta.", "An unlabelled vial of green liquid."),
				("Una ricevuta di pegno per un anello di famiglia.", "A pawn ticket for a family ring."),
				("[[3d6]] monete d'argento e un biglietto: «la prossima volta, il doppio».", "[[3d6]] silver pieces and a note: \"next time, double\".")
			]),
		new("road-events", RandomTableCategory.Travel, "1d12",
			("Eventi lungo la strada", "Un incontro o un imprevisto per ogni giornata di viaggio, quando il master vuole movimentare il cammino."),
			("Road events", "An encounter or a mishap for each day of travel, when the master wants to liven up the journey."),
			[
				("Un ponte di legno è crollato: bisogna guadare il fiume o allungare di mezza giornata.", "A wooden bridge has collapsed: ford the river or add half a day to the trip."),
				("Un venditore ambulante offre merci a metà prezzo, ma vuole essere scortato fino al villaggio.", "A pedlar offers goods at half price, if escorted to the next village."),
				("Tracce fresche di un grosso animale tagliano la strada e spariscono nel bosco.", "Fresh tracks of a large beast cross the road and vanish into the woods."),
				("Un pellegrino ferito chiede aiuto: dice di essere stato derubato da gente con una benda rossa al braccio.", "A wounded pilgrim asks for help: robbed, he says, by people with a red band on their arm."),
				("Una pioggia improvvisa rende il sentiero fangoso: il viaggio rallenta.", "A sudden downpour turns the trail to mud: travel slows down."),
				("Un posto di blocco di soldati chiede un pedaggio che nessuno ha mai sentito nominare.", "A soldiers' checkpoint demands a toll no one has ever heard of."),
				("Un carro abbandonato con le ruote spezzate: il carico è ancora a bordo.", "An abandoned cart with broken wheels: the cargo is still aboard."),
				("Un gruppo di bambini segue i viaggiatori per un'ora, poi scompare tra i campi.", "A group of children follows the travellers for an hour, then disappears into the fields."),
				("Una vecchia locanda appare dove la mappa non segna nulla.", "An old inn stands where the map shows nothing."),
				("Corvi silenziosi si posano sui rami lungo tutta la strada e osservano.", "Silent ravens perch on the branches all along the road, watching."),
				("Un menestrello canta una canzone che parla, inspiegabilmente, di uno dei viaggiatori.", "A minstrel sings a song that is, inexplicably, about one of the travellers."),
				("Il sentiero si biforca davanti a un cippo con due iscrizioni contraddittorie.", "The trail forks at a waystone bearing two contradictory inscriptions.")
			]),
		new("weather", RandomTableCategory.Weather, "1d8",
			("Tempo atmosferico", "Il tempo della giornata in un clima temperato. Tira di nuovo a metà giornata se vuoi un cambiamento."),
			("Weather", "The day's weather in a temperate climate. Roll again at midday for a change."),
			[
				("Sereno e limpido: si vede lontano.", "Clear and bright: you can see far."),
				("Nuvoloso, aria ferma e afosa.", "Overcast, still and muggy air."),
				("Vento forte che porta polvere e foglie.", "Strong wind carrying dust and leaves."),
				("Pioggerella fine per tutto il giorno.", "Fine drizzle all day long."),
				("Temporale nel pomeriggio, con tuoni e lampi.", "Afternoon thunderstorm, with thunder and lightning."),
				("Nebbia fitta al mattino che si dirada a mezzogiorno.", "Thick morning fog that lifts at noon."),
				("Freddo pungente e cielo grigio.", "Biting cold and a grey sky."),
				("Caldo intenso: le ombre sono preziose.", "Intense heat: shade is precious.")
			]),
		new("npc-quirks", RandomTableCategory.Npcs, "1d12",
			("Particolarità dei PNG", "Un tratto da dare al volo a un personaggio non giocante, per renderlo memorabile."),
			("NPC quirks", "A trait to give an NPC on the spot, to make them memorable."),
			[
				("Parla di sé in terza persona.", "Speaks of themselves in the third person."),
				("Tiene sempre in mano una mela e non la mangia mai.", "Always holds an apple and never eats it."),
				("Fischietta quando mente.", "Whistles when lying."),
				("Colleziona chiavi di porte che non ha mai visto.", "Collects keys to doors they have never seen."),
				("Ride a sproposito e poi si scusa.", "Laughs at the wrong moment, then apologises."),
				("Conta tutto ad alta voce: gradini, monete, parole.", "Counts everything aloud: steps, coins, words."),
				("Ha un animale da compagnia insolito sempre con sé.", "Always has an unusual pet along."),
				("Cita proverbi che nessuno ha mai sentito.", "Quotes proverbs no one has ever heard."),
				("Diffida di chiunque porti un cappello.", "Distrusts anyone wearing a hat."),
				("Si ricorda il nome di tutti, ma sbaglia sempre il proprio.", "Remembers everyone's name but always gets their own wrong."),
				("Offre da bere a chi gli racconta una storia vera.", "Buys a drink for whoever tells a true story."),
				("Ha paura del buio e lo nasconde male.", "Is afraid of the dark and hides it badly.")
			])
	];

	///	<summary>Every Base entry of the data classes, built.</summary>
	public static IReadOnlyList<RandomTable> GetDefinitions() => Tables.Select(Build).ToList();

	private static RandomTable Build(Def d)
	{
		var ruleset = RulesetVersion.Dnd5e_2024;
		var (_, ranges) = RandomTableRules.Spread(d.Results.Length);
		return new RandomTable
		{
			Id = DeterministicGuid.ForSrd(ruleset, "table", d.Key),
			Ruleset = ruleset,
			IsOfficialSRD = true,
			AuthorId = null,
			Visibility = ContentVisibility.Public,
			Category = d.Category,
			Dice = d.Dice,
			Rows = RandomTableRules.Write(d.Results.Select((r, i) => new RandomTableRow
			{
				Min = ranges[i].Min,
				Max = ranges[i].Max,
				Text = new() { [LanguageCode.It] = r.It, [LanguageCode.En] = r.En }
			})),
			Translations = new List<RandomTableTranslation>
			{
				new() { Id = DeterministicGuid.ForSrd(ruleset, "table", d.Key, "it"), Language = LanguageCode.It, Name = d.It.Name, Description = d.It.Description },
				new() { Id = DeterministicGuid.ForSrd(ruleset, "table", d.Key, "en"), Language = LanguageCode.En, Name = d.En.Name, Description = d.En.Description }
			}
		};
	}

	///	<summary>
	///	Inserts the missing Base random tables and updates the existing ones to match their definition; Homebrew is
	///	never touched.
	///	</summary>
	public static async Task SeedAsync(RealmForgeDbContext context, CancellationToken cancellationToken = default)
	{
		var definitions = GetDefinitions();
		var ids = definitions.Select(d => d.Id).ToList();
		var existing = await context.RandomTables.Include(t => t.Translations).Where(t => ids.Contains(t.Id)).ToDictionaryAsync(t => t.Id, cancellationToken);
		foreach (var definition in definitions)
		{
			if (!existing.TryGetValue(definition.Id, out var table))
			{
				context.RandomTables.Add(definition);
				continue;
			}
			//	Never overwrite user content, even in the unlikely case of an id clash
			if (!table.IsOfficialSRD)
			{
				continue;
			}
			table.Category = definition.Category;
			table.Dice = definition.Dice;
			table.Rows = definition.Rows;
			foreach (var source in definition.Translations)
			{
				if (table.Translations.FirstOrDefault(t => t.Language == source.Language) is { } target)
				{
					target.Name = source.Name;
					target.Description = source.Description;
				}
				else
				{
					context.RandomTableTranslations.Add(new RandomTableTranslation
					{
						Id = source.Id, RandomTableId = table.Id, Language = source.Language, Name = source.Name, Description = source.Description
					});
				}
			}
		}
		await context.SaveChangesAsync(cancellationToken);
	}
}
