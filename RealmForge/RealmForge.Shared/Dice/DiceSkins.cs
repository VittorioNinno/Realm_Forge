namespace RealmForge.Shared.Dice;

///	<summary>
///	The looks of the 3D dice. Resin (in any colour) is everyone's; every other die is unlocked by an achievement
///	(<see cref="Achievements"/>), or given by an administrator.
///	</summary>
public static class DiceSkins
{
	//	The resin die, everyone's, in any colour
	public const string Resin = "resin";

	//	The ember die, a special die
	public const string Ember = "ember";

	//	The stardust die, a special die
	public const string Stardust = "stardust";

	//	The frost die, a secret die
	public const string Frost = "frost";

	//	The storm die, a secret die
	public const string Storm = "storm";

	//	The bone die, a secret die
	public const string Bone = "bone";

	//	The hoard die, a secret die
	public const string Hoard = "hoard";

	//	The abyss die, a secret die
	public const string Abyss = "abyss";

	//	The fey die, a secret die
	public const string Fey = "fey";

	//	The acid die, a secret die
	public const string Acid = "acid";

	//	The arcane die, a secret die
	public const string Arcane = "arcane";

	//	The dawn die, a special die
	public const string Dawn = "dawn";

	//	The tide die, a secret die
	public const string Tide = "tide";

	//	The blood die, a secret die
	public const string Blood = "blood";

	//	The gear die, a secret die
	public const string Gear = "gear";

	//	The sands die, a secret die
	public const string Sands = "sands";

	///	<summary>The special dice: shown locked until their (visible) mission is completed, in the order they are shown.</summary>
	public static readonly IReadOnlyList<string> Special = [Ember, Stardust, Dawn];

	///	<summary>The secret dice: shown nowhere until their hidden mission unlocks them (whoever finds one finds a new die).</summary>
	public static readonly IReadOnlyList<string> Secret = [Frost, Storm, Bone, Hoard, Abyss, Fey, Acid, Arcane, Tide, Blood, Gear, Sands];

	///	<summary>Every die an achievement unlocks.</summary>
	public static readonly IReadOnlyList<string> Unlockable = [.. Special, .. Secret];

	///	<summary>Whether a look is one of the dice above.</summary>
	public static bool IsKnown(string? skin) => skin == Resin || Unlockable.Contains(skin);

	///	<summary>Whether a look is a secret die.</summary>
	public static bool IsSecret(string? skin) => Secret.Contains(skin);
}
