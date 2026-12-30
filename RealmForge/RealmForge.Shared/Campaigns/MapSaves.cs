namespace RealmForge.Shared.Campaigns;

///	<summary>
///	A spell that asks for saving throws: who cast it, the save (ability and DC), the damage rolled once for every
///	target, whether a success halves it, and the targets with their outcome. Kept on the map until every target has
///	rolled (or a master dismisses it): the masters see it at once and roll for their creatures, each player for the
///	own characters.
///	</summary>
public sealed class MapSaveCall
{
	//	The id of the call
	public Guid Id { get; set; } = Guid.NewGuid();

	//	The token of the caster
	public Guid CasterTokenId { get; set; }

	//	The name of the caster, as shown to the table
	public string Caster { get; set; } = string.Empty;

	//	The name of the spell or trap
	public string Spell { get; set; } = string.Empty;

	//	The spell of the compendium, when it is one
	public Guid? SpellId { get; set; }

	//	The ability of the save (AbilityScore: 1 Strength ... 6 Charisma)
	public int Ability { get; set; }

	//	The DC of the save
	public int Dc { get; set; }

	//	The damage rolled once for every target; null for a save without damage
	public int? Damage { get; set; }

	//	The damage type
	public string? DamageType { get; set; }

	//	Whether a success halves the damage
	public bool Half { get; set; }

	//	The condition a failed save puts on the target (a trap's), if any
	public string? Condition { get; set; }

	//	Whether the caster is hidden from the players (its name is not shown)
	public bool CasterHidden { get; set; }

	//	When the call was made
	public DateTimeOffset At { get; set; } = DateTimeOffset.UtcNow;

	//	The creatures called to the save
	public List<MapSaveTarget> Targets { get; set; } = new();
}

///	<summary>
///	A creature called to a saving throw from the map: its token, its label, what changes its roll, and the result once rolled.
///	</summary>
public sealed class MapSaveTarget
{
	//	The token of the creature
	public Guid TokenId { get; set; }

	//	The name shown for it
	public string Label { get; set; } = string.Empty;

	//	Careful Spell, Sculpt Spells: it succeeds by itself (no damage where a success halves it)
	public bool Careful { get; set; }

	//	Heightened Spell: disadvantage on the save
	public bool Disadvantage { get; set; }

	//	The total of the save, with its bonus; null until rolled
	public int? Roll { get; set; }

	//	Whether it succeeded; null until rolled
	public bool? Saved { get; set; }

	//	The damage it took
	public int? Dealt { get; set; }
}

///	<summary>The rules of the saving throws called from the map: the limits of a call and the damage each target takes.</summary>
public static class MapSaveRules
{
	//	The most calls a map keeps open
	public const int MaxCalls = 12;

	//	The most targets a call holds
	public const int MaxTargets = 40;

	///	<summary>The damage a target takes: all of it on a failure, half (rounded down) or nothing on a success.</summary>
	public static int? Dealt(int? damage, bool saved, bool half, bool careful) =>
		damage is not { } d ? null : !saved ? d : half && !careful ? d / 2 : 0;

	///	<summary>
	///	The ability named by a text ("Destrezza", "Dexterity", "DES", "dex"), or 0. The first three letters of the
	///	Italian and English names are enough.
	///	</summary>
	public static int AbilityOf(string? name)
	{
		var key = (name ?? string.Empty).Trim().ToLowerInvariant();
		if (key.Length < 3)
		{
			return 0;
		}
		return key[..3] switch
		{
			"for" or "str" => 1,
			"des" or "dex" => 2,
			"cos" or "con" => 3,
			"int" => 4,
			"sag" or "wis" => 5,
			"car" or "cha" => 6,
			_ => 0
		};
	}
}
