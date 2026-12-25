namespace RealmForge.Shared.Characters;

///	<summary>
///	How a character's species is written: the species first, and the subspecies (a lineage, a legacy, a heritage) after it
///	in brackets, since it adds traits but does not change what the character is. A subspecies that already names its
///	species ("Elfo alto") is written alone.
///	</summary>
public static class SpeciesLabel
{
	///	<summary>
	///	The name of a species with its subspecies, without repeating a word they share ("High Elf", not "Elf High
	///	Elf").
	///	</summary>
	public static string Of(string? species, string? subspecies)
	{
		var main = species?.Trim() ?? string.Empty;
		var sub = subspecies?.Trim() ?? string.Empty;
		if (sub.Length == 0)
		{
			return main;
		}
		if (main.Length == 0 || sub.Contains(main, StringComparison.OrdinalIgnoreCase))
		{
			return sub;
		}
		return $"{main} ({sub})";
	}
}
