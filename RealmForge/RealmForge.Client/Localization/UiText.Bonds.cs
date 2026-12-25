using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the map of the party's relationships.</summary>
	public static partial class UiText
	{
		public static string CampaignTabBonds(LanguageCode lang) => T(lang, "Legami", "Bonds");
		public static string BondsTitle(LanguageCode lang) => T(lang, "Mappa dei legami", "Map of bonds");
		public static string BondsHint(LanguageCode lang) => T(lang,
			"Chi è legato a chi: alleati, famiglia, debiti, rivali. Ogni giocatore lega i propri personaggi; il master tiene tutti i legami e può renderne segreti alcuni. Clicca una persona per vedere solo i suoi legami.",
			"Who is tied to whom: allies, family, debts, rivals. Each player ties their own characters; the master keeps every bond and can make some secret. Click a person to see their bonds only.");
		public static string BondsAdd(LanguageCode lang) => T(lang, "Nuovo legame", "New bond");
		public static string BondsEmpty(LanguageCode lang) => T(lang, "Nessun legame per ora: aggiungi il primo e la mappa prende forma.", "No bonds yet: add the first one and the map takes shape.");
		public static string BondsFrom(LanguageCode lang) => T(lang, "Chi", "Who");
		public static string BondsTo(LanguageCode lang) => T(lang, "Con chi", "With whom");
		public static string BondsPick(LanguageCode lang) => T(lang, "Scegli…", "Pick…");
		public static string BondsKindLabel(LanguageCode lang) => T(lang, "Legame", "Bond");
		public static string BondsNewNpc(LanguageCode lang) => T(lang, "Un PNG (scrivi il nome)", "An NPC (write the name)");
		public static string BondsNpcName(LanguageCode lang) => T(lang, "Nome del PNG", "NPC's name");
		public static string BondsNpcPlaceholder(LanguageCode lang) => T(lang, "es. Mastro Orsolo, il fabbro", "e.g. Master Orsolo, the smith");
		public static string BondsNote(LanguageCode lang) => T(lang, "Nota", "Note");
		public static string BondsNotePlaceholder(LanguageCode lang) => T(lang, "es. le deve la vita", "e.g. owes her his life");
		public static string BondsSecret(LanguageCode lang) => T(lang, "Segreto: lo vedono solo master e co-master", "Secret: only masters and co-masters see it");
		public static string BondsSecretShort(LanguageCode lang) => T(lang, "Segreto", "Secret");
		public static string BondsFaction(LanguageCode lang) => T(lang, "fazione", "faction");
		public static string BondsNpc(LanguageCode lang) => T(lang, "PNG", "NPC");
		public static string BondsInvalid(LanguageCode lang) => T(lang, "Scegli due persone diverse (e il nome del PNG).", "Pick two different people (and the NPC's name).");
		public static string BondKindName(BondKind kind, LanguageCode lang) => kind switch
		{
			BondKind.Ally => T(lang, "Alleato", "Ally"),
			BondKind.Friend => T(lang, "Amico", "Friend"),
			BondKind.Family => T(lang, "Famiglia", "Family"),
			BondKind.Love => T(lang, "Amore", "Love"),
			BondKind.Mentor => T(lang, "Mentore", "Mentor"),
			BondKind.Debt => T(lang, "Debito", "Debt"),
			BondKind.Rival => T(lang, "Rivale", "Rival"),
			BondKind.Enemy => T(lang, "Nemico", "Enemy"),
			_ => T(lang, "Altro", "Other")
		};
	}
}
