using System.Security.Claims;
using RealmForge.Shared.Security;

namespace RealmForge.Client.Services
{
	///	<summary>Tells a guest (the tutorial campaign without an account) from an account.</summary>
	public static class Guests
	{
		///	<summary>Whether the signed-in user is a guest.</summary>
		public static bool IsGuest(this ClaimsPrincipal? user) => GuestRules.IsGuest(user?.Identity?.Name);
	}
}
