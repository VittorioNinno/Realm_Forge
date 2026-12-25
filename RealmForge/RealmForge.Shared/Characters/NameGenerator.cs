using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Characters;

///	<summary>Whether generated first names are feminine, masculine or either.</summary>
public enum NameGender
{
	Any = 0,
	Feminine = 1,
	Masculine = 2
}

///	<summary>
///	Names for characters and NPCs, by culture: a given name built from syllables and, for most cultures, a family name,
///	clan name or epithet. The syllables and words are written for RealmForge (no list of names from a book): every name
///	is put together at random, so the same culture gives always new ones.
///	</summary>
public static class NameGenerator
{
	//	The cultures names can be drawn from, "any" first
	public static readonly IReadOnlyList<string> Cultures =
		["any", "human", "elf", "dwarf", "halfling", "gnome", "orc", "dragonborn", "tiefling", "goliath", "aasimar"];

	///	<summary>
	///	The syllables and family names a species' names are built from, in Italian and English, and how often a family name is added.
	///	</summary>
	private sealed record Culture(string[] Starts, string[] Middles, string[] Masculine, string[] Feminine,
		string[] FamilyIt, string[] FamilyEn, string[]? SecondIt = null, string[]? SecondEn = null, int FamilyChance = 100);

	//	Family names: one word, or two joined (first + second) when the second lists are there
	private static readonly Dictionary<string, Culture> Tables = new()
	{
		["human"] = new(
			["Al", "Ber", "Cal", "Dar", "El", "Fen", "Gar", "Hal", "Is", "Jor", "Ker", "Lor", "Mar", "Nor", "Os", "Per", "Ros", "Sel", "Tor", "Val", "Wil", "Ad", "Ev", "Lu"],
			["", "", "a", "e", "i", "o", "ri", "la", "ne", "ve"],
			["ric", "ian", "old", "win", "ard", "mund", "an", "eo", "ias", "ert"],
			["a", "ina", "elle", "issa", "wen", "eth", "ora", "ia", "ana", "ys"],
			["Pietra", "Ferro", "Grigio", "Lanterna", "Vento", "Rovo", "Corvo", "Ponte", "Fiume", "Sale", "Torre", "Lupo"],
			["Stone", "Iron", "Grey", "Lantern", "Wind", "Bramble", "Raven", "Bridge", "River", "Salt", "Tower", "Wolf"],
			["forte", "chiaro", "nero", "bosco", "valle", "fonte", "guado", "rossa", "lungo"],
			["ford", "brook", "wood", "vale", "well", "hart", "mere", "ridge", "field"]),
		["elf"] = new(
			["Ae", "Ela", "Fae", "Ith", "Lae", "Mir", "Nae", "Syl", "Tha", "Va", "Ya", "Eri", "Cae", "Ilo", "Sae", "Quel"],
			["", "la", "ri", "the", "va", "li", "ne", "sa", "lo"],
			["ndel", "rion", "thir", "las", "vain", "dor", "rin", "ael", "mar"],
			["wyn", "riel", "thiel", "na", "lia", "ssa", "ra", "ene", "nae"],
			["Aelo", "Cyrre", "Fenna", "Ilwa", "Lorsi", "Myrra", "Saelo", "Thalie", "Velo", "Ysse"],
			["Aelo", "Cyrre", "Fenna", "Ilwa", "Lorsi", "Myrra", "Saelo", "Thalie", "Velo", "Ysse"],
			["dith", "marre", "sylve", "thien", "vare", "linne", "quen", "rael"],
			["dith", "marre", "sylve", "thien", "vare", "linne", "quen", "rael"]),
		["dwarf"] = new(
			["Bal", "Bor", "Dar", "Grom", "Har", "Kor", "Mor", "Rur", "Tor", "Ulf", "Brak", "Dag", "Hed", "Vond"],
			["", "", "", "a", "e", "o"],
			["in", "ak", "ur", "grim", "dek", "rik", "dun", "olf", "rum"],
			["a", "is", "hild", "ra", "dis", "wyn", "ga", "li", "run"],
			["Martello", "Incudine", "Roccia", "Barba", "Forgia", "Picco", "Brace", "Scudo"],
			["Hammer", "Anvil", "Rock", "Beard", "Forge", "Deep", "Ember", "Shield"],
			["duro", "fondo", "grigio", "ardente", "saldo", "scuro"],
			["fist", "delve", "born", "guard", "hold", "heart", "brow"]),
		["halfling"] = new(
			["Ber", "Cad", "Mil", "Per", "Ros", "Tob", "Wil", "Lin", "Fil", "Mer", "Pim", "Dun", "Hob"],
			["", "", "a", "i", "o"],
			["co", "bo", "ry", "ton", "by", "wick", "in", "do"],
			["ie", "ly", "sy", "bell", "ra", "ina", "etta", "wise"],
			["Colle", "Pane", "Mela", "Siepe", "Tasca", "Prato", "Botte", "Miele"],
			["Hill", "Bread", "Apple", "Hedge", "Pocket", "Meadow", "Barrel", "Honey"],
			["dolce", "verde", "lieto", "tondo", "felice", "caldo"],
			["foot", "bottom", "dale", "bloom", "burrow", "kettle", "brook"]),
		["gnome"] = new(
			["Bim", "Fiz", "Nim", "Orl", "Quil", "Tink", "Wob", "Zan", "Pell", "Dob", "Glim", "Sni"],
			["", "", "a", "i", "o", "le"],
			["ble", "wick", "nock", "bert", "dle", "zo", "fin"],
			["la", "pip", "sie", "nella", "ka", "bree", "tilly"],
			["Rotella", "Scintilla", "Molla", "Bullone", "Lente", "Fischietto", "Scampanello", "Bottone"],
			["Cogwhistle", "Sparkfizzle", "Springbutton", "Boltnose", "Lenstumble", "Whirligig", "Pinwheel", "Gearspin"]),
		["orc"] = new(
			["Gar", "Dren", "Kra", "Mog", "Rug", "Thok", "Ush", "Zor", "Bru", "Gro", "Vash", "Yag"],
			["", "", "a", "u", "o"],
			["ash", "dak", "gul", "mak", "nor", "tar", "ruk", "gash"],
			["a", "ka", "ra", "sha", "ga", "nah", "ruk"],
			["Zannarossa", "Spaccaossa", "Ferroamaro", "Pugnonero", "Ululante", "Cuoreduro", "Passopesante"],
			["Redtusk", "Bonesplitter", "Bitteriron", "Blackfist", "Howler", "Hardheart", "Heavystep"],
			FamilyChance: 60),
		["dragonborn"] = new(
			["Ar", "Bha", "Dra", "Ghe", "Kri", "Nal", "Rho", "Sha", "Tor", "Vey", "Zys", "Qel", "Vor"],
			["", "a", "e", "i", "ar"],
			["jax", "dar", "vash", "kesh", "rin", "zan", "thar", "gon"],
			["ra", "ira", "nadi", "sha", "ys", "ith", "vel"],
			["Cle", "Dely", "Ker", "Myas", "Nem", "Pra", "Yar", "Kim", "Vrak", "Ostr"],
			["Cle", "Dely", "Ker", "Myas", "Nem", "Pra", "Yar", "Kim", "Vrak", "Ostr"],
			["vossar", "tharyn", "kelloth", "virak", "dranth", "zuul", "maroth"],
			["vossar", "tharyn", "kelloth", "virak", "dranth", "zuul", "maroth"]),
		["tiefling"] = new(
			["Ak", "Bar", "Da", "Ek", "Ia", "Kal", "Mor", "Ny", "Ska", "Zer", "Vel", "Lev"],
			["", "a", "e", "i", "o"],
			["menos", "akas", "thos", "mon", "zar", "rith", "ael"],
			["kira", "ria", "nara", "seis", "vyre", "lith", "zza"],
			["Brace", "Vigilia", "Eco", "Soglia", "Cenere", "Promessa", "Rintocco", "Crepuscolo"],
			["Ember", "Vigil", "Echo", "Threshold", "Ash", "Promise", "Toll", "Dusk"],
			FamilyChance: 50),
		["goliath"] = new(
			["Ka", "Tho", "Gae", "Vau", "Pa", "Ili", "Ke", "Lo", "Ma", "Na", "Au", "Eg"],
			["", "la", "ka", "va", "ne"],
			["vak", "thal", "ruk", "nok", "gath", "mai", "lo"],
			["vi", "ka", "mae", "thea", "ni", "la", "ia"],
			["Lanciafulmini", "Passodimonte", "Occhiodaquila", "Spallaforte", "Cantatempesta", "Mezzanotte"],
			["Stormcaller", "Peakstrider", "Hawkeye", "Stonebrace", "Gale-singer", "Midnight"]),
		["aasimar"] = new(
			["Ar", "Cael", "Lumi", "Ser", "Ori", "Thal", "Ely", "Za", "Aure", "Sol"],
			["", "a", "e", "i"],
			["adon", "iel", "ion", "oth", "ar", "ius"],
			["ia", "iel", "ara", "ene", "ira", "elle"],
			["Pietra", "Ferro", "Grigio", "Lanterna", "Vento", "Rovo", "Corvo", "Ponte", "Fiume", "Alba", "Stella"],
			["Stone", "Iron", "Grey", "Lantern", "Wind", "Bramble", "Raven", "Bridge", "River", "Dawn", "Star"],
			["forte", "chiaro", "luce", "bosco", "valle", "fonte"],
			["ford", "brook", "light", "vale", "well", "hart"])
	};

	///	<summary>The culture of a species: from its Base key, else from its name (Homebrew), else "any".</summary>
	public static string CultureOf(string? speciesKey, string? speciesName = null)
	{
		var key = speciesKey?.ToLowerInvariant();
		switch (key)
		{
			case "half-elf":
				return Random.Shared.Next(2) == 0 ? "elf" : "human";
			case "half-orc":
				return Random.Shared.Next(2) == 0 ? "orc" : "human";
			case { } k when Tables.ContainsKey(k):
				return k;
		}
		var name = (speciesName ?? string.Empty).ToLowerInvariant();
		(string Culture, string[] Stems)[] guesses =
		[
			("elf", ["elf", "elfo", "elfi", "eladrin", "drow", "shadar"]),
			("dwarf", ["nano", "nani", "dwarf", "duergar"]),
			("halfling", ["halfling"]),
			("gnome", ["gnom"]),
			("orc", ["orc", "orch"]),
			("dragonborn", ["dragon"]),
			("tiefling", ["tiefling"]),
			("goliath", ["golia"]),
			("aasimar", ["aasimar"]),
			("human", ["uman", "human"])
		];
		foreach (var (culture, stems) in guesses)
		{
			if (stems.Any(name.Contains))
			{
				return culture;
			}
		}
		return "any";
	}

	///	<summary>One name of the culture ("any" picks one at random for each name).</summary>
	public static string One(string culture, NameGender gender, LanguageCode lang, Random? random = null)
	{
		random ??= Random.Shared;
		var table = Tables.TryGetValue(culture, out var t) ? t : Tables.Values.ElementAt(random.Next(Tables.Count));
		var feminine = gender switch
		{
			NameGender.Feminine => true,
			NameGender.Masculine => false,
			_ => random.Next(2) == 0
		};
		var given = Pick(table.Starts, random) + Pick(table.Middles, random) + Pick(feminine ? table.Feminine : table.Masculine, random);
		given = Tidy(given);
		if (random.Next(100) >= table.FamilyChance)
		{
			return given;
		}
		var it = lang == LanguageCode.It;
		var family = Pick(it ? table.FamilyIt : table.FamilyEn, random);
		if ((it ? table.SecondIt : table.SecondEn) is { } second)
		{
			family += Pick(second, random);
		}
		return $"{given} {family}";
	}

	///	<summary>Several different names of the culture.</summary>
	public static List<string> Many(string culture, NameGender gender, LanguageCode lang, int count = 6, Random? random = null)
	{
		random ??= Random.Shared;
		var names = new List<string>();
		for (var tries = 0; names.Count < count && tries < count * 20; tries++)
		{
			var name = One(culture, gender, lang, random);
			if (!names.Contains(name))
			{
				names.Add(name);
			}
		}
		return names;
	}

	private static string Pick(string[] options, Random random) => options[random.Next(options.Length)];

	//	No three equal letters in a row, no doubled vowel where a start meets an ending that begins with it ("Aea" stays)
	private static string Tidy(string name)
	{
		var chars = new List<char>();
		foreach (var c in name)
		{
			if (chars.Count >= 2 && char.ToLowerInvariant(chars[^1]) == c && char.ToLowerInvariant(chars[^2]) == c)
			{
				continue;
			}
			chars.Add(c);
		}
		return new string(chars.ToArray());
	}
}
