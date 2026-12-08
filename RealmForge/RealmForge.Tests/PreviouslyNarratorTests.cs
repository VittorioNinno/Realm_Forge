using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

public class PreviouslyNarratorTests
{
	private const string Recap = """
		## La cripta

		- Gli eroi **scoprono** un passaggio segreto sotto l'altare. Dietro c'è una scala.
		- Combattono tre scheletri e li sconfiggono.
		- Mirela tradisce il gruppo e fugge con la [chiave](https://example.org).
		- Comprano provviste.
		- Dormono alla locanda.
		- Il drago si sveglia.
		""";

	[Fact]
	public void MomentsAreTheFirstSentencesWithoutMarkdown()
	{
		var moments = PreviouslyNarrator.Moments(Recap, 10);
		Assert.Contains("Gli eroi scoprono un passaggio segreto sotto l'altare.", moments);
		Assert.Contains("Mirela tradisce il gruppo e fugge con la chiave.", moments);
		Assert.DoesNotContain(moments, m => m.Contains("**") || m.Contains("](") || m.StartsWith('-') || m.StartsWith('#'));
	}

	[Fact]
	public void TheStrongestMomentsAreKeptInOrder()
	{
		var moments = PreviouslyNarrator.Moments(Recap, 3);
		Assert.Equal(3, moments.Count);
		Assert.DoesNotContain("Comprano provviste.", moments);
		Assert.DoesNotContain("Dormono alla locanda.", moments);
		Assert.True(moments.FindIndex(m => m.Contains("scoprono")) < moments.FindIndex(m => m.Contains("Mirela")));
	}

	[Fact]
	public void ComposeOpensWithTheCampaignAndCloses()
	{
		var text = PreviouslyNarrator.Compose("La Corona Spezzata", Recap, LanguageCode.It, new Random(1));
		Assert.Contains("La Corona Spezzata", text);
		Assert.Contains("scoprono", text);
		Assert.EndsWith(".", text);
	}

	[Fact]
	public void TheModelReadsTheRecapAndTheRules()
	{
		var messages = PreviouslyNarrator.Messages("Saga", Recap, LanguageCode.En);
		Assert.Equal("system", messages[0].Role);
		Assert.Contains("Previously, in Saga", messages[0].Content);
		Assert.Contains("passaggio segreto", messages[1].Content);
	}
}
