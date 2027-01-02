using Microsoft.EntityFrameworkCore;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Identity;
using RealmForge.Infrastructure.Persistence.Seeding;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Identity;
using RealmForge.Api.Email;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace RealmForge.Api
{
	///	<summary>
	///	API entry point: PostgreSQL, Identity with bearer tokens under /api/auth, e-mail, CORS for the Blazor client,
	///	migrations (development) and the synchronization of the Base content at startup.
	///	</summary>
	public class Program
	{
		//	Rate limit of the account endpoints (sign-in, registration, passwords, e-mail, account deletion)
		public const string AuthRateLimit = "auth";

		//	The answers to a search for a date, open to whoever has the link
		public const string AnswerRateLimit = "answers";

		//	The guests made from one address
		public const string GuestRateLimit = "guests";

		///	<summary>Builds and runs the API: services, database, authentication, middleware and endpoints.</summary>
		public static async Task Main(string[] args)
		{
			//	dotnet run -- --push-keys: a new pair of keys for the push notifications, to put in user-secrets (Push:PublicKey,
			//	Push:PrivateKey) with the contact of the site (Push:Subject); nothing else runs
			if (args.Contains("--push-keys"))
			{
				var (publicKey, privateKey) = RealmForge.Api.Push.WebPushSender.NewKeys();
				Console.WriteLine($"dotnet user-secrets set \"Push:PublicKey\" \"{publicKey}\"");
				Console.WriteLine($"dotnet user-secrets set \"Push:PrivateKey\" \"{privateKey}\"");
				Console.WriteLine("dotnet user-secrets set \"Push:Subject\" \"mailto:<your address>\"");
				return;
			}

			var builder = WebApplication.CreateBuilder(args);

			//	Configure connection string and register DbContext (PostgreSQL)
			//	The connection string is never committed: it comes from user-secrets (development)
			//	or from the ConnectionStrings__DefaultConnection environment variable (CI / production)
			//	Hosted databases (e.g. Neon) give a postgresql:// URL: it is converted to the Npgsql format
			var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") is { Length: > 0 } configured
				? PostgresConnectionString.Normalize(configured)
				: null;
			//	The tables waiting for news wake the moment a map, a token or an encounter is saved
			builder.Services.AddSingleton<RealmForge.Api.Realtime.TableSignals>();
			builder.Services.AddSingleton<RealmForge.Api.Realtime.TableChangeInterceptor>();
			builder.Services.AddSingleton<RealmForge.Api.Achievements.DiceStatsInterceptor>();
			builder.Services.AddSingleton<RealmForge.Api.Achievements.CampaignTrophyInterceptor>();
			builder.Services.AddSingleton<RealmForge.Api.Wrapped.WrappedInterceptor>();
			builder.Services.AddDbContext<RealmForgeDbContext>((services, options) =>
				options.UseNpgsql(connectionString ?? string.Empty)
					.AddInterceptors(services.GetRequiredService<RealmForge.Api.Realtime.TableChangeInterceptor>(),
						services.GetRequiredService<RealmForge.Api.Achievements.DiceStatsInterceptor>(),
						services.GetRequiredService<RealmForge.Api.Achievements.CampaignTrophyInterceptor>(),
						services.GetRequiredService<RealmForge.Api.Wrapped.WrappedInterceptor>()));

			//	Accounts: ASP.NET Core Identity with bearer tokens (endpoints mapped under /api/auth)
			builder.Services.AddAuthorization();
			builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options =>
				{
					options.User.RequireUniqueEmail = true;

					//	Version 3 of the Identity tables adds the passkeys (AspNetUserPasskeys)
					options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
				})
				.AddEntityFrameworkStores<RealmForgeDbContext>()
				.AddClaimsPrincipalFactory<GuestClaimsFactory>();

			//	Passkeys are created and used on the client's page, so the relying party is the client's domain (not the API's):
			//	Passkeys:ServerDomain, or the host of the first allowed origin; the browser's origin must be an allowed one
			builder.Services.AddOptions<IdentityPasskeyOptions>().Configure<IConfiguration>(PasskeyOrigins.Configure);

			//	Keys for bearer tokens and e-mail links live in the database: a restarted or redeployed container
			//	(e.g. on a free hosting plan) keeps users signed in and the links already sent still work
			builder.Services.AddDataProtection()
				.SetApplicationName("RealmForge")
				.PersistKeysToDbContext<RealmForgeDbContext>();

			//	Behind a hosting proxy (Render, a reverse proxy) the original scheme and client IP come from X-Forwarded-* headers
			builder.Services.Configure<ForwardedHeadersOptions>(options =>
			{
				options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
				options.KnownIPNetworks.Clear();
				options.KnownProxies.Clear();
			});

			//	Sign-in, registration, password and e-mail requests: at most RateLimit:AuthPerMinute per minute for each
			//	address and endpoint (reads are not limited), against password guessing and e-mail flooding
			var authPerMinute = Math.Max(1, builder.Configuration.GetValue("RateLimit:AuthPerMinute", 10));
			builder.Services.AddRateLimiter(options =>
			{
				options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
				options.AddPolicy(AuthRateLimit, context =>
				{
					if (HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsOptions(context.Request.Method))
					{
						return RateLimitPartition.GetNoLimiter("read");
					}
					var key = $"{context.Connection.RemoteIpAddress}|{context.Request.Path.Value?.ToLowerInvariant()}";
					return RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
					{
						PermitLimit = authPerMinute,
						Window = TimeSpan.FromMinutes(1),
						QueueLimit = 0
					});
				});
				//	A whole class or table may try the site from the same address, a script may not
				options.AddPolicy(GuestRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
					$"guests|{context.Connection.RemoteIpAddress}", _ => new FixedWindowRateLimiterOptions
					{
						PermitLimit = Math.Max(1, builder.Configuration.GetValue("RateLimit:GuestsPerHour", 15)),
						Window = TimeSpan.FromHours(1),
						QueueLimit = 0
					}));
				//	A page saves by itself while the times are marked; a whole table may be behind the same address
				options.AddPolicy(AnswerRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
					$"answers|{context.Connection.RemoteIpAddress}", _ => new FixedWindowRateLimiterOptions
					{
						PermitLimit = 120,
						Window = TimeSpan.FromMinutes(1),
						QueueLimit = 0
					}));
			});

			//	Liveness probe for the hosting platform (/health)
			builder.Services.AddHealthChecks();

			//	Ownership rules for SRD and Homebrew content
			builder.Services.AddSingleton<ContentAccess>();
			builder.Services.AddScoped<ShareService>();
			builder.Services.AddScoped<RealmForge.Api.Campaigns.HomebrewLookup>();
			builder.Services.AddScoped<RealmForge.Api.Search.CompendiumSearch>();
			builder.Services.AddScoped<RealmForge.Api.Campaigns.CampaignCharacterCheck>();
			builder.Services.AddScoped<RealmForge.Api.Characters.CharacterContextBuilder>();
			builder.Services.AddScoped<RealmForge.Infrastructure.Persistence.Trash.TrashBin>();
			builder.Services.AddScoped<RealmForge.Infrastructure.Persistence.Content.ContentCopier>();
			builder.Services.AddScoped<AccountDeletion>();
			builder.Services.AddScoped<GuestAccounts>();
			builder.Services.AddHostedService<GuestPurgeService>();
			builder.Services.AddScoped<RealmForge.Api.Achievements.AchievementService>();
			builder.Services.AddScoped<RealmForge.Api.Achievements.CampaignTrophyService>();
			builder.Services.AddScoped<RealmForge.Api.Achievements.TokenFrameService>();
			builder.Services.AddHostedService<RealmForge.Api.Trash.TrashPurgeService>();

			//	Push notifications (keys in the "Push" section / user-secrets; off without them; no redirects: only the push
			//	services are called)
			builder.Services.Configure<RealmForge.Api.Push.PushOptions>(builder.Configuration.GetSection("Push"));
			builder.Services.AddHttpClient<RealmForge.Api.Push.WebPushSender>(client => client.Timeout = TimeSpan.FromSeconds(15))
				.ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false });
			builder.Services.AddSingleton<RealmForge.Api.Push.PushNotifier>();
			//	The catalogue of the public Homebrew is kept for a minute
			builder.Services.AddMemoryCache();
			//	The sessions told about: on the devices and on Discord (no redirects: only its own address is called)
			builder.Services.AddHttpClient<RealmForge.Api.Campaigns.DiscordNotifier>(client => client.Timeout = TimeSpan.FromSeconds(8))
				.ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false });
			builder.Services.AddScoped<RealmForge.Api.Campaigns.SessionAnnouncer>();
			builder.Services.AddScoped<RealmForge.Api.Campaigns.AvailabilityDesk>();
			builder.Services.AddHostedService<RealmForge.Api.Campaigns.SessionReminderService>();

			//	E-mails for account confirmation and password reset (SMTP settings in the "Email" section / user-secrets)
			builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
			builder.Services.AddHttpContextAccessor();
			builder.Services.AddHttpClient<BrevoEmailClient>(client => client.Timeout = TimeSpan.FromSeconds(30));
			builder.Services.AddTransient<IdentityEmailSender>();
			builder.Services.AddTransient<IEmailSender<ApplicationUser>>(sp => sp.GetRequiredService<IdentityEmailSender>());
			builder.Services.AddTransient<AccountNotices>();

			//	Creating or editing content requires a confirmed e-mail address
			builder.Services.AddScoped<RequireConfirmedEmailFilter>();

			//	Register controllers
			builder.Services.AddControllers();

			//	RFC 7807 problem details for errors and unhandled exceptions
			builder.Services.AddProblemDetails();

			//	Configure OpenAPI / Swagger
			builder.Services.AddOpenApi();

			const string CorsPolicyName = "AllowBlazorClient";

			//	Only the configured client origins may call the API (see "Cors:AllowedOrigins" in appsettings)
			//	A browser sends the origin without a trailing slash: "https://site.dev/" in the settings would never match
			var allowedOrigins = (builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>())
				.Where(o => !string.IsNullOrWhiteSpace(o))
				.Select(o => o.Trim().TrimEnd('/'))
				.ToArray();

			builder.Services.AddCors(options =>
			{
				options.AddPolicy(CorsPolicyName, policy =>
				{
					policy.WithOrigins(allowedOrigins)
							.AllowAnyMethod()
							.AllowAnyHeader()
							.WithExposedHeaders(RequireConfirmedEmailFilter.ErrorHeader);
				});
			});

			var app = builder.Build();

			//	One line at startup tells which mail settings are in use (never the password)
			var email = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<EmailOptions>>().Value;
			var startupLogger = app.Services.GetRequiredService<ILogger<Program>>();
			if (email.UsesBrevo)
			{
				startupLogger.LogInformation("E-mail: Brevo API as sender {From}, key set", email.SenderAddress ?? "MISSING (set Email:FromAddress)");
			}
			else if (email.UsesSmtp)
			{
				startupLogger.LogInformation("E-mail: SMTP {Host}:{Port} as {Username}, sender {From}, password {PasswordState}",
					email.Host, email.Port, email.Username, email.SenderAddress, string.IsNullOrWhiteSpace(email.Password) ? "MISSING" : "set");
			}
			else
			{
				startupLogger.LogWarning("E-mail: not configured (neither Brevo nor SMTP), confirmation links are written to this log");
			}


			//	Checked after Build() so that design-time tools (dotnet ef migrations add) keep working without a database
			if (string.IsNullOrWhiteSpace(connectionString))
			{
				throw new InvalidOperationException(
					"Missing connection string 'DefaultConnection'. For local development run, from the RealmForge.Api folder:\n" +
					"dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"Host=localhost;Port=5432;Database=realm_forge_db;Username=postgres;Password=<your password>\"");
			}

			//	Configure the HTTP request pipeline
			app.UseForwardedHeaders();
			app.UseExceptionHandler();
			app.UseStatusCodePages();

			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
				app.MapScalarApiReference();
			}

			//	HTTPS is terminated in front of the API (Cloudflare, Render): inside the container it listens on HTTP only, and
			//	the redirect would have no port to send to. It stays on where the API itself has an HTTPS address (local runs)
			var urls = app.Configuration["URLS"] ?? string.Empty;
			if (!string.IsNullOrEmpty(app.Configuration["HTTPS_PORTS"]) || !string.IsNullOrEmpty(app.Configuration["HTTPS_PORT"])
				|| urls.Contains("https://", StringComparison.OrdinalIgnoreCase))
			{
				app.UseHttpsRedirection();
			}

			app.UseCors(CorsPolicyName);

			app.UseAuthentication();
			app.Use(GuestAccounts.Middleware);
			app.Use(RealmForge.Api.Campaigns.TableScreen.Middleware);
			app.UseAuthorization();
			app.UseRateLimiter();

			app.MapGroup("/api/auth").WithTags("Auth").RequireRateLimiting(AuthRateLimit).MapIdentityApi<ApplicationUser>();
			app.MapControllers();
			app.MapHealthChecks("/health");

			//	Apply pending migrations (in development, or when Database:MigrateOnStartup is true, as on the hosted API)
			//	and synchronize the Base content
			using (var scope = app.Services.CreateScope())
			{
				var dbContext = scope.ServiceProvider.GetRequiredService<RealmForgeDbContext>();
				var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

				if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
				{
					await dbContext.Database.MigrateAsync();
				}

				await DatabaseSeeder.SeedAsync(dbContext, logger);
			}

			await app.RunAsync();
		}
	}
}