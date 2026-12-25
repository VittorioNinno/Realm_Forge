using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the 3D dice.</summary>
	public static partial class UiText
	{
		///	<summary>The title "3D dice", in the reader's language.</summary>
		public static string Dice3dTitle(LanguageCode lang) => T(lang, "Dadi 3D", "3D dice");

		///	<summary>
		///	The hint "Real dice tumbling across the screen and landing on the result of the roll.…", in the reader's
		///	language.
		///	</summary>
		public static string Dice3dHint(LanguageCode lang) => T(lang,
			"Dadi veri che rotolano sullo schermo e si fermano sul risultato del tiro. Le impostazioni valgono per questo dispositivo.",
			"Real dice tumbling across the screen and landing on the result of the roll. The settings apply to this device.");

		///	<summary>
		///	The text "This browser cannot show them (no WebGL, or reduced motion is on): the…", in the reader's
		///	language.
		///	</summary>
		public static string Dice3dUnavailable(LanguageCode lang) => T(lang,
			"Questo browser non può mostrarli (WebGL assente o movimento ridotto attivo): restano i dadi animati del vassoio.",
			"This browser cannot show them (no WebGL, or reduced motion is on): the animated dice of the tray stay.");

		///	<summary>The text "Throw the dice in 3D", in the reader's language.</summary>
		public static string Dice3dEnabled(LanguageCode lang) => T(lang, "Lancia i dadi in 3D", "Throw the dice in 3D");

		///	<summary>The text "Colour", in the reader's language.</summary>
		public static string Dice3dColor(LanguageCode lang) => T(lang, "Colore", "Colour");

		///	<summary>The text "Dice sound", in the reader's language.</summary>
		public static string Dice3dSound(LanguageCode lang) => T(lang, "Suono dei dadi", "Dice sound");

		///	<summary>
		///	The text "The dice of the other players at the table, in their colour", in the reader's language.
		///	</summary>
		public static string Dice3dOthers(LanguageCode lang) => T(lang, "I dadi degli altri giocatori al tavolo, nel loro colore", "The dice of the other players at the table, in their colour");

		///	<summary>The text "Try a throw", in the reader's language.</summary>
		public static string Dice3dTest(LanguageCode lang) => T(lang, "Prova un lancio", "Try a throw");

		///	<summary>The name of each value of color, in the reader's language.</summary>
		public static string Dice3dColorName(string color, LanguageCode lang) => color switch
		{
			"ivory" => T(lang, "Avorio", "Ivory"),
			"graphite" => T(lang, "Grafite", "Graphite"),
			"teal" => T(lang, "Ottanio", "Teal"),
			"ruby" => T(lang, "Rubino", "Ruby"),
			"emerald" => T(lang, "Smeraldo", "Emerald"),
			"sapphire" => T(lang, "Zaffiro", "Sapphire"),
			"amethyst" => T(lang, "Ametista", "Amethyst"),
			_ => T(lang, "Forgia (arancio)", "Forge (orange)")
		};

		///	<summary>The text "Dice", in the reader's language.</summary>
		public static string Dice3dSkin(LanguageCode lang) => T(lang, "Dadi", "Dice");

		///	<summary>The name of each value of skin, in the reader's language.</summary>
		public static string Dice3dSkinName(string skin, LanguageCode lang) => skin switch
		{
			"ember" => T(lang, "Brace del drago", "Dragon ember"),
			"stardust" => T(lang, "Polvere di stelle", "Stardust"),
			"frost" => T(lang, "Brina eterna", "Everfrost"),
			"storm" => T(lang, "Cuore di tempesta", "Stormheart"),
			"bone" => T(lang, "Anime erranti", "Wandering souls"),
			"hoard" => T(lang, "Tesoro del drago", "Dragon's hoard"),
			"abyss" => T(lang, "Occhio dell'abisso", "Eye of the abyss"),
			"fey" => T(lang, "Bosco fatato", "Feywood"),
			"acid" => T(lang, "Ampolla d'acido", "Acid flask"),
			"arcane" => T(lang, "Runa arcana", "Arcane rune"),
			"dawn" => T(lang, "Raggio d'alba", "Dawnbeam"),
			"tide" => T(lang, "Marea profonda", "Deep tide"),
			"blood" => T(lang, "Sangue del vampiro", "Vampire's blood"),
			"gear" => T(lang, "Ingranaggio gnomico", "Gnomish gear"),
			"sands" => T(lang, "Sabbie del tempo", "Sands of time"),
			_ => T(lang, "Resina", "Resin")
		};

		///	<summary>The hint of each value of skin, in the reader's language.</summary>
		public static string Dice3dSkinHint(string skin, LanguageCode lang) => skin switch
		{
			"ember" => T(lang, "Pietra lavica che pulsa: con un 20 naturale un'esplosione di fuoco e un bordo incandescente che brucia il tavolo come carta", "Pulsing lava stone: on a natural 20 an explosion of fire and a glowing edge that burns across the table like paper"),
			"stardust" => T(lang, "Vetro notturno che scintilla: con un 20 naturale si accende il Grande Carro tra luci che scoppiettano e una stella cadente colpisce il dado", "Twinkling night glass: on a natural 20 the Plough lights up among crackling lights and a falling star strikes the die"),
			"frost" => T(lang, "Ghiaccio con brina che luccica: con un 20 naturale un fiocco di neve si allarga sul tavolo", "Shimmering rime ice: on a natural 20 a snowflake spreads over the table"),
			"storm" => T(lang, "Ardesia percorsa da lampi: con un 20 naturale una scarica di fulmini", "Slate run through with lightning: on a natural 20, a storm of bolts"),
			"bone" => T(lang, "Avorio crepato con rune verdi che respirano: con un 20 naturale anime viola salgono dal tavolo a spirale", "Cracked ivory with breathing green runes: on a natural 20 violet souls rise from the table in a spiral"),
			"hoard" => T(lang, "Oro martellato a scaglie che brilla: con un 20 naturale una pioggia di monete", "Scaled hammered gold that glints: on a natural 20, a rain of coins"),
			"abyss" => T(lang, "Nero con un vortice viola: con un 20 naturale tutto viene risucchiato e scagliato via", "Black with a violet whirl: on a natural 20 everything is drawn in and hurled out"),
			"fey" => T(lang, "Legno vivo con muschio e piccole luci: con un 20 naturale rampicanti in fiore e lucciole", "Living wood with moss and tiny lights: on a natural 20, flowering vines and fireflies"),
			"acid" => T(lang, "Vetro verde pieno di bolle: con un 20 naturale una pozza d'acido con bolle che scoppiano", "Green glass full of bubbles: on a natural 20, a pool of acid with bubbles that burst"),
			"arcane" => T(lang, "Cristallo indaco con cerchi di rune d'oro: con un 20 naturale un cerchio magico", "Indigo crystal with circles of golden runes: on a natural 20, a magic circle"),
			"dawn" => T(lang, "Perla e oro con venature di luce: con un 20 naturale raggi d'alba e anelli di luce", "Pearl and gold veined with light: on a natural 20, rays of dawn and rings of light"),
			"tide" => T(lang, "Acqua profonda con riflessi di superficie: con un 20 naturale pioggia e onde sul tavolo", "Deep water with the light of the surface on it: on a natural 20, rain and waves on the table"),
			"blood" => T(lang, "Vetro cremisi che batte come un cuore: con un 20 naturale onde di sangue e gocce che salgono in cerchio", "Crimson glass that beats like a heart: on a natural 20, waves of blood and drops rising in a ring"),
			"gear" => T(lang, "Ottone lucido inciso: con un 20 naturale ingranaggi che emergono dal tavolo e girano tra vapore e scintille", "Polished engraved brass: on a natural 20, gears rising out of the table and turning among steam and sparks"),
			"sands" => T(lang, "Sabbia dorata a onde: con un 20 naturale un quadrante sul tavolo e la sabbia che sale a spirale", "Rippled golden sand: on a natural 20, a dial on the table and sand rising in a spiral"),
			_ => T(lang, "Resina classica, nel colore che preferisci", "Classic resin, in the colour you like")
		};

		///	<summary>The text "On", in the reader's language.</summary>
		public static string Dice3dOn(LanguageCode lang) => T(lang, "Attivi", "On");

		///	<summary>The text "Off", in the reader's language.</summary>
		public static string Dice3dOff(LanguageCode lang) => T(lang, "Spenti", "Off");

		///	<summary>The text "Selected set", in the reader's language.</summary>
		public static string Dice3dSelected(LanguageCode lang) => T(lang, "Set selezionato", "Selected set");

		///	<summary>The text "Try a critical", in the reader's language.</summary>
		public static string Dice3dCritTest(LanguageCode lang) => T(lang, "Prova un critico", "Try a critical");

		///	<summary>
		///	The hint "A d20 landing on 20: the die's effect on a natural 20", in the reader's language.
		///	</summary>
		public static string Dice3dCritHint(LanguageCode lang) => T(lang, "Un d20 che cade sul 20: l'effetto del dado con un 20 naturale", "A d20 landing on 20: the die's effect on a natural 20");

		///	<summary>The text "Try a fumble", in the reader's language.</summary>
		public static string Dice3dFumbleTest(LanguageCode lang) => T(lang, "Prova un fallimento", "Try a fumble");

		///	<summary>
		///	The hint "A d20 landing on 1: the die's effect on a natural 1", in the reader's language.
		///	</summary>
		public static string Dice3dFumbleHint(LanguageCode lang) => T(lang, "Un d20 che cade sull'1: l'effetto del dado con un 1 naturale", "A d20 landing on 1: the die's effect on a natural 1");

		///	<summary>The text "Preparing…", in the reader's language.</summary>
		public static string Dice3dPreparing(LanguageCode lang) => T(lang, "Preparazione…", "Preparing…");

		///	<summary>
		///	The hint "Preparing the new dice: the throws start as soon as they are ready.", in the reader's language.
		///	</summary>
		public static string Dice3dPreparingHint(LanguageCode lang) => T(lang, "Preparo i nuovi dadi: i lanci partono appena sono pronti.", "Preparing the new dice: the throws start as soon as they are ready.");

		///	<summary>The text "Search a set…", in the reader's language.</summary>
		public static string Dice3dSearch(LanguageCode lang) => T(lang, "Cerca un set…", "Search a set…");

		///	<summary>The text "Custom", in the reader's language.</summary>
		public static string Dice3dCustomShort(LanguageCode lang) => T(lang, "Personalizzato", "Custom");

		///	<summary>The text "Pick a colour", in the reader's language.</summary>
		public static string Dice3dCustomPick(LanguageCode lang) => T(lang, "Scegli un colore", "Pick a colour");

		///	<summary>The text "No set by that name.", in the reader's language.</summary>
		public static string Dice3dNone(LanguageCode lang) => T(lang, "Nessun set con questo nome.", "No set by that name.");

		///	<summary>The hint "Rolling and bouncing on the table", in the reader's language.</summary>
		public static string Dice3dSoundHint(LanguageCode lang) => T(lang, "Rotolamenti e rimbalzi sul tavolo", "Rolling and bouncing on the table");

		///	<summary>The text "The others' rolls", in the reader's language.</summary>
		public static string Dice3dOthersShort(LanguageCode lang) => T(lang, "Lanci degli altri", "The others' rolls");

		///	<summary>The text "Resin", in the reader's language.</summary>
		public static string Dice3dCategoryResin(LanguageCode lang) => T(lang, "Resina", "Resin");

		///	<summary>The text "Special", in the reader's language.</summary>
		public static string Dice3dCategorySpecial(LanguageCode lang) => T(lang, "Speciale", "Special");

		///	<summary>The text "Secret", in the reader's language.</summary>
		public static string Dice3dCategorySecret(LanguageCode lang) => T(lang, "Segreto", "Secret");

		///	<summary>The text "All", in the reader's language.</summary>
		public static string Dice3dFilterAll(LanguageCode lang) => T(lang, "Tutti", "All");

		///	<summary>The text "Resin", in the reader's language.</summary>
		public static string Dice3dFilterResin(LanguageCode lang) => T(lang, "Resina", "Resin");

		///	<summary>The text "Special", in the reader's language.</summary>
		public static string Dice3dFilterSpecial(LanguageCode lang) => T(lang, "Speciali", "Special");

		///	<summary>The text "Secret", in the reader's language.</summary>
		public static string Dice3dFilterSecret(LanguageCode lang) => T(lang, "Segreti", "Secret");

		///	<summary>The text "Custom colour", in the reader's language.</summary>
		public static string Dice3dCustom(LanguageCode lang) => T(lang, "Colore personalizzato", "Custom colour");

		///	<summary>The text "Custom colour in hex", in the reader's language.</summary>
		public static string Dice3dCustomHex(LanguageCode lang) => T(lang, "Colore personalizzato in esadecimale", "Custom colour in hex");
	}
}
