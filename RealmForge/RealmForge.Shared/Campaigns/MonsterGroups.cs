namespace RealmForge.Shared.Campaigns;

///	<summary>The limits of the groups of monsters kept for the table and placed on a map in one go.</summary>
public static class MonsterGroups
{
	//	The most groups a campaign keeps
	public const int MaxGroups = 60;

	//	The most kinds of monster in a group
	public const int MaxEntries = 12;

	//	The most of one monster in a group
	public const int MaxCount = 20;

	//	The most creatures placed at once
	public const int MaxPlaced = 40;
}
