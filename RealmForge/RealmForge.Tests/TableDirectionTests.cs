using RealmForge.Shared.Campaigns;
using Xunit;

namespace RealmForge.Tests
{
	public class TableDirectionTests
	{
		private static readonly DateTimeOffset Now = new(2026, 12, 14, 18, 0, 0, TimeSpan.Zero);
		private static readonly Guid Map = Guid.NewGuid();
		private static readonly Guid OtherMap = Guid.NewGuid();
		private static readonly Guid Encounter = Guid.NewGuid();

		private static SoundSceneLink Link(SoundSceneUse use, Guid? map, Guid? encounter, int minutesAgo) =>
			new(Guid.NewGuid(), use, map, encounter, Now.AddMinutes(-minutesAgo));

		[Fact]
		public void Fresh_OnlyForAFewSecondsAfterTheCurtain()
		{
			Assert.False(TableDirection.Fresh(null, Now));
			Assert.True(TableDirection.Fresh(Now.AddSeconds(-2), Now));
			Assert.True(TableDirection.Fresh(Now.AddSeconds(-11), Now));
			Assert.False(TableDirection.Fresh(Now.AddSeconds(-12), Now));
			Assert.False(TableDirection.Fresh(Now.AddMinutes(5), Now));
		}

		[Fact]
		public void CleanSubtitle_FoldsSpacesDropsControlsAndCuts()
		{
			Assert.Null(TableDirection.CleanSubtitle(null));
			Assert.Null(TableDirection.CleanSubtitle("  \t\n "));
			Assert.Equal("Il vento ulula tra le rovine", TableDirection.CleanSubtitle("  Il vento\u0007  ulula\n\ntra le   rovine "));
			var cut = TableDirection.CleanSubtitle(new string('a', 200))!;
			Assert.Equal(TableDirection.MaxSubtitle, cut.Length);
			//	A character outside the basic plane is never split in two at the cut
			var emoji = TableDirection.CleanSubtitle(new string('a', TableDirection.MaxSubtitle - 1) + "\U0001F525")!;
			Assert.False(char.IsHighSurrogate(emoji[^1]));
		}

		[Fact]
		public void AmbienceOf_TheFirstSceneOfTheMapThatIsNotAFight()
		{
			var fight = Link(SoundSceneUse.Fight, Map, null, 30);
			var old = Link(SoundSceneUse.Manual, Map, null, 20);
			var ambience = Link(SoundSceneUse.Ambience, Map, null, 10);
			var elsewhere = Link(SoundSceneUse.Ambience, OtherMap, null, 40);
			Assert.Equal(old.Id, TableDirection.AmbienceOf(new[] { fight, ambience, old, elsewhere }, Map));
			Assert.Null(TableDirection.AmbienceOf(new[] { fight }, Map));
		}

		[Fact]
		public void FightMusicOf_TheEncounterFirstThenTheMap()
		{
			var ofMap = Link(SoundSceneUse.Fight, Map, null, 30);
			var ofEncounter = Link(SoundSceneUse.Fight, null, Encounter, 10);
			var ambience = Link(SoundSceneUse.Ambience, Map, null, 40);
			Assert.Equal(ofEncounter.Id, TableDirection.FightMusicOf(new[] { ofMap, ofEncounter, ambience }, Map, Encounter));
			Assert.Equal(ofMap.Id, TableDirection.FightMusicOf(new[] { ofMap, ofEncounter, ambience }, Map, Guid.NewGuid()));
			Assert.Equal(ofEncounter.Id, TableDirection.FightMusicOf(new[] { ofMap, ofEncounter }, null, Encounter));
			Assert.Null(TableDirection.FightMusicOf(new[] { ambience }, Map, Encounter));
			Assert.Null(TableDirection.FightMusicOf(new[] { ofMap }, OtherMap, null));
		}

		[Fact]
		public void Before_KeepsTheAmbienceAcrossTwoFightsInARow()
		{
			var track = Guid.NewGuid();
			var ambienceScene = Guid.NewGuid();
			var firstFight = Guid.NewGuid();
			var secondFight = Guid.NewGuid();
			var first = TableDirection.Before(null, track, "a,b", ambienceScene, firstFight);
			Assert.Equal(new SoundBeforeFight(track, "a,b", ambienceScene, firstFight), first);

			//	The music of the first fight still plays when the second starts: the ambience stays the one to come back to
			var second = TableDirection.Before(first, Guid.NewGuid(), "c", firstFight, secondFight);
			Assert.Equal(new SoundBeforeFight(track, "a,b", ambienceScene, secondFight), second);

			//	The masters changed the music meanwhile: what plays now is kept instead
			var other = Guid.NewGuid();
			Assert.Equal(new SoundBeforeFight(other, null, null, secondFight), TableDirection.Before(first, other, null, null, secondFight));
		}

		[Fact]
		public void ComesBack_OnlyWhileTheMusicOfTheFightPlays()
		{
			var fight = Guid.NewGuid();
			var kept = new SoundBeforeFight(Guid.NewGuid(), null, null, fight);
			Assert.True(TableDirection.ComesBack(kept, fight));
			Assert.False(TableDirection.ComesBack(kept, Guid.NewGuid()));
			Assert.False(TableDirection.ComesBack(kept, null));
			Assert.False(TableDirection.ComesBack(null, fight));
		}

		[Fact]
		public void ReadBefore_RoundTripsAndToleratesBadJson()
		{
			var kept = new SoundBeforeFight(Guid.NewGuid(), "x", Guid.NewGuid(), Guid.NewGuid());
			Assert.Equal(kept, TableDirection.ReadBefore(TableDirection.Write(kept)));
			Assert.Null(TableDirection.ReadBefore(null));
			Assert.Null(TableDirection.ReadBefore("{not json"));
		}
	}
}
