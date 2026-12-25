using Microsoft.AspNetCore.Identity;

namespace RealmForge.Api.Security
{
	///	<summary>
	///	The client origins a passkey may be created or used from: the same list as CORS (Cors:AllowedOrigins), without
	///	the trailing slash a browser never sends.
	///	</summary>
	public static class PasskeyOrigins
	{
		///	<summary>The origins passkeys are accepted from: those allowed by CORS.</summary>
		public static string[] Allowed(IConfiguration configuration) =>
			(configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>())
				.Where(o => !string.IsNullOrWhiteSpace(o))
				.Select(o => o.Trim().TrimEnd('/'))
				.ToArray();

		///	<summary>
		///	The WebAuthn options of the API. Passkeys are created and used on the client's page, so the relying party is
		///	the client's domain (not the API's): Passkeys:ServerDomain, or the host of the first allowed origin; the
		///	browser's origin must be an allowed one.
		///	</summary>
		public static void Configure(IdentityPasskeyOptions options, IConfiguration configuration)
		{
			var origins = Allowed(configuration);
			options.ServerDomain = configuration["Passkeys:ServerDomain"] is { Length: > 0 } domain
				? domain
				: origins.Select(o => Uri.TryCreate(o, UriKind.Absolute, out var uri) ? uri.Host : null).FirstOrDefault(h => h is not null);
			//	Every device and browser: a discoverable passkey (the sign-in lists the ones the device has, with no e-mail
			//	typed first), the device's lock (Face ID, Touch ID, Windows Hello, PIN) asked where the device has one
			//	instead of refusing the security keys and phones without it; no authenticator attachment, so the device's
			//	own passkeys, a phone across the room (hybrid) and security keys are all offered
			options.ResidentKeyRequirement = "required";
			options.UserVerificationRequirement = "preferred";
			options.ValidateOrigin = context => ValueTask.FromResult(!context.CrossOrigin && origins.Contains(context.Origin.TrimEnd('/'), StringComparer.OrdinalIgnoreCase));
		}
	}
}
