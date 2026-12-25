using RealmForge.Client.Localization;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Client.Components
{
	///	<summary>
	///	While an attack or a spell is aimed: on each possible target, its distance from the attacker (the height between
	///	them included), whether it is in normal range, at long range (disadvantage) or out of reach, and the cover the
	///	walls, low walls, arrow slits and creatures along the line of fire give it (LineOfFire, the same rules the server
	///	rolls with). The line of fire is drawn to the target under the pointer and to the targets waiting for confirmation;
	///	the master or the attacker can waive the cover or the long range disadvantage with a click.
	///	</summary>
	public partial class CampaignMap
	{
		///	<summary>
		///	The label shown next to a target while aiming (in range, long range, cover…): its text, its style class and its tooltip.
		///	</summary>
		private sealed record AimTagInfo(string Text, string Css, string Title);

		//	The waivers of the attack being aimed (carried to its confirmation)
		private bool aimIgnoreCover;
		private bool aimIgnoreLong;

		//	The target under the pointer while aiming (its line of fire is drawn)
		private Guid? aimHover;

		//	The preview of a shot at a target: the creatures the players can see stand in the way, the two tokens left out
		private ShotPreview ShotAt(MapTokenDto attacker, MapTokenDto target, AttackReach reach) =>
			LineOfFire.Preview(gridType, grid, offsetX, offsetY, terrainCells, ClosedDoors().ToHashSet(),
				(attacker.X, attacker.Y, attacker.Size, attacker.Elevation), (target.X, target.Y, target.Size, target.Elevation), reach,
				tokens.Where(k => k.Id != attacker.Id && k.Id != target.Id && IsCreature(k)).Select(k => (k.X, k.Y, k.Size)));

		private static bool IsCreature(MapTokenDto t) => !t.Hidden && t.Kind is TokenKind.Character or TokenKind.Npc or TokenKind.Monster;

		private AimTagInfo? AimTag(MapTokenDto t)
		{
			if (aim is null || tokens.FirstOrDefault(k => k.Id == aim.AttackerId) is not { } attacker || t.Id == attacker.Id || !IsTarget(t))
			{
				return null;
			}
			return TagOf(ShotAt(attacker, t, aim.Attack.Reach ?? AttackReach.Melee), aimIgnoreCover, aimIgnoreLong);
		}

		//	The badge of a shot: distance, long range, cover; the waived parts said so
		private AimTagInfo TagOf(ShotPreview shot, bool ignoreCover, bool ignoreLong)
		{
			var parts = new List<string> { DistanceText(shot.Gap) };
			var titles = new List<string> { UiText.VttAimDistance(DistanceText(shot.Gap), Lang) };
			if (!shot.Can)
			{
				parts.Add(UiText.VttAimTagOut(Lang));
				titles.Add(UiText.VttAimOutHint(Lang));
			}
			else if (shot.Far)
			{
				parts.Add(ignoreLong ? UiText.VttAimIgnored(UiText.VttAimLong(Lang), Lang) : UiText.VttAimLong(Lang));
				titles.Add(UiText.VttAimLongHint(Lang));
			}
			if (shot.Blocked)
			{
				parts.Add(UiText.VttAimCoverTotal(Lang));
				titles.Add(UiText.VttAimCoverTotalHint(Lang));
			}
			else if (shot.Cover > 0)
			{
				parts.Add(ignoreCover ? UiText.VttAimIgnored(UiText.VttAimCover(shot.Cover, Lang), Lang) : UiText.VttAimCover(shot.Cover, Lang));
				titles.Add(shot.ByCreature ? UiText.VttAimCoverCreatureHint(Lang) : UiText.VttAimCoverHint(shot.Cover, Lang));
			}
			return new AimTagInfo(string.Join(" · ", parts), CssOf(shot, ignoreCover, ignoreLong), string.Join(" · ", titles));
		}

		private static string CssOf(ShotPreview shot, bool ignoreCover, bool ignoreLong) =>
			!shot.Can || shot.Blocked ? "out" : shot.LongDisadvantage(ignoreLong) ? "far" : shot.ArmorBonus(ignoreCover) > 0 ? "cover" : "in";

		//	The waivers are offered for an attack roll (not for a spell with a saving throw), when something could be waived
		private bool AimWaivable => aim is { Save: null, Maneuver: null };

		//	The lines of fire to draw: to the target under the pointer while aiming, to the targets of an attack waiting
		//	for confirmation
		private IEnumerable<(double X1, double Y1, double X2, double Y2, string Css)> FireLines()
		{
			if (pending is { Kind: "attack", Aim: { } waiting } p && tokens.FirstOrDefault(k => k.Id == p.CasterId) is { } caster)
			{
				foreach (var id in p.Targets)
				{
					if (tokens.FirstOrDefault(k => k.Id == id) is { } target)
					{
						yield return LineOf(caster, target, ShotAt(caster, target, waiting.Attack.Reach ?? AttackReach.Melee), p.IgnoreCover, p.IgnoreLong);
					}
				}
				yield break;
			}
			if (aim is { } current && aimHover is { } hover && hover != current.AttackerId
				&& tokens.FirstOrDefault(k => k.Id == current.AttackerId) is { } attacker
				&& tokens.FirstOrDefault(k => k.Id == hover) is { } aimed && IsTarget(aimed))
			{
				yield return LineOf(attacker, aimed, ShotAt(attacker, aimed, current.Attack.Reach ?? AttackReach.Melee), aimIgnoreCover, aimIgnoreLong);
			}
		}

		private (double, double, double, double, string) LineOf(MapTokenDto from, MapTokenDto to, ShotPreview shot, bool ignoreCover, bool ignoreLong)
		{
			var (x1, y1) = MapGeometry.Center(gridType, grid, offsetX, offsetY, from.X, from.Y, from.Size);
			var (x2, y2) = MapGeometry.Center(gridType, grid, offsetX, offsetY, to.X, to.Y, to.Size);
			return (x1, y1, x2, y2, CssOf(shot, ignoreCover, ignoreLong));
		}

		private void AimHover(Guid id)
		{
			aimHover = id;
		}

		private void AimLeave(Guid id)
		{
			if (aimHover == id)
			{
				aimHover = null;
			}
		}

		//	A distance of the grid in the reader's unit (metres in Italian, feet in English)
		private string DistanceText(int cells)
		{
			var value = (cells * UiText.VttPerCell(Lang)).ToString("0.#", System.Globalization.CultureInfo.GetCultureInfo(Lang == Shared.Enums.LanguageCode.It ? "it-IT" : "en-GB"));
			return $"{value} {UiText.VttUnit(Lang)}";
		}
	}
}
