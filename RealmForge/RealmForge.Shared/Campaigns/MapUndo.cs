namespace RealmForge.Shared.Campaigns;

///	<summary>What a master's edit that can be taken back was about.</summary>
public static class MapUndoKinds
{
	//	The tokens of the map
	public const string Tokens = "tokens";

	//	The drawings of the map
	public const string Shapes = "shapes";

	//	The terrain of the map
	public const string Terrain = "terrain";

	//	The fog of war
	public const string Fog = "fog";
}
