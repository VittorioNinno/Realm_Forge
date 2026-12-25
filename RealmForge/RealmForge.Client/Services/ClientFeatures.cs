namespace RealmForge.Client.Services
{
	///	<summary>
	///	Features built but not shown yet. A hidden one has no link anywhere; its page opens only with ?preview=true (the
	///	UI smoke test, a review), and the server keeps doing its work (the Wrapped's numbers go on being counted).
	///	</summary>
	public static class ClientFeatures
	{
		//	The year's Wrapped: hidden until its design is settled (a property, not a constant: no unreachable code warnings)
		public static bool Wrapped { get; } = false;
	}
}
