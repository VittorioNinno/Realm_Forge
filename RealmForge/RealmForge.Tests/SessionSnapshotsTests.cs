using RealmForge.Api.Campaigns;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the table snapshots: who can take and edit them, the limits per session and per player, and the checks on pictures.
///	</summary>
public class SessionSnapshotsTests
{
	private static readonly DateTimeOffset Now = new(2026, 12, 15, 21, 0, 0, TimeSpan.Zero);

	private static string Webp(int extra = 0) =>
		"data:image/webp;base64," + Convert.ToBase64String([.. "RIFF"u8, 1, 0, 0, 0, .. "WEBPVP8 "u8, .. new byte[extra]]);

	private static string Jpeg() => "data:image/jpeg;base64," + Convert.ToBase64String([0xFF, 0xD8, 0xFF, 0xE0, 0, 0]);

	private static string? Refuse(CampaignRole role = CampaignRole.Player, string? image = null, string? thumb = null, int width = 800, int height = 600,
		string? caption = "Il drago", int inSession = 0, int mine = 0, int inCampaign = 0) =>
		SessionSnapshots.Refusal(role, image ?? Webp(), thumb ?? Webp(), width, height, caption, inSession, mine, inCampaign);

	///	<summary>Checks that a good snapshot is accepted.</summary>
	[Fact]
	public void AGoodSnapshotIsAccepted()
	{
		Assert.Null(Refuse());
		Assert.Null(Refuse(CampaignRole.Master, Jpeg(), Jpeg()));
	}

	///	<summary>Checks that every member can take.</summary>
	[Theory]
	[InlineData(CampaignRole.Master)]
	[InlineData(CampaignRole.CoMaster)]
	[InlineData(CampaignRole.Player)]
	public void EveryMemberCanTake(CampaignRole role) => Assert.True(SessionSnapshots.CanTake(role));

	///	<summary>Checks that only masters edit any players their own.</summary>
	[Fact]
	public void OnlyMastersEditAnyPlayersTheirOwn()
	{
		Assert.True(SessionSnapshots.CanEdit(CampaignRole.Master, false));
		Assert.True(SessionSnapshots.CanEdit(CampaignRole.CoMaster, false));
		Assert.False(SessionSnapshots.CanEdit(CampaignRole.Player, false));
		Assert.True(SessionSnapshots.CanEdit(CampaignRole.Player, true));
	}

	///	<summary>Checks that masters are captured as the players see the table.</summary>
	[Fact]
	public void MastersAreCapturedAsThePlayersSeeTheTable()
	{
		Assert.True(SessionSnapshots.NeedsPlayerView(CampaignRole.Master));
		Assert.True(SessionSnapshots.NeedsPlayerView(CampaignRole.CoMaster));
		Assert.False(SessionSnapshots.NeedsPlayerView(CampaignRole.Player));
	}

	///	<summary>Checks that the session has a room limit and a player a personal one.</summary>
	[Fact]
	public void TheSessionHasARoomLimitAndAPlayerAPersonalOne()
	{
		Assert.NotNull(Refuse(inSession: SessionSnapshots.MaxPerSession));
		Assert.Null(Refuse(inSession: SessionSnapshots.MaxPerSession - 1));
		Assert.NotNull(Refuse(CampaignRole.Player, mine: SessionSnapshots.MaxPerPlayer));
		Assert.Null(Refuse(CampaignRole.Master, mine: SessionSnapshots.MaxPerPlayer + 5));
		Assert.NotNull(Refuse(CampaignRole.Master, inCampaign: SessionSnapshots.MaxPerCampaign));
	}

	///	<summary>Checks that pictures are checked for type bytes and size.</summary>
	[Fact]
	public void PicturesAreCheckedForTypeBytesAndSize()
	{
		Assert.NotNull(Refuse(image: Webp(SessionSnapshots.MaxImageLength)));
		Assert.NotNull(Refuse(thumb: Webp(SessionSnapshots.MaxThumbLength)));
		Assert.NotNull(Refuse(image: "data:image/png;base64," + Convert.ToBase64String([0x89, 0x50, 0x4E, 0x47, 1, 2, 3, 4])));
		Assert.NotNull(Refuse(image: "data:image/webp;base64," + Convert.ToBase64String([1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13])));
		Assert.NotNull(Refuse(image: "data:image/jpeg;base64," + Convert.ToBase64String([1, 2, 3, 4])));
		Assert.NotNull(Refuse(image: "data:image/webp;base64,@@@"));
		Assert.NotNull(Refuse(image: "not an image"));
		Assert.NotNull(Refuse(image: string.Empty));
	}

	///	<summary>Checks that the edge is bounded.</summary>
	[Theory]
	[InlineData(8, 600)]
	[InlineData(800, 8)]
	[InlineData(1601, 600)]
	[InlineData(800, 4000)]
	public void TheEdgeIsBounded(int width, int height) => Assert.NotNull(Refuse(width: width, height: height));

	///	<summary>Checks that the largest allowed edge is accepted.</summary>
	[Fact]
	public void TheLargestAllowedEdgeIsAccepted() => Assert.Null(Refuse(width: SessionSnapshots.MaxEdge, height: SessionSnapshots.MaxEdge));

	///	<summary>Checks that captions are cleaned.</summary>
	[Theory]
	[InlineData(null, "")]
	[InlineData("   ", "")]
	[InlineData("  Il portone  ", "Il portone")]
	[InlineData("Riga\none\ttab", "Rigaonetab")]
	public void CaptionsAreCleaned(string? raw, string expected) => Assert.Equal(expected, SessionSnapshots.CleanCaption(raw));

	///	<summary>Checks that a long caption is refused.</summary>
	[Fact]
	public void ALongCaptionIsRefused()
	{
		Assert.Equal(new string('a', 140), SessionSnapshots.CleanCaption(new string('a', 140)));
		Assert.Null(SessionSnapshots.CleanCaption(new string('a', 141)));
		Assert.NotNull(Refuse(caption: new string('a', 141)));
		Assert.Null(Refuse(caption: null));
	}

	private static (Guid, CampaignSessionStatus, DateTimeOffset?) S(CampaignSessionStatus status, double hours) =>
		(Guid.NewGuid(), status, Now.AddHours(hours));

	///	<summary>Checks that the session being played is the one closest to now.</summary>
	[Fact]
	public void TheSessionBeingPlayedIsTheOneClosestToNow()
	{
		var tonight = S(CampaignSessionStatus.Planned, -1);
		var nextWeek = S(CampaignSessionStatus.Planned, 24 * 7);
		var lastWeek = S(CampaignSessionStatus.Played, -24 * 7);
		Assert.Equal(tonight.Item1, SessionSnapshots.CurrentSession([nextWeek, lastWeek, tonight], Now));
	}

	///	<summary>Checks that cancelled undated and far sessions are not current.</summary>
	[Fact]
	public void CancelledUndatedAndFarSessionsAreNotCurrent()
	{
		Assert.Null(SessionSnapshots.CurrentSession([S(CampaignSessionStatus.Cancelled, 0), (Guid.NewGuid(), CampaignSessionStatus.Planned, null), S(CampaignSessionStatus.Planned, 7), S(CampaignSessionStatus.Played, -19)], Now));
		Assert.Null(SessionSnapshots.CurrentSession([], Now));
	}

	///	<summary>Checks that the window edges count.</summary>
	[Fact]
	public void TheWindowEdgesCount()
	{
		Assert.NotNull(SessionSnapshots.CurrentSession([S(CampaignSessionStatus.Planned, -18)], Now));
		Assert.NotNull(SessionSnapshots.CurrentSession([S(CampaignSessionStatus.Planned, 6)], Now));
	}

	private static SnapshotInfo Shot(Guid session, string caption, int minute) => new(Guid.NewGuid(), session, "u", caption, Now.AddMinutes(minute));

	///	<summary>Checks that the recap tells the snapshots of that session in order.</summary>
	[Fact]
	public void TheRecapTellsTheSnapshotsOfThatSessionInOrder()
	{
		var mine = Guid.NewGuid();
		var other = Guid.NewGuid();
		var lines = SessionSnapshots.RecapLines([Shot(mine, "Secondo", 5), Shot(other, "Altrove", 1), Shot(mine, "", 2), Shot(mine, "  Primo ", 1)], mine, LanguageCode.It);
		Assert.Equal(["Primo", "Istantanea 2", "Secondo"], lines);
		Assert.Equal(["Snapshot 1"], SessionSnapshots.RecapLines([Shot(mine, " ", 1)], mine, LanguageCode.En));
		Assert.Empty(SessionSnapshots.RecapLines([Shot(other, "x", 1)], mine, LanguageCode.It));
	}

	///	<summary>Checks that the recap keeps no more than the session holds.</summary>
	[Fact]
	public void TheRecapKeepsNoMoreThanTheSessionHolds()
	{
		var id = Guid.NewGuid();
		var many = Enumerable.Range(0, SessionSnapshots.MaxPerSession + 5).Select(i => Shot(id, $"n{i}", i));
		Assert.Equal(SessionSnapshots.MaxPerSession, SessionSnapshots.RecapLines(many, id, LanguageCode.En).Count);
	}

	///	<summary>Checks that the draft summary lists the snapshots.</summary>
	[Fact]
	public void TheDraftSummaryListsTheSnapshots()
	{
		var session = new CampaignSession { Number = 3 };
		string Write(IReadOnlyList<string>? snaps) => SessionSummary.Write(session, Now.AddHours(-2), Now, TimeZoneInfo.Utc, LanguageCode.En, [], [], [], [], snaps);
		var with = Write(["The dragon", "Snapshot 2"]);
		Assert.Contains("### Table snapshots", with);
		Assert.Contains("- The dragon", with);
		Assert.Contains("- Snapshot 2", with);
		Assert.DoesNotContain("Table snapshots", Write(null));
		Assert.DoesNotContain("Table snapshots", Write([]));
	}
}
