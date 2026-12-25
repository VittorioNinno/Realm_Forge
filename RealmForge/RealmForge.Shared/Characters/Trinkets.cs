using RealmForge.Shared.Enums;
using RealmForge.Shared.Rules;

namespace RealmForge.Shared.Characters;

///	<summary>
///	The trinket a new character carries (2024 creation): a small curious object, written freely or rolled on this table
///	of RealmForge's own (1d20). On creation it joins the inventory as a free entry.
///	</summary>
public static class Trinkets
{
	private static readonly (string It, string En)[] Table =
	{
		("Una chiave d'ottone che non apre nessuna serratura conosciuta", "A brass key that fits no lock you have ever found"),
		("Un fiore blu pressato tra due vetrini", "A pressed blue flower between two slips of glass"),
		("Un dado di legno con una runa diversa su ogni faccia", "A wooden die with a different rune on each face"),
		("Un nastro che profuma appena di pioggia", "A ribbon that smells faintly of rain"),
		("Una barchetta di peltro con l'albero spezzato", "A tiny pewter boat with a broken mast"),
		("Una moneta coniata con un volto che nessuno riconosce", "A coin stamped with a face no one recognizes"),
		("Una biglia di vetro con una spirale che sembra muoversi", "A glass marble whose swirl seems to move"),
		("Metà di una mappa strappata con un tratto di costa", "Half of a torn map showing a stretch of coastline"),
		("Un ditale intagliato nell'osso", "A thimble carved from bone"),
		("Una lettera sigillata con ceralacca nera, mai aperta", "A letter sealed with black wax, never opened"),
		("Un campanellino che suona solo quando nessuno lo tocca", "A small bell that rings only when no one touches it"),
		("Una penna d'oca sempre leggermente tiepida", "A quill that is always slightly warm"),
		("Un anello di ferro troppo grande per qualsiasi dito", "An iron ring too large for any finger"),
		("Un soldatino di latta dipinto senza il braccio sinistro", "A painted tin soldier missing its left arm"),
		("Una fiala di sabbia di una spiaggia che non hai mai visto", "A vial of sand from a beach you have never seen"),
		("Un sasso liscio con un foro consumato al centro", "A smooth stone with a hole worn through its middle"),
		("Il disegno di un drago fatto da un bambino, piegato molte volte", "A child's drawing of a dragon, folded many times"),
		("Un ago di bussola che, giuri, punta sempre verso il forno più vicino", "A compass needle that, you swear, always points to the nearest bakery"),
		("Un bottone d'argento dell'uniforme di un esercito dimenticato", "A silver button from the uniform of a forgotten army"),
		("Un mozzicone di candela che una volta l'anno si riaccende da solo", "A candle stub that relights itself once a year")
	};

	//	How many trinkets the table has
	public static int Count => Table.Length;

	///	<summary>The trinket of a roll (1 to Count), in a language.</summary>
	public static string Entry(int roll, LanguageCode lang)
	{
		var (it, en) = Table[Math.Clamp(roll, 1, Table.Length) - 1];
		return lang == LanguageCode.It ? it : en;
	}

	///	<summary>A random trinket, in a language.</summary>
	public static string Roll(LanguageCode lang) => Entry(DiceRandom.Roll(Table.Length), lang);

	///	<summary>
	///	Adds the trinket to a new character's inventory (a free entry marked as the trinket), unless it is already there.
	///	</summary>
	public static void AddTo(List<InventoryItem> inventory, string? trinket, LanguageCode lang)
	{
		var name = trinket?.Trim();
		if (string.IsNullOrEmpty(name) || inventory.Any(i => i.EquipmentId is null && string.Equals(i.Name, name, StringComparison.OrdinalIgnoreCase)))
		{
			return;
		}

		inventory.Add(new InventoryItem { Name = name, Quantity = 1, Notes = lang == LanguageCode.It ? "Monile" : "Trinket" });
	}
}
