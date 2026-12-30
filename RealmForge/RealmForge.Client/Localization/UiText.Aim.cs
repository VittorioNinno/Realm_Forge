using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the aiming on the table: distance, range, cover, and a second spell with concentration.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Distance {distance}", with distance, in the reader's language.</summary>
		public static string VttAimDistance(string distance, LanguageCode lang) => T(lang, $"Distanza {distance}", $"Distance {distance}");

		///	<summary>The text "out of reach", in the reader's language.</summary>
		public static string VttAimTagOut(LanguageCode lang) => T(lang, "fuori portata", "out of reach");

		///	<summary>The hint "too far for this attack", in the reader's language.</summary>
		public static string VttAimOutHint(LanguageCode lang) => T(lang, "troppo lontano per questo attacco", "too far for this attack");

		///	<summary>The text "Long range (Disadvantage)", in the reader's language.</summary>
		public static string VttAimLong(LanguageCode lang) => T(lang, "Gittata lunga (Svantaggio)", "Long range (Disadvantage)");

		///	<summary>The hint "long range: the roll has disadvantage", in the reader's language.</summary>
		public static string VttAimLongHint(LanguageCode lang) => T(lang, "gittata lunga: tiro con svantaggio", "long range: the roll has disadvantage");

		///	<summary>
		///	The text "Three-quarters cover (+5 AC)" when cover &gt;= 5, else "Half cover (+2 AC)", with cover, in the
		///	reader's language.
		///	</summary>
		public static string VttAimCover(int cover, LanguageCode lang) => cover >= 5
			? T(lang, "Tre quarti di copertura (+5 CA)", "Three-quarters cover (+5 AC)")
			: T(lang, "Mezza copertura (+2 CA)", "Half cover (+2 AC)");

		///	<summary>
		///	The hint "three-quarters cover: +5 to AC and Dexterity saves" when cover &gt;= 5, else "half cover: +2 to
		///	AC and Dexterity saves", with cover, in the reader's language.
		///	</summary>
		public static string VttAimCoverHint(int cover, LanguageCode lang) => cover >= 5
			? T(lang, "copertura tre quarti: +5 alla CA e ai TS di Destrezza", "three-quarters cover: +5 to AC and Dexterity saves")
			: T(lang, "mezza copertura: +2 alla CA e ai TS di Destrezza", "half cover: +2 to AC and Dexterity saves");

		///	<summary>The text "Total cover", in the reader's language.</summary>
		public static string VttAimCoverTotal(LanguageCode lang) => T(lang, "Copertura totale", "Total cover");

		///	<summary>
		///	The hint "behind a wall or a closed door: it cannot be targeted", in the reader's language.
		///	</summary>
		public static string VttAimCoverTotalHint(LanguageCode lang) => T(lang, "dietro un muro o una porta chiusa: non può essere bersagliato", "behind a wall or a closed door: it cannot be targeted");

		///	<summary>
		///	The text "{caster} already holds “{previous}”: casting this spell ends the…" when previous is { Length:
		///	&gt; 0 }, else "{caster} is already concentrating on a spell: casting this one ends the…", with caster
		///	and previous, in the reader's language.
		///	</summary>
		public static string VttConcentrationAsk(string caster, string? previous, LanguageCode lang) => previous is { Length: > 0 }
			? T(lang, $"{caster} mantiene già «{previous}»: lanciando questo incantesimo la concentrazione su quello termina (e con essa la sua aura e ciò che ha evocato).",
				$"{caster} already holds “{previous}”: casting this spell ends the concentration on it (and with it its aura and what it summoned).")
			: T(lang, $"{caster} sta già mantenendo la concentrazione su un incantesimo: lanciando questo, il precedente termina.",
				$"{caster} is already concentrating on a spell: casting this one ends the previous one.");

		///	<summary>The text "Cast anyway", in the reader's language.</summary>
		public static string VttConcentrationYes(LanguageCode lang) => T(lang, "Lancia comunque", "Cast anyway");
	}
}
