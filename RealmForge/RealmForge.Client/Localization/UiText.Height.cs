using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of height at the table: how a creature moves and how high it is.</summary>
	public static partial class UiText
	{
		public static string ToolHeight(LanguageCode lang) => T(lang, "Altezza", "Height");
		public static string MovementName(TokenMovement movement, LanguageCode lang) => movement switch
		{
			TokenMovement.Fly => T(lang, "Vola", "Fly"),
			TokenMovement.Climb => T(lang, "Scala", "Climb"),
			TokenMovement.Swim => T(lang, "Nuota", "Swim"),
			TokenMovement.Burrow => T(lang, "Scava", "Burrow"),
			_ => T(lang, "Cammina", "Walk")
		};
		public static string MovementHint(TokenMovement movement, int speed, bool hard, LanguageCode lang) => hard
			? T(lang, "Senza la velocità adatta: ogni metro costa il doppio del movimento.", "Without the matching speed: every foot costs double movement.")
			: speed > 0 && movement != TokenMovement.Walk
				? T(lang, $"Velocità: {FormatSpeed(speed, lang)}", $"Speed: {FormatSpeed(speed, lang)}")
				: MovementName(movement, lang);
		public static string HeightText(int feet, LanguageCode lang) => feet switch
		{
			0 => T(lang, "a terra", "on the ground"),
			> 0 => T(lang, $"{FormatSpeed(feet, lang)} di altezza", $"{FormatSpeed(feet, lang)} up"),
			_ => T(lang, $"{FormatSpeed(-feet, lang)} sotto", $"{FormatSpeed(-feet, lang)} below")
		};
		public static string HeightShort(int feet, LanguageCode lang) => feet > 0 ? $"+{FormatSpeed(feet, lang)}" : $"−{FormatSpeed(-feet, lang)}";
		public static string HeightGround(LanguageCode lang) => T(lang, "A terra", "To the ground");
		public static string HeightHint(bool highGround, LanguageCode lang) => T(lang,
			$"Salire o scendere consuma movimento nel proprio turno; portata e gittata contano l'altezza.{(highGround ? " Su questa mappa chi è almeno 3 m più in alto del bersaglio attacca con vantaggio." : null)}",
			$"Rising or sinking spends movement on its turn; reach and range count the height.{(highGround ? " On this map an attacker at least 10 ft above the target has advantage." : null)}");
		public static string VttHighGround(bool on, LanguageCode lang) => on
			? T(lang, "Posizione sopraelevata attiva: chi attacca da almeno 3 m più in alto ha vantaggio (regola opzionale)", "High ground on: attacking from at least 10 ft higher gives advantage (optional rule)")
			: T(lang, "Attiva la posizione sopraelevata: vantaggio a chi attacca da almeno 3 m più in alto (regola opzionale)", "Turn on the high ground: advantage when attacking from at least 10 ft higher (optional rule)");
	}
}
