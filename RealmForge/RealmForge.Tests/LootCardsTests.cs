using System.Text.Json;
using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Characters;
using RealmForge.Shared.DTOs;
using Xunit;

namespace RealmForge.Tests
{
	///	<summary>
	///	Tests of the loot cards: what players and masters see of unidentified items, who can give and take, and public names.
	///	</summary>
	public class LootCardsTests
	{
		private const string TrueName = "Wand of Fireballs";
		private const string Secret = "It once belonged to the archmage.";

		private static readonly Guid EntryId = Guid.NewGuid();

		private static readonly TreasureDetailsDto Back = new(ItemRarity.Rare, true, "Wand, rare", "Cast fireball with it.",
			new() { new MagicEffect { Kind = MagicEffectKind.SpellAttack, Value = 1 } }, 7, ItemRecharge.LongRest, "1d6+1", null, new() { "Fireball" });

		private static LootFacts Wand(bool identified) =>
			new(Guid.NewGuid(), null, EntryId, "Charred stick", TrueName, "A stick that smells of smoke", identified, 1, 500000, 1m, Secret);

		private static LootFacts Gem(bool identified, string look = "A red stone") =>
			new(Guid.NewGuid(), null, null, "Bloodstone of Ur", "Bloodstone of Ur", look, identified, 3, 100000, null, Secret);

		// ===== What a player may see of an unidentified item =====

		///	<summary>Checks that See unidentified a player gets only the front.</summary>
		[Fact]
		public void See_Unidentified_APlayerGetsOnlyTheFront()
		{
			var card = LootCards.See(Wand(false), Back, runs: false);

			Assert.Equal("Charred stick", card.Name);
			Assert.Equal("A stick that smells of smoke", card.Appearance);
			Assert.Equal(1m, card.WeightInPounds);
			Assert.False(card.Identified);
			Assert.Equal(LootCards.UnknownKind, card.Kind);
			Assert.Null(card.EntryId);
			Assert.Null(card.ValueInCopper);
			Assert.Null(card.TrueName);
			Assert.Null(card.Secret);
			Assert.Null(card.Details);
		}

		///	<summary>Checks that See unidentified nothing real is in the answer.</summary>
		[Fact]
		public void See_Unidentified_NothingRealIsInTheAnswer()
		{
			var json = JsonSerializer.Serialize(new[] { LootCards.See(Wand(false), Back, false), LootCards.See(Gem(false), Back, false) });

			foreach (var secret in new[] { TrueName, "Bloodstone", Secret, "Cast fireball", "Fireball", "Wand, rare", "1d6+1", "500000", "100000", EntryId.ToString(), LootCards.MagicItemKind })
			{
				Assert.DoesNotContain(secret, json);
			}
		}

		///	<summary>Checks that See unidentified a master gets both sides.</summary>
		[Fact]
		public void See_Unidentified_AMasterGetsBothSides()
		{
			var card = LootCards.See(Wand(false), Back, runs: true);

			Assert.Equal("Charred stick", card.Name);
			Assert.Equal(TrueName, card.TrueName);
			Assert.Equal(Secret, card.Secret);
			Assert.Equal(LootCards.MagicItemKind, card.Kind);
			Assert.Equal(EntryId, card.EntryId);
			Assert.Same(Back, card.Details);
		}

		///	<summary>Checks that PublicName a free item unidentified has none.</summary>
		[Fact]
		public void PublicName_AFreeItemUnidentifiedHasNone()
		{
			Assert.Equal(string.Empty, LootCards.PublicName(Gem(false)));
			Assert.Equal("Bloodstone of Ur", LootCards.PublicName(Gem(true)));
		}

		// ===== Identification =====

		///	<summary>Checks that SeesBack once identified or running the table.</summary>
		[Theory]
		[InlineData(false, false, false)]
		[InlineData(false, true, true)]
		[InlineData(true, false, true)]
		[InlineData(true, true, true)]
		public void SeesBack_OnceIdentifiedOrRunningTheTable(bool identified, bool runs, bool expected)
		{
			Assert.Equal(expected, LootCards.SeesBack(identified, runs));
		}

		///	<summary>Checks that See identified a player gets the back.</summary>
		[Fact]
		public void See_Identified_APlayerGetsTheBack()
		{
			var card = LootCards.See(Wand(false) with { Identified = true }, Back, runs: false);

			Assert.Equal(TrueName, card.Name);
			Assert.Equal(LootCards.MagicItemKind, card.Kind);
			Assert.Equal(EntryId, card.EntryId);
			Assert.Equal(500000, card.ValueInCopper);
			Assert.Same(Back, card.Details);
			//	The master's own fields stay with the master (what the secret says is in the back)
			Assert.Null(card.TrueName);
			Assert.Null(card.Secret);
		}

		// ===== Assignment =====

		///	<summary>Checks that CanReceive a master gives to anyone a player to their own.</summary>
		[Theory]
		[InlineData(true, false, true)]
		[InlineData(true, true, true)]
		[InlineData(false, true, true)]
		[InlineData(false, false, false)]
		public void CanReceive_AMasterGivesToAnyone_APlayerToTheirOwn(bool runs, bool owns, bool expected)
		{
			Assert.Equal(expected, LootCards.CanReceive(runs, owns));
		}

		///	<summary>Checks that CanTake only what is in the chest.</summary>
		[Theory]
		[InlineData(1, 3, true)]
		[InlineData(3, 3, true)]
		[InlineData(0, 3, false)]
		[InlineData(4, 3, false)]
		public void CanTake_OnlyWhatIsInTheChest(int quantity, int available, bool expected)
		{
			Assert.Equal(expected, LootCards.CanTake(quantity, available));
		}

		///	<summary>Checks that CarriedName never tells what an unidentified item is.</summary>
		[Fact]
		public void CarriedName_NeverTellsWhatAnUnidentifiedItemIs()
		{
			Assert.Equal(TrueName, LootCards.CarriedName(Wand(true), "Unknown item"));
			Assert.Equal("Charred stick", LootCards.CarriedName(Wand(false), "Unknown item"));
			Assert.Equal("A red stone", LootCards.CarriedName(Gem(false), "Unknown item"));
			Assert.Equal("Unknown item", LootCards.CarriedName(Gem(false, look: ""), "Unknown item"));
			Assert.Equal(100, LootCards.CarriedName(Gem(false, look: new string('x', 500)), "Unknown item").Length);
		}
	}
}
