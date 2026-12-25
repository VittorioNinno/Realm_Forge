using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of height at the table: how a creature moves and how high it is.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Height", in the reader's language.</summary>
		public static string ToolHeight(LanguageCode lang) => T(lang, "Altezza", "Height");

		///	<summary>The name of each token movement, in the reader's language.</summary>
		public static string MovementName(TokenMovement movement, LanguageCode lang) => movement switch
		{
			TokenMovement.Fly => T(lang, "Vola", "Fly"),
			TokenMovement.Climb => T(lang, "Scala", "Climb"),
			TokenMovement.Swim => T(lang, "Nuota", "Swim"),
			TokenMovement.Burrow => T(lang, "Scava", "Burrow"),
			_ => T(lang, "Cammina", "Walk")
		};

		///	<summary>
		///	The hint of a kind of movement: its speed, or that changing height costs double without it, in the
		///	reader's language.
		///	</summary>
		public static string MovementHint(TokenMovement movement, int speed, bool hard, LanguageCode lang) => hard
			? T(lang, "Senza la velocità adatta: ogni metro costa il doppio del movimento.", "Without the matching speed: every foot costs double movement.")
			: speed > 0 && movement != TokenMovement.Walk
				? T(lang, $"Velocità: {FormatSpeed(speed, lang)}", $"Speed: {FormatSpeed(speed, lang)}")
				: MovementName(movement, lang);

		///	<summary>The text of each value of feet, in the reader's language.</summary>
		public static string HeightText(int feet, LanguageCode lang) => feet switch
		{
			0 => T(lang, "a terra", "on the ground"),
			> 0 => T(lang, $"{FormatSpeed(feet, lang)} di altezza", $"{FormatSpeed(feet, lang)} up"),
			_ => T(lang, $"{FormatSpeed(-feet, lang)} sotto", $"{FormatSpeed(-feet, lang)} below")
		};

		///	<summary>
		///	The text "+{feet}" when feet &gt; 0, else "−{FormatSpeed}", with feet, in the reader's language.
		///	</summary>
		public static string HeightShort(int feet, LanguageCode lang) => feet > 0 ? $"+{FormatSpeed(feet, lang)}" : $"−{FormatSpeed(-feet, lang)}";

		///	<summary>The text "To the ground", in the reader's language.</summary>
		public static string HeightGround(LanguageCode lang) => T(lang, "A terra", "To the ground");

		///	<summary>
		///	The hint "Rising or sinking spends movement on its turn; reach and range count the…", with highGround, in
		///	the reader's language.
		///	</summary>
		public static string HeightHint(bool highGround, LanguageCode lang) => T(lang,
			$"Salire o scendere consuma movimento nel proprio turno; portata e gittata contano l'altezza.{(highGround ? " Su questa mappa chi è almeno 3 m più in alto del bersaglio attacca con vantaggio." : null)}",
			$"Rising or sinking spends movement on its turn; reach and range count the height.{(highGround ? " On this map an attacker at least 10 ft above the target has advantage." : null)}");

		///	<summary>
		///	The text "High ground on: attacking from at least 10 ft higher gives advantage…" when on, else "Turn on
		///	the high ground: advantage when attacking from at least 10 ft higher…", with on, in the reader's
		///	language.
		///	</summary>
		public static string VttHighGround(bool on, LanguageCode lang) => on
			? T(lang, "Posizione sopraelevata attiva: chi attacca da almeno 3 m più in alto ha vantaggio (regola opzionale)", "High ground on: attacking from at least 10 ft higher gives advantage (optional rule)")
			: T(lang, "Attiva la posizione sopraelevata: vantaggio a chi attacca da almeno 3 m più in alto (regola opzionale)", "Turn on the high ground: advantage when attacking from at least 10 ft higher (optional rule)");
	}
}
