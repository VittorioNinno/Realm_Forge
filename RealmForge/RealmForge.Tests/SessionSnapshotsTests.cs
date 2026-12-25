using RealmForge.Api.Campaigns;
using RealmForge.Domain.Entities;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

public class SessionSnapshotsTests
{
	private static readonly DateTimeOffset Now = new(2026, 12, 15, 21, 0, 0, TimeSpan.Zero);

	private static string Webp(int extra = 0) =>
		"data:image/webp;base64," + Convert.ToBase64String([.. "RIFF"u8, 1, 0, 0, 0, .. "WEBPVP8 "u8, .. new byte[extra]]);

	private static string Jpeg() => "data:image/jpeg;base64," + Convert.ToBase64String([0xFF, 0xD8, 0xFF, 0xE0, 0, 0]);

	private static string? Refuse(CampaignRole role = CampaignRole.Player, string? image = null, string? thumb = null, int width = 800, int height = 600,
		string? caption = "Il drago", int inSession = 0, int mine = 0, int inCampaign = 0) =>
		SessionSnapshots.Refusal(role, image ?? Webp(), thumb ?? Webp(), width, height, caption, inSession, mine, inCampaign);

	[Fact]
	public void AGoodSnapshotIsAccepted()
	{
		Assert.Null(Refuse());
		Assert.Null(Refuse(CampaignRole.Master, Jpeg(), Jpeg()));
	}

	[Theory]
	[InlineData(CampaignRole.Master)]
	[InlineData(CampaignRole.CoMaster)]
	[InlineData(CampaignRole.Player)]
	public void EveryMemberCanTake(CampaignRole role) => Assert.True(SessionSnapshots.CanTake(role));

	[Fact]
	public void OnlyMastersEditAnyPlayersTheirOwn()
	{
		Assert.True(SessionSnapshots.CanEdit(CampaignRole.Master, false));
		Assert.True(SessionSnapshots.CanEdit(CampaignRole.CoMaster, false));
		Assert.False(SessionSnapshots.CanEdit(CampaignRole.Player, false));
		Assert.True(SessionSnapshots.CanEdit(CampaignRole.Player, true));
	}

	[Fact]
	public void MastersAreCapturedAsThePlayersSeeTheTable()
	{
		Assert.True(SessionSnapshots.NeedsPlayerView(CampaignRole.Master));
		Assert.True(SessionSnapshots.NeedsPlayerView(CampaignRole.CoMaster));
		Assert.False(SessionSnapshots.NeedsPlayerView(CampaignRole.Player));
	}

	[Fact]
	public void TheSessionHasARoomLimitAndAPlayerAPersonalOne()
	{
		Assert.NotNull(Refuse(inSession: SessionSnapshots.MaxPerSession));
		Assert.Null(Refuse(inSession: SessionSnapshots.MaxPerSession - 1));
		Assert.NotNull(Refuse(CampaignRole.Player, mine: SessionSnapshots.MaxPerPlayer));
		Assert.Null(Refuse(CampaignRole.Master, mine: SessionSnapshots.MaxPerPlayer + 5));
		Assert.NotNull(Refuse(CampaignRole.Master, inCampaign: SessionSnapshots.MaxPerCampaign));
	}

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

	[Theory]
	[InlineData(8, 600)]
	[InlineData(800, 8)]
	[InlineData(1601, 600)]
	[InlineData(800, 4000)]
	public void TheEdgeIsBounded(int width, int height) => Assert.NotNull(Refuse(width: width, height: height));

	[Fact]
	public void TheLargestAllowedEdgeIsAccepted() => Assert.Null(Refuse(width: SessionSnapshots.MaxEdge, height: SessionSnapshots.MaxEdge));

	[Theory]
	[InlineData(null, "")]
	[InlineData("   ", "")]
	[InlineData("  Il portone  ", "Il portone")]
	[InlineData("Riga\none\ttab", "Rigaonetab")]
	public void CaptionsAreCleaned(string? raw, string expected) => Assert.Equal(expected, SessionSnapshots.CleanCaption(raw));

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

	[Fact]
	public void TheSessionBeingPlayedIsTheOneClosestToNow()
	{
		var tonight = S(CampaignSessionStatus.Planned, -1);
		var nextWeek = S(CampaignSessionStatus.Planned, 24 * 7);
		var lastWeek = S(CampaignSessionStatus.Played, -24 * 7);
		Assert.Equal(tonight.Item1, SessionSnapshots.CurrentSession([nextWeek, lastWeek, tonight], Now));
	}

	[Fact]
	public void CancelledUndatedAndFarSessionsAreNotCurrent()
	{
		Assert.Null(SessionSnapshots.CurrentSession([S(CampaignSessionStatus.Cancelled, 0), (Guid.NewGuid(), CampaignSessionStatus.Planned, null), S(CampaignSessionStatus.Planned, 7), S(CampaignSessionStatus.Played, -19)], Now));
		Assert.Null(SessionSnapshots.CurrentSession([], Now));
	}

	[Fact]
	public void TheWindowEdgesCount()
	{
		Assert.NotNull(SessionSnapshots.CurrentSession([S(CampaignSessionStatus.Planned, -18)], Now));
		Assert.NotNull(SessionSnapshots.CurrentSession([S(CampaignSessionStatus.Planned, 6)], Now));
	}

	private static SnapshotInfo Shot(Guid session, string caption, int minute) => new(Guid.NewGuid(), session, "u", caption, Now.AddMinutes(minute));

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

	[Fact]
	public void TheRecapKeepsNoMoreThanTheSessionHolds()
	{
		var id = Guid.NewGuid();
		var many = Enumerable.Range(0, SessionSnapshots.MaxPerSession + 5).Select(i => Shot(id, $"n{i}", i));
		Assert.Equal(SessionSnapshots.MaxPerSession, SessionSnapshots.RecapLines(many, id, LanguageCode.En).Count);
	}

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
