using System.Text;
using RealmForge.Api.Characters.Import;
using RealmForge.Shared.Characters.Import;
using RealmForge.Shared.Enums;

namespace RealmForge.Tests;

///	<summary>
///	The import of a character from the PDF of D&amp;D Beyond: the form fields read from the widgets (literal and UTF-16
///	strings, references), the sheet read from them, the names turned into the keys of the Base content.
///	</summary>
public class CharacterImportTests
{
	private static byte[] Pdf(params string[] objects)
	{
		var text = new StringBuilder("%PDF-1.7\n");
		for (var i = 0; i < objects.Length; i++)
		{
			text.Append($"{i + 1} 0 obj\n{objects[i]}\nendobj\n");
		}
		text.Append("trailer\n<< /Root 1 0 R >>\n%%EOF\n");
		return Encoding.Latin1.GetBytes(text.ToString());
	}

	private static string Hex(string text) => "<FEFF" + Convert.ToHexString(Encoding.BigEndianUnicode.GetBytes(text)) + ">";

	///	<summary>Checks that form fields are read from the widgets.</summary>
	[Fact]
	public void Form_fields_are_read_from_the_widgets()
	{
		var pdf = Pdf(
			"<< /Type /Catalog >>",
			"<< /Type /Annot /Subtype /Widget /FT /Tx /T(CharacterName) /V(Pip \\(the bold\\)) >>",
			$"<< /Subtype/Widget /FT/Tx /T(CLASS  LEVEL) /V{Hex("Rogue 3 / Fighter 1")} >>",
			"<< /Subtype /Widget /T (Stealth ) /TU(tooltip) /V 5 0 R >>",
			"(+7)",
			"<< /Subtype /Widget /T(Empty) >>");
		var fields = PdfFormFields.Read(pdf);

		Assert.Equal("Pip (the bold)", fields["CharacterName"]);
		Assert.Equal("Rogue 3 / Fighter 1", fields["CLASS  LEVEL"]);
		Assert.Equal("+7", fields["Stealth"]);
		Assert.False(fields.ContainsKey("Empty"));
	}

	///	<summary>Checks that a sheet is read from its fields.</summary>
	[Fact]
	public void A_sheet_is_read_from_its_fields()
	{
		var fields = new Dictionary<string, string>
		{
			["CharacterName"] = "Aeren",
			["CLASS  LEVEL"] = "Fighter 2 / Wizard 1",
			["RACE"] = "Elf",
			["BACKGROUND"] = "Sage",
			["STR"] = "8", ["DEX"] = "14", ["CON"] = "13", ["INT"] = "17", ["WIS"] = "13", ["CHA"] = "10",
			["ArcanaProf"] = "E", ["HistoryProf"] = "P", ["SleightOfHandProf"] = "P",
			["ProficienciesLang"] = "=== TOOLS === \nCalligrapher's Supplies \n\n=== LANGUAGES === \nCommon, Common Sign Language, Elvish",
			["FeaturesTraits1"] = "=== WIZARD FEATURES === \n\n* Evocation Savant • PHB-2024 169 \n\n=== FEATS === \n\n* Magic Initiate (Wizard) • PHB-2024 201 \n   | Intelligence • \n",
			["spellName0"] = "Detect Magic [R]", ["spellSource0"] = "Wizard",
			["Eq Name0"] = "Dagger", ["Eq Qty0"] = "2",
			["GP"] = "164",
			["TempHP"] = "--"
		};
		Assert.True(DdbSheet.Looks(fields));
		var sheet = DdbSheet.Read(fields);

		Assert.Equal(new[] { ("Fighter", 2), ("Wizard", 1) }, sheet.Classes);
		Assert.Equal(RulesetVersion.Dnd5e_2024, sheet.Ruleset);
		Assert.Equal(new int?[] { 8, 14, 13, 17, 13, 10 }, sheet.Scores);
		Assert.Equal(new[] { Skill.Arcana, Skill.History, Skill.SleightOfHand }, sheet.Proficient);
		Assert.Equal(new[] { Skill.Arcana }, sheet.Expertise);
		Assert.Equal(new[] { "Common", "Common Sign Language", "Elvish" }, sheet.Languages);
		Assert.Contains("Evocation Savant", sheet.Features);
		Assert.Equal(new[] { "Magic Initiate (Wizard)" }, sheet.Feats);
		Assert.Contains("Intelligence", sheet.Choices);
		Assert.Equal(("Detect Magic", "Wizard"), sheet.Spells.Single());
		Assert.Equal(("Dagger", 2), sheet.Equipment.Single());
		Assert.Equal(164, sheet.Coins[3]);
	}

	///	<summary>Checks that names become the keys of the Base content.</summary>
	[Theory]
	[InlineData("Hunter's Mark", "hunters-mark")]
	[InlineData("Thieves’ Cant", "thieves-cant")]
	[InlineData("Protection from Evil and Good", "protection-from-evil-and-good")]
	[InlineData("High Elf", "high-elf")]
	[InlineData("Magic Initiate (Wizard)", "magic-initiate-wizard")]
	public void Names_become_the_keys_of_the_Base_content(string name, string key) => Assert.Equal(key, DdbImporter.KeyOf(name));
}
