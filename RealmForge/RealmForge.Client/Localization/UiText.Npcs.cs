using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the NPC registry and of the NPC dossier.
	///	</summary>
	public static partial class UiText
	{
		//	Menu, dashboard and search use the short name; the page is the registry
		public static string NpcsTitle(LanguageCode lang) => T(lang, "PNG", "NPCs");

		///	<summary>The text "NPC registry", in the reader's language.</summary>
		public static string NpcsRegistry(LanguageCode lang) => T(lang, "Registro dei PNG", "NPC registry");

		///	<summary>
		///	The subtitle "The faces of your campaigns and the community's creations, built on the…", in the reader's
		///	language.
		///	</summary>
		public static string NpcsSubtitle(LanguageCode lang) => T(lang,
			"I volti delle tue campagne e le creazioni della community, costruiti sugli statblock dei mostri",
			"The faces of your campaigns and the community's creations, built on the monster statblocks");

		///	<summary>The text "Improvise NPC", in the reader's language.</summary>
		public static string NpcImprovise(LanguageCode lang) => T(lang, "Improvvisa PNG", "Improvise NPC");

		///	<summary>
		///	The hint "Random name, trade, attitude and hook on a fitting statblock: to improvise…", in the reader's
		///	language.
		///	</summary>
		public static string NpcImproviseHint(LanguageCode lang) => T(lang,
			"Nome, mestiere, atteggiamento e spunto casuali su uno statblock adatto: per improvvisare al tavolo",
			"Random name, trade, attitude and hook on a fitting statblock: to improvise at the table");

		///	<summary>The text "Instant NPC", in the reader's language.</summary>
		public static string NpcInstant(LanguageCode lang) => T(lang, "PNG istantaneo", "Instant NPC");

		///	<summary>
		///	The hint "A random NPC saved straight into your cast, ready for the table", in the reader's language.
		///	</summary>
		public static string NpcInstantHint(LanguageCode lang) => T(lang,
			"Un PNG casuale salvato subito nel tuo cast, pronto da usare al tavolo",
			"A random NPC saved straight into your cast, ready for the table");

		///	<summary>The text "+ Forge an NPC", in the reader's language.</summary>
		public static string NpcForge(LanguageCode lang) => T(lang, "+ Forgia un PNG", "+ Forge an NPC");

		///	<summary>The loading message "Loading NPCs...", in the reader's language.</summary>
		public static string LoadingNpcs(LanguageCode lang) => T(lang, "Caricamento PNG...", "Loading NPCs...");

		///	<summary>The text "No NPCs match the filters.", in the reader's language.</summary>
		public static string NoNpcsFound(LanguageCode lang) => T(lang, "Nessun PNG corrisponde ai filtri.", "No NPCs match the filters.");

		//	Libraries
		public static string NpcLibraryAll(LanguageCode lang) => T(lang, "Tutti", "All");

		///	<summary>The text "My cast", in the reader's language.</summary>
		public static string NpcLibraryMine(LanguageCode lang) => T(lang, "Il mio cast", "My cast");

		///	<summary>The text "Community", in the reader's language.</summary>
		public static string NpcLibraryCommunity(LanguageCode lang) => T(lang, "Community", "Community");

		//	Filters
		public static string PlaceholderSearchNpcs(LanguageCode lang) => T(lang, "Cerca per nome, mestiere, luogo o campagna...", "Search by name, trade, place or campaign...");

		///	<summary>The text "All campaigns", in the reader's language.</summary>
		public static string NpcCampaignAll(LanguageCode lang) => T(lang, "Tutte le campagne", "All campaigns");

		///	<summary>The text "Not assigned", in the reader's language.</summary>
		public static string NpcCampaignNone(LanguageCode lang) => T(lang, "Non assegnati", "Not assigned");

		///	<summary>The text "Any CR", in the reader's language.</summary>
		public static string NpcChallengeAny(LanguageCode lang) => T(lang, "Qualsiasi GS", "Any CR");

		///	<summary>The text of each value of band, in the reader's language.</summary>
		public static string NpcChallengeBand(int band, LanguageCode lang) => band switch
		{
			0 => T(lang, "Non combattenti (GS 0)", "Noncombatants (CR 0)"),
			1 => T(lang, "Basso (GS 1/8 – 1)", "Low (CR 1/8 – 1)"),
			2 => T(lang, "Medio (GS 2 – 4)", "Medium (CR 2 – 4)"),
			_ => T(lang, "Alto (GS 5+)", "High (CR 5+)")
		};

		///	<summary>The label "Function:", in the reader's language.</summary>
		public static string NpcFunctionLabel(LanguageCode lang) => T(lang, "Funzione:", "Function:");

		///	<summary>The text "All roles", in the reader's language.</summary>
		public static string NpcFunctionAll(LanguageCode lang) => T(lang, "Tutti i ruoli", "All roles");

		///	<summary>The text of each npc archetype, in the reader's language.</summary>
		public static string FormatNpcArchetype(NpcArchetype archetype, LanguageCode lang) => archetype switch
		{
			NpcArchetype.Ally => T(lang, "Alleati e gregari", "Allies and followers"),
			NpcArchetype.Merchant => T(lang, "Mercanti, locandieri e artigiani", "Merchants, innkeepers and craftsfolk"),
			NpcArchetype.Contact => T(lang, "Informatori, nobili e contatti", "Informants, nobles and contacts"),
			NpcArchetype.Threat => T(lang, "Guardie, rivali e sicari", "Guards, rivals and assassins"),
			_ => archetype.ToString()
		};

		///	<summary>The text of each npc attitude, in the reader's language.</summary>
		public static string FormatNpcAttitude(NpcAttitude attitude, LanguageCode lang) => attitude switch
		{
			NpcAttitude.Hostile => T(lang, "Ostile", "Hostile"),
			NpcAttitude.Indifferent => T(lang, "Indifferente", "Indifferent"),
			NpcAttitude.Friendly => T(lang, "Amichevole", "Friendly"),
			_ => attitude.ToString()
		};

		///	<summary>How many NPCs are shown and of which edition, in the reader's language.</summary>
		public static string NpcStatus(int count, RulesetVersion? edition, LanguageCode lang)
		{
			var shown = lang == LanguageCode.It ? (count == 1 ? "Mostrato 1 PNG" : $"Mostrati {count} PNG") : (count == 1 ? "1 NPC shown" : $"{count} NPCs shown");
			return edition is { } e ? $"{shown} • {T(lang, "Edizione", "Edition")} {FormatRuleset(e, lang)}" : shown;
		}

		//	Cards
		public static string NpcBadgeMine(LanguageCode lang) => T(lang, "Mio PNG", "My NPC");

		///	<summary>The text "Community", in the reader's language.</summary>
		public static string NpcBadgeShared(LanguageCode lang) => T(lang, "Community", "Community");

		///	<summary>The text "Any species", in the reader's language.</summary>
		public static string NpcAnyAncestry(LanguageCode lang) => T(lang, "Qualsiasi specie", "Any species");

		///	<summary>The text "At the table:", in the reader's language.</summary>
		public static string NpcCue(LanguageCode lang) => T(lang, "Spunto al tavolo:", "At the table:");

		///	<summary>
		///	The text "No hook yet: open it and write how it talks and what it wants.", in the reader's language.
		///	</summary>
		public static string NpcNoCue(LanguageCode lang) => T(lang, "Nessuno spunto: aprilo e scrivi come parla e cosa vuole.", "No hook yet: open it and write how it talks and what it wants.");

		///	<summary>The text "Campaign:", in the reader's language.</summary>
		public static string NpcCampaign(LanguageCode lang) => T(lang, "Campagna:", "Campaign:");

		///	<summary>The text "Statblock:", in the reader's language.</summary>
		public static string NpcBasedOn(LanguageCode lang) => T(lang, "Statblock:", "Statblock:");

		///	<summary>The text "Open dossier", in the reader's language.</summary>
		public static string NpcOpenDossier(LanguageCode lang) => T(lang, "Apri dossier", "Open dossier");

		///	<summary>The text "+ Add to my cast", in the reader's language.</summary>
		public static string NpcAddToCast(LanguageCode lang) => T(lang, "+ Aggiungi al mio cast", "+ Add to my cast");

		//	Empty cast
		public static string NpcEmptyKicker(LanguageCode lang) => T(lang, "Il tuo cast è ancora vuoto", "Your cast is still empty");

		///	<summary>The title "Give a face to the people of your world", in the reader's language.</summary>
		public static string NpcEmptyTitle(LanguageCode lang) => T(lang, "Dai un volto agli abitanti del tuo mondo", "Give a face to the people of your world");

		///	<summary>
		///	The text "You have not saved any NPC yet. Forge one with secrets, bonds and statblock,…", in the reader's
		///	language.
		///	</summary>
		public static string NpcEmptyText(LanguageCode lang) => T(lang,
			"Non hai ancora salvato nessun PNG. Forgiane uno con segreti, legami e statblock, oppure parti da uno statblock dei mostri qui a fianco: gli dai un nome e lo assegni alla tua campagna. Da ogni mostro puoi anche creare un PNG.",
			"You have not saved any NPC yet. Forge one with secrets, bonds and statblock, or start from one of the monster statblocks next to this: give it a name and assign it to your campaign. You can also make an NPC from any monster.");

		///	<summary>The text "+ Forge your first NPC", in the reader's language.</summary>
		public static string NpcEmptyNew(LanguageCode lang) => T(lang, "+ Forgia il tuo primo PNG", "+ Forge your first NPC");

		///	<summary>The text "Generate a random NPC", in the reader's language.</summary>
		public static string NpcEmptyRandom(LanguageCode lang) => T(lang, "Genera un PNG casuale", "Generate a random NPC");

		///	<summary>The label "Or create one in 5 seconds from a statblock:", in the reader's language.</summary>
		public static string NpcQuickLabel(LanguageCode lang) => T(lang, "Oppure crea in 5 secondi partendo da uno statblock:", "Or create one in 5 seconds from a statblock:");

		///	<summary>The text "Name it and save →", in the reader's language.</summary>
		public static string NpcStarterClone(LanguageCode lang) => T(lang, "Dai un nome e salva →", "Name it and save →");

		///	<summary>The name of each value of key, in the reader's language.</summary>
		public static string NpcStarterName(string key, LanguageCode lang) => key switch
		{
			"commoner" => T(lang, "Locandiere / Mercante (Popolano)", "Innkeeper / Merchant (Commoner)"),
			"veteran" => T(lang, "Capitano della guardia (Veterano)", "Captain of the guard (Veteran)"),
			_ => T(lang, "Informatore / Spia della gilda (Spia)", "Informant / Guild spy (Spy)")
		};

		///	<summary>The text of each value of key, in the reader's language.</summary>
		public static string NpcStarterUse(string key, LanguageCode lang) => key switch
		{
			"commoner" => T(lang, "Ideale per negozi, taverne e contatti cittadini", "Good for shops, taverns and town contacts"),
			"veteran" => T(lang, "Ideale per alleati militari, scorte o rivali d'onore", "Good for military allies, escorts or honourable rivals"),
			_ => T(lang, "Ideale per intrighi, mercato nero e missioni furtive", "Good for intrigue, black markets and stealthy missions")
		};

		///	<summary>The text "Make NPC", in the reader's language.</summary>
		public static string NpcFromMonster(LanguageCode lang) => T(lang, "Crea PNG", "Make NPC");

		///	<summary>
		///	The hint "An NPC of yours with this statblock: name, portrait, role and secrets", in the reader's
		///	language.
		///	</summary>
		public static string NpcFromMonsterHint(LanguageCode lang) => T(lang, "Un PNG tuo con questo statblock: nome, ritratto, ruolo e segreti", "An NPC of yours with this statblock: name, portrait, role and secrets");

		//	Editor: the NPC part
		public static string NpcPortrait(LanguageCode lang) => T(lang, "Ritratto", "Portrait");

		///	<summary>The text "Choose image", in the reader's language.</summary>
		public static string NpcPortraitPick(LanguageCode lang) => T(lang, "Scegli immagine", "Choose image");

		///	<summary>The text "Function at the table", in the reader's language.</summary>
		public static string NpcFunction(LanguageCode lang) => T(lang, "Funzione al tavolo", "Function at the table");

		///	<summary>The label "Attitude", in the reader's language.</summary>
		public static string NpcAttitudeLabel(LanguageCode lang) => T(lang, "Atteggiamento", "Attitude");

		///	<summary>The text "Trade / role", in the reader's language.</summary>
		public static string NpcRole(LanguageCode lang) => T(lang, "Mestiere / ruolo", "Trade / role");

		///	<summary>The hint "E.g. Innkeeper, Informant", in the reader's language.</summary>
		public static string NpcRoleHint(LanguageCode lang) => T(lang, "Es. Locandiere, Informatore", "E.g. Innkeeper, Informant");

		///	<summary>The text "Species / ancestry", in the reader's language.</summary>
		public static string NpcAncestry(LanguageCode lang) => T(lang, "Specie / origine", "Species / ancestry");

		///	<summary>The hint "E.g. Half-elf, Hill dwarf", in the reader's language.</summary>
		public static string NpcAncestryHint(LanguageCode lang) => T(lang, "Es. Mezzelfo, Nano delle colline", "E.g. Half-elf, Hill dwarf");

		///	<summary>The text "Place", in the reader's language.</summary>
		public static string NpcLocation(LanguageCode lang) => T(lang, "Luogo", "Place");

		///	<summary>The hint "E.g. The Stag Inn", in the reader's language.</summary>
		public static string NpcLocationHint(LanguageCode lang) => T(lang, "Es. Locanda del Cervo", "E.g. The Stag Inn");

		///	<summary>The text "Voice, tone and mannerisms (the table hook)", in the reader's language.</summary>
		public static string NpcPersonality(LanguageCode lang) => T(lang, "Voce, tono e manierismi (lo spunto al tavolo)", "Voice, tone and mannerisms (the table hook)");

		///	<summary>The text "Secrets (only you see them)", in the reader's language.</summary>
		public static string NpcSecrets(LanguageCode lang) => T(lang, "Segreti (visibili solo a te)", "Secrets (only you see them)");

		///	<summary>The title "Add to my cast", in the reader's language.</summary>
		public static string NpcCloneTitle(LanguageCode lang) => T(lang, "Aggiungi al mio cast", "Add to my cast");

		///	<summary>
		///	The hint "Based on “{original}”: change name, portrait and secrets, the statblock…", with original, in
		///	the reader's language.
		///	</summary>
		public static string NpcCloneHint(string original, LanguageCode lang) => T(lang,
			$"Basato su «{original}»: cambia nome, ritratto e segreti, lo statblock resta modificabile.",
			$"Based on “{original}”: change name, portrait and secrets, the statblock stays editable.");

		///	<summary>
		///	The warning "Delete “{name}”? You can restore it from the bin for 3 days.", with name, in the reader's
		///	language.
		///	</summary>
		public static string NpcDeleteWarning(string name, LanguageCode lang) =>
			T(lang, $"Eliminare «{name}»? Potrai recuperarlo dal cestino per 3 giorni.", $"Delete “{name}”? You can restore it from the bin for 3 days.");

		///	<summary>The text "Combat tactics", in the reader's language.</summary>
		public static string NpcTactics(LanguageCode lang) => T(lang, "Tattica in combattimento", "Combat tactics");

		///	<summary>The text "Pockets, coins and key items", in the reader's language.</summary>
		public static string NpcGear(LanguageCode lang) => T(lang, "Tasche, monete e oggetti chiave", "Pockets, coins and key items");

		///	<summary>The text "Faction / group", in the reader's language.</summary>
		public static string NpcFaction(LanguageCode lang) => T(lang, "Fazione / gruppo", "Faction / group");

		///	<summary>The text "Visible equipment", in the reader's language.</summary>
		public static string NpcEquipment(LanguageCode lang) => T(lang, "Equipaggiamento visibile", "Visible equipment");

		///	<summary>The text "Coins", in the reader's language.</summary>
		public static string NpcCoins(LanguageCode lang) => T(lang, "Monete", "Coins");

		///	<summary>The text "Appearance and first impression", in the reader's language.</summary>
		public static string NpcAppearance(LanguageCode lang) => T(lang, "Aspetto e prima impressione", "Appearance and first impression");

		///	<summary>The text "How to gain advantage", in the reader's language.</summary>
		public static string NpcLeverage(LanguageCode lang) => T(lang, "Come ottenere vantaggio", "How to gain advantage");

		///	<summary>The text "What it wants (goal)", in the reader's language.</summary>
		public static string NpcGoal(LanguageCode lang) => T(lang, "Cosa vuole ottenere (obiettivo)", "What it wants (goal)");

		///	<summary>The text "Reaction to threats or failure", in the reader's language.</summary>
		public static string NpcReaction(LanguageCode lang) => T(lang, "Reazione a minacce o fallimento", "Reaction to threats or failure");

		///	<summary>The text "Social DC", in the reader's language.</summary>
		public static string NpcSocialDc(LanguageCode lang) => T(lang, "CD sociale", "Social DC");

		//	Sheet
		public static string NpcBack(LanguageCode lang) => T(lang, "← Registro PNG", "← NPC registry");

		///	<summary>The text "Campaign", in the reader's language.</summary>
		public static string NpcCampaignButton(LanguageCode lang) => T(lang, "Campagna", "Campaign");

		///	<summary>The hint "Share the NPC with one of your campaigns", in the reader's language.</summary>
		public static string NpcCampaignShareHint(LanguageCode lang) => T(lang, "Condividi il PNG con una tua campagna", "Share the NPC with one of your campaigns");

		///	<summary>The text "You are not in any campaign yet.", in the reader's language.</summary>
		public static string NpcCampaignNoCampaigns(LanguageCode lang) => T(lang, "Non partecipi ancora a nessuna campagna.", "You are not in any campaign yet.");

		///	<summary>The text "Shared", in the reader's language.</summary>
		public static string NpcCampaignShared(LanguageCode lang) => T(lang, "Condiviso", "Shared");

		///	<summary>The error "It could not be shared with the campaign.", in the reader's language.</summary>
		public static string NpcCampaignShareError(LanguageCode lang) => T(lang, "Non è stato possibile condividerlo con la campagna.", "It could not be shared with the campaign.");

		///	<summary>The text "Clone", in the reader's language.</summary>
		public static string NpcCloneShort(LanguageCode lang) => T(lang, "Clona", "Clone");

		///	<summary>The text "Attitude: {attitude}", with attitude, in the reader's language.</summary>
		public static string NpcAttitudeIs(NpcAttitude attitude, LanguageCode lang) => T(lang, $"Atteggiamento: {FormatNpcAttitude(attitude, lang)}", $"Attitude: {FormatNpcAttitude(attitude, lang)}");

		///	<summary>The text "CR {challenge} ({xp} XP)", with challenge and xp, in the reader's language.</summary>
		public static string NpcChallengePill(string challenge, int xp, LanguageCode lang) => T(lang, $"GS {challenge} ({xp:N0} PE)", $"CR {challenge} ({xp:N0} XP)");

		///	<summary>The text "Campaign:", in the reader's language.</summary>
		public static string NpcCampaignChip(LanguageCode lang) => T(lang, "Campagna:", "Campaign:");

		///	<summary>The text "Alignment", in the reader's language.</summary>
		public static string NpcMetaAlignment(LanguageCode lang) => T(lang, "Allineamento", "Alignment");

		///	<summary>The text "Size and type", in the reader's language.</summary>
		public static string NpcMetaSizeType(LanguageCode lang) => T(lang, "Taglia e tipo", "Size and type");

		///	<summary>The text "Edition", in the reader's language.</summary>
		public static string NpcMetaEdition(LanguageCode lang) => T(lang, "Edizione", "Edition");

		///	<summary>The text "Usual place", in the reader's language.</summary>
		public static string NpcMetaPlace(LanguageCode lang) => T(lang, "Luogo abituale", "Usual place");

		///	<summary>The text "Key traits and perception", in the reader's language.</summary>
		public static string NpcKeyTraits(LanguageCode lang) => T(lang, "Tratti chiave e percezione", "Key traits and perception");

		///	<summary>The text "Passive Perception {value}", with value, in the reader's language.</summary>
		public static string NpcPassivePerception(int value, LanguageCode lang) => T(lang, $"Percezione passiva {value}", $"Passive Perception {value}");

		///	<summary>The text "Languages spoken", in the reader's language.</summary>
		public static string NpcLanguagesSpoken(LanguageCode lang) => T(lang, "Lingue parlate", "Languages spoken");

		///	<summary>The text "Main skills", in the reader's language.</summary>
		public static string NpcMainSkills(LanguageCode lang) => T(lang, "Abilità principali", "Main skills");

		///	<summary>The text "Dossier and roleplay", in the reader's language.</summary>
		public static string NpcTabDossier(LanguageCode lang) => T(lang, "Dossier e interpretazione", "Dossier and roleplay");

		///	<summary>The text "Statblock and combat", in the reader's language.</summary>
		public static string NpcTabCombat(LanguageCode lang) => T(lang, "Statblock e combattimento", "Statblock and combat");

		///	<summary>
		///	The text "AC {ac} • HP {hp} • CR {challenge}", with ac, hp and challenge, in the reader's language.
		///	</summary>
		public static string NpcTabSummary(int ac, int hp, string challenge, LanguageCode lang) => T(lang, $"CA {ac} • PF {hp} • GS {challenge}", $"AC {ac} • HP {hp} • CR {challenge}");

		///	<summary>The text "Voice, tone and mannerisms", in the reader's language.</summary>
		public static string NpcVoice(LanguageCode lang) => T(lang, "Voce, tono e manierismi", "Voice, tone and mannerisms");

		///	<summary>The title "Social interaction and influence checks", in the reader's language.</summary>
		public static string NpcSocialTitle(LanguageCode lang) => T(lang, "Interazione sociale e prove di influenza", "Social interaction and influence checks");

		///	<summary>
		///	The text "Base DC: {dc} (Insight / Persuasion / Intimidation)", with dc, in the reader's language.
		///	</summary>
		public static string NpcSocialDcPill(int dc, LanguageCode lang) => T(lang, $"CD base: {dc} (Intuizione / Persuasione / Intimidire)", $"Base DC: {dc} (Insight / Persuasion / Intimidation)");

		///	<summary>The title "Secret and plot hooks (DM only)", in the reader's language.</summary>
		public static string NpcSecretsTitle(LanguageCode lang) => T(lang, "Segreto e agganci di trama (solo DM)", "Secret and plot hooks (DM only)");

		///	<summary>
		///	The text "The dossier is empty: with Edit add appearance, voice, goals, secrets and…", in the reader's
		///	language.
		///	</summary>
		public static string NpcEmptyDossier(LanguageCode lang) => T(lang,
			"Il dossier è vuoto: con Modifica aggiungi aspetto, voce, obiettivi, segreti e tasche.",
			"The dossier is empty: with Edit add appearance, voice, goals, secrets and pockets.");

		///	<summary>
		///	The text "Its author has not written the dossier yet: clone it to write your own.", in the reader's
		///	language.
		///	</summary>
		public static string NpcEmptyDossierOther(LanguageCode lang) => T(lang,
			"Chi l'ha creato non ha ancora scritto il dossier: clonalo per scriverne uno tuo.",
			"Its author has not written the dossier yet: clone it to write your own.");

		///	<summary>The text "AC", in the reader's language.</summary>
		public static string NpcCombatAc(LanguageCode lang) => T(lang, "CA", "AC");

		///	<summary>The text "Initiative", in the reader's language.</summary>
		public static string NpcVitalInitiative(LanguageCode lang) => T(lang, "Iniziativa", "Initiative");

		///	<summary>The text "Speed", in the reader's language.</summary>
		public static string NpcVitalSpeed(LanguageCode lang) => T(lang, "Velocità", "Speed");

		///	<summary>The text "Proficiency", in the reader's language.</summary>
		public static string NpcVitalProficiency(LanguageCode lang) => T(lang, "Competenza", "Proficiency");

		///	<summary>The text "Passive Perc.", in the reader's language.</summary>
		public static string NpcVitalPassive(LanguageCode lang) => T(lang, "Percezione pass.", "Passive Perc.");

		///	<summary>
		///	The text "Hit points" when string.IsNullOrWhiteSpace(dice), else "Hit points ({dice})", with dice, in the
		///	reader's language.
		///	</summary>
		public static string NpcHp(string dice, LanguageCode lang) => string.IsNullOrWhiteSpace(dice) ? T(lang, "Punti ferita", "Hit points") : T(lang, $"Punti ferita ({dice})", $"Hit points ({dice})");

		///	<summary>The hint "Counted for the table, not saved", in the reader's language.</summary>
		public static string NpcHpHint(LanguageCode lang) => T(lang, "Conteggio per il tavolo, non viene salvato", "Counted for the table, not saved");

		///	<summary>The text "Damage", in the reader's language.</summary>
		public static string NpcHpDamage(LanguageCode lang) => T(lang, "Danno", "Damage");

		///	<summary>The text "Heal", in the reader's language.</summary>
		public static string NpcHpHeal(LanguageCode lang) => T(lang, "Cura", "Heal");

		///	<summary>The text "Temp HP", in the reader's language.</summary>
		public static string NpcHpTemp(LanguageCode lang) => T(lang, "PF temp", "Temp HP");

		///	<summary>The text "Abilities and saving throws", in the reader's language.</summary>
		public static string NpcAbilitiesSaves(LanguageCode lang) => T(lang, "Caratteristiche e tiri salvezza", "Abilities and saving throws");

		///	<summary>The text "Save {bonus}", with bonus, in the reader's language.</summary>
		public static string NpcSave(string bonus, LanguageCode lang) => T(lang, $"TS {bonus}", $"Save {bonus}");

		///	<summary>The text "On its turn", in the reader's language.</summary>
		public static string NpcOnItsTurn(LanguageCode lang) => T(lang, "Nel suo turno", "On its turn");

		///	<summary>The text "Movement {speed}", with speed, in the reader's language.</summary>
		public static string NpcMovement(string speed, LanguageCode lang) => T(lang, $"Movimento {speed}", $"Movement {speed}");

		///	<summary>The text "Action", in the reader's language.</summary>
		public static string NpcAction(LanguageCode lang) => T(lang, "Azione", "Action");

		///	<summary>The text "Action (multiattack)", in the reader's language.</summary>
		public static string NpcActionMultiattack(LanguageCode lang) => T(lang, "Azione (multiattacco)", "Action (multiattack)");

		///	<summary>The text "Attack", in the reader's language.</summary>
		public static string NpcAttack(LanguageCode lang) => T(lang, "Attacco", "Attack");

		///	<summary>The text "Other actions", in the reader's language.</summary>
		public static string NpcOtherActions(LanguageCode lang) => T(lang, "Altre azioni", "Other actions");

		///	<summary>The text "Passive traits", in the reader's language.</summary>
		public static string NpcPassiveTraits(LanguageCode lang) => T(lang, "Tratti passivi", "Passive traits");

		///	<summary>The text "Bonus action", in the reader's language.</summary>
		public static string NpcBonusAction(LanguageCode lang) => T(lang, "Azione bonus", "Bonus action");

		///	<summary>The title "Reaction", in the reader's language.</summary>
		public static string NpcReactionTitle(LanguageCode lang) => T(lang, "Reazione", "Reaction");

		///	<summary>The message when it is not found "NPC not found.", in the reader's language.</summary>
		public static string NpcNotFound(LanguageCode lang) => T(lang, "PNG non trovato.", "NPC not found.");
	}
}
