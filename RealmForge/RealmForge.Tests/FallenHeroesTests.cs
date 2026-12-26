using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the hall of the fallen heroes: the heroes come back as stored, the last fallen first, the broken ones are
///	left out, and only small images are kept as portraits.
///	</summary>
public class FallenHeroesTests
{
	///	<summary>Checks that the heroes come back the last fallen first, and that a broken text reads as none.</summary>
	[Fact]
	public void The_heroes_are_stored_and_read_back()
	{
		var first = new FallenHeroDto(Guid.NewGuid(), null, "Brunilde", "Nana Guerriera 3", null, 600, "Travolta da un troll", "Non arretrò mai.", DateTimeOffset.UtcNow.AddDays(-2));
		var last = new FallenHeroDto(Guid.NewGuid(), Guid.NewGuid(), "Mirela", "", null, null, "", "", DateTimeOffset.UtcNow);
		var read = FallenHeroes.Read(FallenHeroes.Write(new[] { first, last }));
		Assert.Equal(new[] { "Mirela", "Brunilde" }, read.Select(h => h.Name));
		Assert.Equal(first, read[1]);
		Assert.Empty(FallenHeroes.Read("[oops"));
		Assert.Null(FallenHeroes.Write(new List<FallenHeroDto>()));
	}

	///	<summary>Checks that only small image data URLs are kept as portraits.</summary>
	[Fact]
	public void Only_small_images_are_portraits()
	{
		Assert.True(FallenHeroes.ValidPortrait(null));
		Assert.True(FallenHeroes.ValidPortrait("data:image/jpeg;base64,AAAA"));
		Assert.False(FallenHeroes.ValidPortrait("https://example.com/a.jpg"));
		Assert.False(FallenHeroes.ValidPortrait("data:image/jpeg;base64," + new string('A', FallenHeroes.MaxPortrait)));
	}
}
