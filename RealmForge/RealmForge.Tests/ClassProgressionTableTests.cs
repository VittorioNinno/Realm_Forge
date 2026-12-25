using RealmForge.Shared.Characters;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the class progression tables: the features of a level are read from the table, its column found by full name.
///	</summary>
public class ClassProgressionTableTests
{
	private const string Table = "Intro.\n\n| Livello | Bonus di competenza | Privilegi | 1° |\n|---|---|---|---|\n| 1° | +2 | Nemico Prescelto, Esploratore Nato | — |\n| 2° | +2 | Stile di Combattimento, Incantesimi | 2 |\n| 9° | +4 | — | 4 |";

	///	<summary>Checks that the features of a class level are read from the table.</summary>
	[Fact]
	public void The_features_of_a_class_level_are_read_from_the_table()
	{
		Assert.Equal(new[] { "Stile di Combattimento", "Incantesimi" }, ClassProgressionTable.FeaturesAt(Table, 2));
		Assert.Empty(ClassProgressionTable.FeaturesAt(Table, 9));
		Assert.Empty(ClassProgressionTable.FeaturesAt(Table, 5));
		Assert.Empty(ClassProgressionTable.FeaturesAt(null, 1));
	}

	///	<summary>Checks that the class features column is found by its full name.</summary>
	[Theory]
	[InlineData("| Livello | Bonus di competenza | Privilegi di classe | Trucchetti |\n|---|---|---|---|\n| 1 | +2 | Incantesimi, Stregoneria Innata | 4 |")]
	[InlineData("| Level | Proficiency Bonus | Class Features | Cantrips |\n|---|---|---|---|\n| 1 | +2 | Incantesimi, Stregoneria Innata | 4 |")]
	public void The_class_features_column_is_found_by_its_full_name(string table)
	{
		Assert.Equal(new[] { "Incantesimi", "Stregoneria Innata" }, ClassProgressionTable.FeaturesAt(table, 1));
	}
}
