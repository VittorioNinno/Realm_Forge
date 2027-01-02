using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using RealmForge.Api.Security;
using RealmForge.Infrastructure.Persistence;
using RealmForge.Shared.Campaigns;

namespace RealmForge.Api.Campaigns
{
	///	<summary>
	///	The table screen: a second window of a master's virtual tabletop, on a monitor (or a touch screen) the players sit
	///	round. It sees the table as the players do (X-Rf-Screen: table): nothing hidden, the party's characters as its own.
	///	When a player acts on it (X-Rf-Act-As: their id) the request is theirs: their rights and limits (their turn, their
	///	moves), their name on the rolls, their achievements. Only a master or co-master of the campaign may ask for it, only
	///	for a player of that campaign, and only on the table (maps, rolls, encounters, treasure).
	///	Another device (a TV, a tablet) shows it without signing in through a link the master made (X-Rf-Screen-Key): it
	///	stands for that master on that table only, the campaign itself read, the table and the sheets of its characters.
	///	</summary>
	public static partial class TableScreen
	{
		//	The header of a request made by the table screen
		public const string ScreenHeader = "X-Rf-Screen";

		//	The header that names the player acting on the table screen
		public const string ActAsHeader = "X-Rf-Act-As";

		//	The header that carries the key of a table-screen link
		public const string KeyHeader = "X-Rf-Screen-Key";

		///	<summary>How a link's key is kept: its SHA-256, in hex.</summary>
		public static string Hash(string key) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key ?? string.Empty))).ToLowerInvariant();

		[GeneratedRegex(@"^/api/characters/(?<id>[0-9a-fA-F-]{36})(?:/|$)", RegexOptions.IgnoreCase)]
		private static partial Regex CharacterRoute();

		[GeneratedRegex(@"\Ainventory/[0-9a-fA-F-]{36}/identify\z", RegexOptions.IgnoreCase)]
		private static partial Regex IdentifyRoute();

		private static readonly AsyncLocal<HashSet<string>?> party = new();
		private static readonly HashSet<string> Acting = ["maps", "rolls", "encounters", "treasure"];

		[GeneratedRegex(@"^/api/campaigns/(?<id>[0-9a-fA-F-]{36})(?:/(?<part>[a-z-]+))?", RegexOptions.IgnoreCase)]
		private static partial Regex CampaignRoute();

		///	<summary>The players of the campaign, when the request is the table screen looking at the table (null otherwise).</summary>
		public static HashSet<string>? Party => party.Value;

		///	<summary>
		///	Reads the table-screen headers of a request and makes it the screen's, or the player's it acts for,
		///	before the rest of the pipeline.
		///	</summary>
		public static async Task Middleware(HttpContext http, Func<Task> next)
		{
			var key = http.Request.Headers[KeyHeader].ToString();
			if (key.Length > 0 && !await LinkedAsync(http, key))
			{
				http.Response.StatusCode = StatusCodes.Status403Forbidden;
				return;
			}
			if (http.Request.Headers[ScreenHeader].ToString() != "table" || http.User.Identity?.IsAuthenticated != true
				|| CampaignRoute().Match(http.Request.Path.Value ?? string.Empty) is not { Success: true } route
				|| !Guid.TryParse(route.Groups["id"].Value, out var campaignId))
			{
				await next();
				return;
			}
			var context = http.RequestServices.GetRequiredService<RealmForgeDbContext>();
			var me = ContentAccess.GetUserId(http.User);
			var members = await context.CampaignMembers.AsNoTracking().Where(m => m.CampaignId == campaignId)
				.Select(m => new { m.UserId, m.Role }).ToListAsync(http.RequestAborted);
			if (members.FirstOrDefault(m => m.UserId == me) is not { } mine || !CampaignRules.RunsTheTable(mine.Role))
			{
				http.Response.StatusCode = StatusCodes.Status403Forbidden;
				return;
			}
			var players = members.Where(m => m.Role == CampaignRole.Player).Select(m => m.UserId).ToHashSet();
			var actAs = http.Request.Headers[ActAsHeader].ToString();
			if (actAs.Length > 0)
			{
				if (!players.Contains(actAs) || !Acting.Contains(route.Groups["part"].Value.ToLowerInvariant()))
				{
					http.Response.StatusCode = StatusCodes.Status403Forbidden;
					return;
				}
				//	From here on the request is the player's
				var identity = new ClaimsIdentity(
					http.User.Claims.Where(c => c.Type is not (ClaimTypes.NameIdentifier or "sub")).Append(new Claim(ClaimTypes.NameIdentifier, actAs)),
					http.User.Identity.AuthenticationType ?? "TableScreen");
				http.User = new ClaimsPrincipal(identity);
				await next();
				return;
			}
			party.Value = players;
			try
			{
				await next();
			}
			finally
			{
				party.Value = null;
			}
		}

		///	<summary>
		///	What a linked device does with a character of the table: reads its sheet, keeps its play state and identifies an
		///	item; never the people it is shared with, its build or its deletion.
		///	</summary>
		public static bool AllowsCharacter(string method, string path)
		{
			var rest = CharacterRoute().Replace(path, string.Empty).TrimEnd('/');
			return HttpMethods.IsGet(method) ? !rest.StartsWith("shares", StringComparison.OrdinalIgnoreCase)
				: HttpMethods.IsPut(method) ? rest.Equals("sheet", StringComparison.OrdinalIgnoreCase)
				: HttpMethods.IsPost(method) && IdentifyRoute().IsMatch(rest);
		}

		///	<summary>
		///	A device linked by a master: the request stands for that master, as the table screen, on the table of the link's
		///	campaign only (the campaign read, its table, the sheets of its characters); anything else is refused.
		///	</summary>
		private static async Task<bool> LinkedAsync(HttpContext http, string key)
		{
			var context = http.RequestServices.GetRequiredService<RealmForgeDbContext>();
			var hash = Hash(key);
			if (await context.TableScreenLinks.AsNoTracking().FirstOrDefaultAsync(l => l.KeyHash == hash, http.RequestAborted) is not { } link)
			{
				return false;
			}
			var path = http.Request.Path.Value ?? string.Empty;
			var get = HttpMethods.IsGet(http.Request.Method);
			bool allowed;
			if (CampaignRoute().Match(path) is { Success: true } route && Guid.TryParse(route.Groups["id"].Value, out var campaignId))
			{
				var part = route.Groups["part"].Value.ToLowerInvariant();
				allowed = campaignId == link.CampaignId && (part.Length == 0 ? get : Acting.Contains(part));
			}
			else if (CharacterRoute().Match(path) is { Success: true } character && Guid.TryParse(character.Groups["id"].Value, out var characterId))
			{
				allowed = AllowsCharacter(http.Request.Method, path)
					&& await context.CampaignCharacters.AnyAsync(c => c.CampaignId == link.CampaignId && c.CharacterId == characterId, http.RequestAborted);
			}
			else
			{
				//	What the sheets of the table read besides (the rules of a character, without changing anything)
				allowed = get && path.StartsWith("/api/characters/context", StringComparison.OrdinalIgnoreCase);
			}
			if (!allowed)
			{
				return false;
			}
			http.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, link.CreatedById) }, "TableScreenLink"));
			http.Request.Headers[ScreenHeader] = "table";
			return true;
		}
	}
}
