using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using RealmForge.Api.Controllers;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Identity;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.DTOs;

namespace RealmForge.Tests;

///	<summary>
///	Passkeys end to end through PasskeysController, ASP.NET Core Identity's WebAuthn checks and the EF store of
///	RealmForgeDbContext (SQLite in memory: its JSON columns hold the passkey data as PostgreSQL's jsonb does). A software
///	authenticator (ES256, "none" attestation) answers the options the way a browser would. Registration saves the
///	credential, the public key, the counter and the name; the list reads it back; a sign-in returns the bearer tokens and
///	stores the new counter; replays, other sites and wrong origins fail.
///	</summary>
public class PasskeyFlowTests
{
	private const string ClientOrigin = "https://localhost:7171";

	///	<summary>Checks that options leave every device free and name the client domain.</summary>
	[Fact]
	public async Task Options_leave_every_device_free_and_name_the_client_domain()
	{
		using var app = new TestApp();
		var user = await app.CreateUserAsync();

		var create = await app.CreationOptionsAsync(user);
		using var options = JsonDocument.Parse(create.Options);
		var root = options.RootElement;
		Assert.Equal("localhost", root.GetProperty("rp").GetProperty("id").GetString());
		var selection = root.GetProperty("authenticatorSelection");
		//	No attachment: platform authenticators, phones (hybrid) and security keys are all offered
		Assert.False(selection.TryGetProperty("authenticatorAttachment", out var attachment) && attachment.ValueKind == JsonValueKind.String);
		Assert.Equal("required", selection.GetProperty("residentKey").GetString());
		Assert.Equal("preferred", selection.GetProperty("userVerification").GetString());
		Assert.Contains(root.GetProperty("pubKeyCredParams").EnumerateArray(), p => p.GetProperty("alg").GetInt32() == -7);

		var request = await app.RequestOptionsAsync();
		using var requestOptions = JsonDocument.Parse(request.Options);
		Assert.Equal("localhost", requestOptions.RootElement.GetProperty("rpId").GetString());
	}

	///	<summary>Checks that registration saves the passkey and sign in updates its counter.</summary>
	[Fact]
	public async Task Registration_saves_the_passkey_and_sign_in_updates_its_counter()
	{
		using var app = new TestApp();
		var user = await app.CreateUserAsync();
		var authenticator = new SoftwareAuthenticator();

		//	Registration: options, the device's answer, the passkey saved with the name the person typed
		var create = await app.CreationOptionsAsync(user);
		var added = await app.Controller(user).AddPasskey(new PasskeyCredentialDto
		{
			Credential = authenticator.Create(create.Options, ClientOrigin),
			State = create.State,
			Name = "  Phone of the DM  "
		});
		var dto = Assert.IsType<PasskeyDto>(Assert.IsType<OkObjectResult>(added.Result).Value);
		Assert.Equal("Phone of the DM", dto.Name);
		Assert.Equal(WebEncoders.Base64UrlEncode(authenticator.CredentialId), dto.Id);

		//	Read back from a new context: what the database holds
		var stored = Assert.Single(await app.StoredPasskeysAsync(user.Id));
		Assert.Equal(authenticator.CredentialId, stored.CredentialId);
		Assert.Equal(authenticator.CoseKey, stored.PublicKey);
		Assert.Equal(0u, stored.SignCount);
		Assert.Equal("Phone of the DM", stored.Name);
		Assert.True(stored.IsUserVerified);
		var list = Assert.IsType<OkObjectResult>((await app.Controller(user).GetPasskeys()).Result).Value as List<PasskeyDto>;
		Assert.Equal(dto.Id, Assert.Single(list!).Id);

		//	Sign-in: the bearer tokens, and the counter the device sent is stored
		var request = await app.RequestOptionsAsync();
		var (result, body) = await app.SignInAsync(new PasskeyCredentialDto { Credential = authenticator.Get(request.Options, ClientOrigin, signCount: 7), State = request.State });
		Assert.IsType<EmptyResult>(result);
		using (var tokens = JsonDocument.Parse(body))
		{
			Assert.False(string.IsNullOrEmpty(tokens.RootElement.GetProperty("accessToken").GetString()));
			Assert.False(string.IsNullOrEmpty(tokens.RootElement.GetProperty("refreshToken").GetString()));
		}
		Assert.Equal(7u, Assert.Single(await app.StoredPasskeysAsync(user.Id)).SignCount);

		//	A cloned device (a counter that went back) is refused, and the stored counter stays
		request = await app.RequestOptionsAsync();
		(result, _) = await app.SignInAsync(new PasskeyCredentialDto { Credential = authenticator.Get(request.Options, ClientOrigin, signCount: 7), State = request.State });
		Assert.Equal(StatusCodes.Status401Unauthorized, Assert.IsType<ObjectResult>(result).StatusCode);
		Assert.Equal(7u, Assert.Single(await app.StoredPasskeysAsync(user.Id)).SignCount);
	}

	///	<summary>Checks that passkeys that never count keep signing in.</summary>
	[Fact]
	public async Task Passkeys_that_never_count_keep_signing_in()
	{
		//	Many platform passkeys (iCloud Keychain, Google Password Manager) always send 0
		using var app = new TestApp();
		var user = await app.CreateUserAsync();
		var authenticator = new SoftwareAuthenticator();
		await app.AddPasskeyAsync(user, authenticator);

		for (var i = 0; i < 2; i++)
		{
			var request = await app.RequestOptionsAsync();
			var (result, _) = await app.SignInAsync(new PasskeyCredentialDto { Credential = authenticator.Get(request.Options, ClientOrigin, signCount: 0), State = request.State });
			Assert.IsType<EmptyResult>(result);
		}
	}

	///	<summary>Checks that a sign in from an origin not allowed is refused.</summary>
	[Theory]
	[InlineData("https://evil.example")]
	[InlineData("https://localhost:9999")]
	public async Task A_sign_in_from_an_origin_not_allowed_is_refused(string origin)
	{
		using var app = new TestApp();
		var user = await app.CreateUserAsync();
		var authenticator = new SoftwareAuthenticator();
		await app.AddPasskeyAsync(user, authenticator);

		var request = await app.RequestOptionsAsync();
		var (result, _) = await app.SignInAsync(new PasskeyCredentialDto { Credential = authenticator.Get(request.Options, origin, signCount: 1), State = request.State });
		Assert.Equal(StatusCodes.Status401Unauthorized, Assert.IsType<ObjectResult>(result).StatusCode);
	}

	///	<summary>Checks that the state of a registration cannot be used to sign in.</summary>
	[Fact]
	public async Task The_state_of_a_registration_cannot_be_used_to_sign_in()
	{
		using var app = new TestApp();
		var user = await app.CreateUserAsync();
		var authenticator = new SoftwareAuthenticator();
		await app.AddPasskeyAsync(user, authenticator);

		var create = await app.CreationOptionsAsync(user);
		var request = await app.RequestOptionsAsync();
		var (result, _) = await app.SignInAsync(new PasskeyCredentialDto { Credential = authenticator.Get(request.Options, ClientOrigin, signCount: 1), State = create.State });
		var problem = Assert.IsType<ObjectResult>(result);
		Assert.Equal(StatusCodes.Status401Unauthorized, problem.StatusCode);
		Assert.Equal("PasskeyExpired", Assert.IsType<ProblemDetails>(problem.Value).Detail);
	}

	///	<summary>Checks that a passkey made for another site is not saved.</summary>
	[Fact]
	public async Task A_passkey_made_for_another_site_is_not_saved()
	{
		using var app = new TestApp();
		var user = await app.CreateUserAsync();
		var authenticator = new SoftwareAuthenticator { RpId = "evil.example" };

		var create = await app.CreationOptionsAsync(user);
		var added = await app.Controller(user).AddPasskey(new PasskeyCredentialDto { Credential = authenticator.Create(create.Options, ClientOrigin), State = create.State });
		Assert.Equal(StatusCodes.Status400BadRequest, Assert.IsType<ObjectResult>(added.Result).StatusCode);
		Assert.Empty(await app.StoredPasskeysAsync(user.Id));
	}

	///	<summary>Checks that the relying party follows the configuration.</summary>
	[Fact]
	public void The_relying_party_follows_the_configuration()
	{
		//	A tunnel or a custom domain: Passkeys:ServerDomain wins over the first allowed origin
		var options = new IdentityPasskeyOptions();
		PasskeyOrigins.Configure(options, new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
		{
			["Cors:AllowedOrigins:0"] = "https://app.realmforge.example/",
			["Passkeys:ServerDomain"] = "realmforge.example"
		}).Build());
		Assert.Equal("realmforge.example", options.ServerDomain);

		options = new IdentityPasskeyOptions();
		PasskeyOrigins.Configure(options, new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
		{
			["Cors:AllowedOrigins:0"] = "https://app.realmforge.example/"
		}).Build());
		Assert.Equal("app.realmforge.example", options.ServerDomain);
	}

	///	<summary>
	///	The API's services for passkeys, as Program.cs registers them, on an in-memory database
	///	</summary>
	private sealed class TestApp : IDisposable
	{
		private readonly ServiceProvider _root;
		private readonly Microsoft.Data.Sqlite.SqliteConnection _connection = new("DataSource=:memory:");

		public TestApp()
		{
			var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
			{
				["Cors:AllowedOrigins:0"] = ClientOrigin + "/",
				["Cors:AllowedOrigins:1"] = "http://localhost:5227"
			}).Build();
			var services = new ServiceCollection();
			services.AddSingleton<IConfiguration>(configuration);
			services.AddLogging();
			services.AddMvcCore();
			services.AddSingleton<IDataProtectionProvider>(new EphemeralDataProtectionProvider());
			_connection.Open();
			services.AddDbContext<RealmForgeDbContext>(options => options.UseSqlite(_connection));
			services.AddIdentityApiEndpoints<ApplicationUser>(options =>
				{
					options.User.RequireUniqueEmail = true;
					options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
				})
				.AddEntityFrameworkStores<RealmForgeDbContext>();
			services.AddOptions<IdentityPasskeyOptions>().Configure<IConfiguration>(PasskeyOrigins.Configure);
			_root = services.BuildServiceProvider();
			using var scope = _root.CreateScope();
			scope.ServiceProvider.GetRequiredService<RealmForgeDbContext>().Database.EnsureCreated();
		}

		///	<summary>Creates an account.</summary>
		public async Task<ApplicationUser> CreateUserAsync()
		{
			using var scope = _root.CreateScope();
			var user = new ApplicationUser { UserName = "dm@realmforge.example", Email = "dm@realmforge.example", EmailConfirmed = true, Nickname = "The DM" };
			Assert.True((await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().CreateAsync(user)).Succeeded);
			return user;
		}

		///	<summary>The passkeys stored for an account.</summary>
		public async Task<IList<UserPasskeyInfo>> StoredPasskeysAsync(string userId)
		{
			using var scope = _root.CreateScope();
			var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
			return await users.GetPasskeysAsync((await users.FindByIdAsync(userId))!);
		}

		//	A controller in its own request scope, signed in as the user (null: anonymous)
		public PasskeysController Controller(ApplicationUser? user, IServiceScope? scope = null)
		{
			scope ??= _root.CreateScope();
			var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
			context.Request.Scheme = "https";
			context.Request.Host = new HostString("localhost", 7086);
			context.Response.Body = new MemoryStream();
			if (user is not null)
			{
				context.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, user.Id) }, "Bearer"));
			}
			scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>().HttpContext = context;
			var sp = scope.ServiceProvider;
			return new PasskeysController(sp.GetRequiredService<UserManager<ApplicationUser>>(), sp.GetRequiredService<SignInManager<ApplicationUser>>(),
				sp.GetRequiredService<IPasskeyHandler<ApplicationUser>>(), sp.GetRequiredService<IDataProtectionProvider>(), NullLogger<PasskeysController>.Instance)
			{
				ControllerContext = new ControllerContext { HttpContext = context }
			};
		}

		///	<summary>The options to add a passkey to an account.</summary>
		public async Task<PasskeyOptionsDto> CreationOptionsAsync(ApplicationUser user) =>
			Assert.IsType<PasskeyOptionsDto>(Assert.IsType<OkObjectResult>((await Controller(user).CreationOptions()).Result).Value);

		///	<summary>The options to sign in with a passkey.</summary>
		public async Task<PasskeyOptionsDto> RequestOptionsAsync() =>
			Assert.IsType<PasskeyOptionsDto>(Assert.IsType<OkObjectResult>((await Controller(null).RequestOptions()).Result).Value);

		///	<summary>Adds a passkey made by the software authenticator to an account.</summary>
		public async Task AddPasskeyAsync(ApplicationUser user, SoftwareAuthenticator authenticator)
		{
			var create = await CreationOptionsAsync(user);
			var added = await Controller(user).AddPasskey(new PasskeyCredentialDto { Credential = authenticator.Create(create.Options, ClientOrigin), State = create.State, Name = "Laptop" });
			Assert.IsType<OkObjectResult>(added.Result);
		}

		//	The sign-in and the body the bearer handler wrote (the tokens)
		public async Task<(IActionResult Result, string Body)> SignInAsync(PasskeyCredentialDto dto)
		{
			using var scope = _root.CreateScope();
			var controller = Controller(null, scope);
			var result = await controller.SignIn(dto);
			var body = controller.HttpContext.Response.Body;
			body.Position = 0;
			return (result, await new StreamReader(body).ReadToEndAsync());
		}

		///	<summary>Disposes the services and closes the database.</summary>
		public void Dispose()
		{
			_root.Dispose();
			_connection.Dispose();
		}
	}

	///	<summary>
	///	A WebAuthn authenticator in software: an ES256 key, "none" attestation, user present and verified. It builds the
	///	same JSON a browser's PublicKeyCredential.toJSON() gives.
	///	</summary>
	private sealed class SoftwareAuthenticator
	{
		private readonly ECDsa _key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
		private byte[] _userHandle = Array.Empty<byte>();

		//	The id of the credential
		public byte[] CredentialId { get; } = RandomNumberGenerator.GetBytes(32);

		//	The relying party the credential is for; null for the one of the options
		public string? RpId { get; init; }

		//	COSE_Key: {1: 2 (EC2), 3: -7 (ES256), -1: 1 (P-256), -2: x, -3: y}
		public byte[] CoseKey
		{
			get
			{
				var p = _key.ExportParameters(false).Q;
				return Concat(new byte[] { 0xA5, 0x01, 0x02, 0x03, 0x26, 0x20, 0x01, 0x21, 0x58, 0x20 }, p.X!, new byte[] { 0x22, 0x58, 0x20 }, p.Y!);
			}
		}

		///	<summary>The answer to a creation request: a new credential with "none" attestation, as JSON.</summary>
		public string Create(string optionsJson, string origin)
		{
			using var options = JsonDocument.Parse(optionsJson);
			var root = options.RootElement;
			var rpId = RpId ?? root.GetProperty("rp").GetProperty("id").GetString()!;
			_userHandle = WebEncoders.Base64UrlDecode(root.GetProperty("user").GetProperty("id").GetString()!);
			var clientData = ClientData("webauthn.create", root.GetProperty("challenge").GetString()!, origin);
			var authData = Concat(SHA256.HashData(Encoding.UTF8.GetBytes(rpId)), new byte[] { 0x45 }, Counter(0),
				new byte[16], new[] { (byte)(CredentialId.Length >> 8), (byte)CredentialId.Length }, CredentialId, CoseKey);
			//	{"fmt": "none", "attStmt": {}, "authData": authData}
			var attestation = Concat(new byte[] { 0xA3 }, Text("fmt"), Text("none"), Text("attStmt"), new byte[] { 0xA0 }, Text("authData"), Bytes(authData));
			return JsonSerializer.Serialize(new
			{
				id = WebEncoders.Base64UrlEncode(CredentialId),
				rawId = WebEncoders.Base64UrlEncode(CredentialId),
				type = "public-key",
				authenticatorAttachment = "platform",
				clientExtensionResults = new { },
				response = new
				{
					clientDataJSON = WebEncoders.Base64UrlEncode(clientData),
					attestationObject = WebEncoders.Base64UrlEncode(attestation),
					transports = new[] { "internal", "hybrid" }
				}
			});
		}

		///	<summary>The answer to a sign-in request, signed with the key and a sign count, as JSON.</summary>
		public string Get(string optionsJson, string origin, uint signCount)
		{
			using var options = JsonDocument.Parse(optionsJson);
			var root = options.RootElement;
			var rpId = RpId ?? root.GetProperty("rpId").GetString()!;
			var clientData = ClientData("webauthn.get", root.GetProperty("challenge").GetString()!, origin);
			var authData = Concat(SHA256.HashData(Encoding.UTF8.GetBytes(rpId)), new byte[] { 0x05 }, Counter(signCount));
			var signature = _key.SignData(Concat(authData, SHA256.HashData(clientData)), HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence);
			return JsonSerializer.Serialize(new
			{
				id = WebEncoders.Base64UrlEncode(CredentialId),
				rawId = WebEncoders.Base64UrlEncode(CredentialId),
				type = "public-key",
				authenticatorAttachment = "platform",
				clientExtensionResults = new { },
				response = new
				{
					clientDataJSON = WebEncoders.Base64UrlEncode(clientData),
					authenticatorData = WebEncoders.Base64UrlEncode(authData),
					signature = WebEncoders.Base64UrlEncode(signature),
					userHandle = WebEncoders.Base64UrlEncode(_userHandle)
				}
			});
		}

		private static byte[] ClientData(string type, string challenge, string origin) =>
			JsonSerializer.SerializeToUtf8Bytes(new { type, challenge, origin, crossOrigin = false });

		private static byte[] Counter(uint value) => new[] { (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value };

		//	CBOR text and byte strings (lengths below 256 are enough here)
		private static byte[] Text(string value) => Header(0x60, Encoding.UTF8.GetBytes(value));
		private static byte[] Bytes(byte[] value) => Header(0x40, value);

		private static byte[] Header(byte major, byte[] value) => value.Length switch
		{
			< 24 => Concat(new[] { (byte)(major | value.Length) }, value),
			< 256 => Concat(new[] { (byte)(major | 24), (byte)value.Length }, value),
			_ => Concat(new[] { (byte)(major | 25), (byte)(value.Length >> 8), (byte)value.Length }, value)
		};

		private static byte[] Concat(params byte[][] parts) => parts.SelectMany(p => p).ToArray();
	}
}
