using RealmForge.Shared.Campaigns;
using RealmForge.Shared.DTOs;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the quest log rules: the cleaning of the objectives, their storage as JSON and back, and the order of the
///	statuses.
///	</summary>
public class QuestRulesTests
{
	///	<summary>Checks that empty objectives are dropped, long ones cut and at most twelve kept.</summary>
	[Fact]
	public void The_objectives_are_cleaned()
	{
		var many = Enumerable.Range(1, 20).Select(i => new QuestObjectiveDto($"Step {i}", i % 2 == 0)).ToList();
		many.Insert(0, new QuestObjectiveDto("   ", false));
		many.Insert(1, new QuestObjectiveDto(new string('x', 400), true));
		var clean = QuestRules.Clean(many);
		Assert.Equal(QuestRules.MaxObjectives, clean.Count);
		Assert.Equal(QuestRules.MaxObjective, clean[0].Text.Length);
		Assert.True(clean[0].Done);
		Assert.Equal("Step 1", clean[1].Text);
		Assert.Empty(QuestRules.Clean(null));
	}

	///	<summary>Checks that the objectives come back as they were stored, and that a broken text reads as none.</summary>
	[Fact]
	public void The_objectives_are_stored_and_read_back()
	{
		var objectives = new List<QuestObjectiveDto> { new("Trova il faro", true), new("Riaccendi la lanterna", false) };
		var read = QuestRules.Read(QuestRules.Write(objectives));
		Assert.Equal(objectives, read);
		Assert.Empty(QuestRules.Read("not json"));
		Assert.Empty(QuestRules.Read(null));
	}

	///	<summary>Checks that the quests under way come first and the closed ones last.</summary>
	[Fact]
	public void The_statuses_are_ordered()
	{
		var order = new[] { QuestStatus.Failed, QuestStatus.Rumor, QuestStatus.Completed, QuestStatus.Active }.OrderBy(QuestRules.Rank);
		Assert.Equal(new[] { QuestStatus.Active, QuestStatus.Rumor, QuestStatus.Completed, QuestStatus.Failed }, order);
		Assert.True(QuestRules.IsClosed(QuestStatus.Failed));
		Assert.False(QuestRules.IsClosed(QuestStatus.Rumor));
	}
}
