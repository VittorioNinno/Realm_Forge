using RealmForge.Shared.Characters;

namespace RealmForge.Tests;

public class SpeciesLabelTests
{
	[Theory]
	[InlineData("Coboldo", "Eredità: Sfida", "Coboldo (Eredità: Sfida)")]
	[InlineData("Elfo", "Elfo alto", "Elfo alto")]
	[InlineData("Nano", null, "Nano")]
	[InlineData("Nano", "  ", "Nano")]
	[InlineData(null, "Eredità: Sfida", "Eredità: Sfida")]
	[InlineData(null, null, "")]
	public void SpeciesFirstThenSubspecies(string? species, string? subspecies, string expected)
	{
		Assert.Equal(expected, SpeciesLabel.Of(species, subspecies));
	}
}
