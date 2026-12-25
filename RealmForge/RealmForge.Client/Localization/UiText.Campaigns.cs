using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the campaigns: list, invitations, the campaign page (members, characters, shared content) and the link.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The title "Campaigns", in the reader's language.</summary>
		public static string CampaignsTitle(LanguageCode lang) => T(lang, "Campagne", "Campaigns");

		///	<summary>
		///	The subtitle "The table, the characters and the shared content", in the reader's language.
		///	</summary>
		public static string CampaignsSubtitle(LanguageCode lang) => T(lang, "Il tavolo, i personaggi e i contenuti condivisi", "The table, the characters and the shared content");

		///	<summary>The text "Sign in to create a campaign or join a table.", in the reader's language.</summary>
		public static string CampaignsSignIn(LanguageCode lang) => T(lang, "Accedi per creare una campagna o unirti a un tavolo.", "Sign in to create a campaign or join a table.");

		///	<summary>
		///	The text of an empty list "You are not in any campaign yet: create one or use the link your game
		///	master…", in the reader's language.
		///	</summary>
		public static string CampaignsEmpty(LanguageCode lang) => T(lang, "Non partecipi ancora a nessuna campagna: creane una o usa il link che ti ha mandato il master.",
			"You are not in any campaign yet: create one or use the link your game master sent you.");

		///	<summary>The loading message "Loading campaigns...", in the reader's language.</summary>
		public static string LoadingCampaigns(LanguageCode lang) => T(lang, "Caricamento campagne...", "Loading campaigns...");

		///	<summary>The label of the button "New campaign", in the reader's language.</summary>
		public static string BtnNewCampaign(LanguageCode lang) => T(lang, "Nuova campagna", "New campaign");

		///	<summary>The label of the button "Create campaign", in the reader's language.</summary>
		public static string BtnCreateCampaign(LanguageCode lang) => T(lang, "Crea campagna", "Create campaign");

		///	<summary>The text "Name", in the reader's language.</summary>
		public static string CampaignName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The text "Description", in the reader's language.</summary>
		public static string CampaignDescription(LanguageCode lang) => T(lang, "Descrizione", "Description");

		///	<summary>
		///	The hint "The premise, the house rules, the next session… (Markdown)", in the reader's language.
		///	</summary>
		public static string CampaignDescriptionHint(LanguageCode lang) => T(lang, "La premessa, le regole della casa, il prossimo incontro… (Markdown)", "The premise, the house rules, the next session… (Markdown)");

		///	<summary>The text "Edition", in the reader's language.</summary>
		public static string CampaignEdition(LanguageCode lang) => T(lang, "Edizione", "Edition");

		///	<summary>The text "Any edition", in the reader's language.</summary>
		public static string CampaignAnyEdition(LanguageCode lang) => T(lang, "Qualsiasi edizione", "Any edition");

		///	<summary>The text "Give the campaign a name.", in the reader's language.</summary>
		public static string CampaignNameMissing(LanguageCode lang) => T(lang, "Dai un nome alla campagna.", "Give the campaign a name.");

		///	<summary>How many members, singular or plural, in the reader's language.</summary>
		public static string CampaignMembersCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 persona" : $"{count} persone")
			: (count == 1 ? "1 person" : $"{count} people");

		///	<summary>How many characters, singular or plural, in the reader's language.</summary>
		public static string CampaignCharactersCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 personaggio" : $"{count} personaggi")
			: (count == 1 ? "1 character" : $"{count} characters");

		///	<summary>How many entries wait for approval, in the reader's language.</summary>
		public static string CampaignPendingCount(int count, LanguageCode lang) => lang == LanguageCode.It
			? (count == 1 ? "1 contenuto da approvare" : $"{count} contenuti da approvare")
			: (count == 1 ? "1 entry to approve" : $"{count} entries to approve");

		///	<summary>The name of each campaign role, in the reader's language.</summary>
		public static string CampaignRoleName(CampaignRole role, LanguageCode lang) => (role, lang == LanguageCode.It) switch
		{
			(CampaignRole.Master, true) => "Master",
			(CampaignRole.CoMaster, true) => "Co-master",
			(CampaignRole.Player, true) => "Giocatore",
			(CampaignRole.Master, false) => "Game master",
			(CampaignRole.CoMaster, false) => "Co-GM",
			_ => "Player"
		};

		///	<summary>The hint of each campaign role, in the reader's language.</summary>
		public static string CampaignRoleHint(CampaignRole role, LanguageCode lang) => role switch
		{
			CampaignRole.Master => T(lang, "Autorità assoluta: nomina co-master e master, gestisce le persone e tutti i contenuti, modifica i personaggi.",
				"Absolute authority: names co-GMs and GMs, manages people and all content, edits the characters."),
			CampaignRole.CoMaster => T(lang, "Aiuta il master: invita giocatori, approva e rimuove contenuti (non quelli dei master), modifica i personaggi.",
				"Helps the GM: invites players, approves and removes content (not the GMs'), edits the characters."),
			_ => T(lang, "Porta i suoi personaggi e propone contenuti, che un master o co-master approva.",
				"Brings their characters and offers content, which a GM or co-GM approves.")
		};

		//	Invitations
		public static string CampaignInvitationsTitle(LanguageCode lang) => T(lang, "Inviti ricevuti", "Invitations");

		///	<summary>The text "Invited as {role} by {by}", with role and by, in the reader's language.</summary>
		public static string CampaignInvitedAs(CampaignRole role, string by, LanguageCode lang) =>
			T(lang, $"Invito come {CampaignRoleName(role, lang).ToLowerInvariant()} da {by}", $"Invited as {CampaignRoleName(role, lang).ToLowerInvariant()} by {by}");

		///	<summary>The label of the button "Accept", in the reader's language.</summary>
		public static string BtnAccept(LanguageCode lang) => T(lang, "Accetta", "Accept");

		///	<summary>The label of the button "Decline", in the reader's language.</summary>
		public static string BtnDecline(LanguageCode lang) => T(lang, "Rifiuta", "Decline");

		///	<summary>The label of the button "Join with a link", in the reader's language.</summary>
		public static string BtnJoinWithLink(LanguageCode lang) => T(lang, "Unisciti con un link", "Join with a link");

		///	<summary>The placeholder "Paste the link or the code", in the reader's language.</summary>
		public static string CampaignJoinPlaceholder(LanguageCode lang) => T(lang, "Incolla il link o il codice", "Paste the link or the code");

		///	<summary>The label of the button "Join", in the reader's language.</summary>
		public static string BtnJoin(LanguageCode lang) => T(lang, "Unisciti", "Join");

		//	Campaign page
		public static string CampaignTabOverview(LanguageCode lang) => T(lang, "Panoramica", "Overview");

		///	<summary>The text "Previous tabs", in the reader's language.</summary>
		public static string TabsScrollBack(LanguageCode lang) => T(lang, "Schede precedenti", "Previous tabs");

		///	<summary>The text "Next tabs", in the reader's language.</summary>
		public static string TabsScrollForward(LanguageCode lang) => T(lang, "Schede successive", "Next tabs");

		///	<summary>The text "Players", in the reader's language.</summary>
		public static string CampaignTabMembers(LanguageCode lang) => T(lang, "Giocatori", "Players");

		///	<summary>The text "Members and rights", in the reader's language.</summary>
		public static string PlayersKicker(LanguageCode lang) => T(lang, "Partecipanti e permessi", "Members and rights");

		///	<summary>
		///	The introduction "Manage the players of the campaign, give the master and co-master roles and…", in the
		///	reader's language.
		///	</summary>
		public static string PlayersIntro(LanguageCode lang) => T(lang, "Gestisci i giocatori della campagna, assegna i ruoli di master o co-master e controlla gli inviti in sospeso.", "Manage the players of the campaign, give the master and co-master roles and keep an eye on pending invites.");

		///	<summary>The text "{n} Master{s}", with n, in the reader's language.</summary>
		public static string PlayersMasters(int n, LanguageCode lang) => T(lang, $"{n} Master", $"{n} Master{(n == 1 ? string.Empty : "s")}");

		///	<summary>The text "{n} Co-master{s}", with n, in the reader's language.</summary>
		public static string PlayersCoMasters(int n, LanguageCode lang) => T(lang, $"{n} Co-master", $"{n} Co-master{(n == 1 ? string.Empty : "s")}");

		///	<summary>The text "{n} Players", with n, in the reader's language.</summary>
		public static string PlayersPlayers(int n, LanguageCode lang) => T(lang, n == 1 ? "1 Giocatore" : $"{n} Giocatori", n == 1 ? "1 Player" : $"{n} Players");

		///	<summary>The text "Players at the table", in the reader's language.</summary>
		public static string PlayersAtTable(LanguageCode lang) => T(lang, "Giocatori al tavolo", "Players at the table");

		///	<summary>The hint "The dot is the player's colour at the table", in the reader's language.</summary>
		public static string PlayersColorHint(LanguageCode lang) => T(lang, "Il pallino è il colore del giocatore al tavolo", "The dot is the player's colour at the table");

		///	<summary>The text "full control of the campaign and its people.", in the reader's language.</summary>
		public static string PlayersMasterRights(LanguageCode lang) => T(lang, "controllo completo su campagna e persone.", "full control of the campaign and its people.");

		///	<summary>The text "prepares maps, encounters and contents.", in the reader's language.</summary>
		public static string PlayersCoMasterRights(LanguageCode lang) => T(lang, "prepara mappe, incontri e contenuti.", "prepares maps, encounters and contents.");

		///	<summary>
		///	The text "No pending invites: e-mail invites show here until accepted.", in the reader's language.
		///	</summary>
		public static string PlayersNoInvites(LanguageCode lang) => T(lang, "Nessun invito in attesa: gli inviti via e-mail compaiono qui finché non vengono accettati.", "No pending invites: e-mail invites show here until accepted.");

		///	<summary>The text "Characters", in the reader's language.</summary>
		public static string CampaignTabCharacters(LanguageCode lang) => T(lang, "Personaggi", "Characters");

		///	<summary>The text "Content", in the reader's language.</summary>
		public static string CampaignTabContent(LanguageCode lang) => T(lang, "Contenuti", "Content");

		///	<summary>The text "Your role: {role}", with role, in the reader's language.</summary>
		public static string CampaignYourRole(CampaignRole role, LanguageCode lang) => T(lang, $"Il tuo ruolo: {CampaignRoleName(role, lang)}", $"Your role: {CampaignRoleName(role, lang)}");

		///	<summary>The text "No description.", in the reader's language.</summary>
		public static string CampaignNoDescription(LanguageCode lang) => T(lang, "Nessuna descrizione.", "No description.");

		///	<summary>
		///	The message when it is not found "Campaign not found, or you are not part of it.", in the reader's
		///	language.
		///	</summary>
		public static string CampaignNotFound(LanguageCode lang) => T(lang, "Campagna non trovata, o non ne fai parte.", "Campaign not found, or you are not part of it.");

		///	<summary>The label of the button "Edit", in the reader's language.</summary>
		public static string BtnEditCampaign(LanguageCode lang) => T(lang, "Modifica", "Edit");

		///	<summary>The label of the button "Delete campaign", in the reader's language.</summary>
		public static string BtnDeleteCampaign(LanguageCode lang) => T(lang, "Elimina campagna", "Delete campaign");

		///	<summary>
		///	The warning "Delete “{name}”? Characters and content stay with their owners; you can…", with name, in the
		///	reader's language.
		///	</summary>
		public static string CampaignDeleteWarning(string name, LanguageCode lang) =>
			T(lang, $"Eliminare \"{name}\"? I personaggi e i contenuti restano ai loro proprietari; potrai recuperarla dal cestino per 3 giorni.", $"Delete \"{name}\"? Characters and content stay with their owners; you can restore it from the bin for 3 days.");

		///	<summary>The label of the button "Leave the campaign", in the reader's language.</summary>
		public static string BtnLeaveCampaign(LanguageCode lang) => T(lang, "Lascia la campagna", "Leave the campaign");

		///	<summary>
		///	The warning "Leave the campaign? Your characters leave it and your pending entries are…", in the reader's
		///	language.
		///	</summary>
		public static string CampaignLeaveWarning(LanguageCode lang) =>
			T(lang, "Lasciare la campagna? I tuoi personaggi ne escono e le tue proposte in attesa vengono ritirate.", "Leave the campaign? Your characters leave it and your pending entries are withdrawn.");

		///	<summary>The text "You are the only GM: name another GM first.", in the reader's language.</summary>
		public static string CampaignLastMaster(LanguageCode lang) => T(lang, "Sei l'unico master: nomina prima un altro master.", "You are the only GM: name another GM first.");

		//	Invite link
		public static string CampaignLinkTitle(LanguageCode lang) => T(lang, "Link di invito", "Invite link");

		///	<summary>The text "Active", in the reader's language.</summary>
		public static string CampaignLinkOn(LanguageCode lang) => T(lang, "Attivo", "Active");

		///	<summary>The text "Off", in the reader's language.</summary>
		public static string CampaignLinkOff(LanguageCode lang) => T(lang, "Disattivato", "Off");

		///	<summary>The title "Campaign details", in the reader's language.</summary>
		public static string CampaignDetailsTitle(LanguageCode lang) => T(lang, "Dettagli campagna", "Campaign details");

		///	<summary>The text "Danger zone", in the reader's language.</summary>
		public static string CampaignDangerZone(LanguageCode lang) => T(lang, "Zona pericolo", "Danger zone");

		///	<summary>
		///	The hint "Actions on your membership or on the campaign that cannot be undone.", in the reader's
		///	language.
		///	</summary>
		public static string CampaignDangerHint(LanguageCode lang) => T(lang, "Azioni irreversibili sulla partecipazione o sulla campagna.", "Actions on your membership or on the campaign that cannot be undone.");

		///	<summary>The hint "Whoever opens the link joins as a player.", in the reader's language.</summary>
		public static string CampaignLinkHint(LanguageCode lang) => T(lang, "Chi apre il link entra come giocatore.", "Whoever opens the link joins as a player.");

		///	<summary>The text "Link disabled: people join only by invitation.", in the reader's language.</summary>
		public static string CampaignLinkDisabled(LanguageCode lang) => T(lang, "Link disattivato: si entra solo su invito.", "Link disabled: people join only by invitation.");

		///	<summary>The label of the button "New link", in the reader's language.</summary>
		public static string BtnNewLink(LanguageCode lang) => T(lang, "Nuovo link", "New link");

		///	<summary>The label of the button "Disable", in the reader's language.</summary>
		public static string BtnDisableLink(LanguageCode lang) => T(lang, "Disattiva", "Disable");

		///	<summary>The label of the button "Enable the link", in the reader's language.</summary>
		public static string BtnEnableLink(LanguageCode lang) => T(lang, "Attiva il link", "Enable the link");

		//	People
		public static string CampaignInviteTitle(LanguageCode lang) => T(lang, "Invita per e-mail", "Invite by e-mail");

		///	<summary>The text "As", in the reader's language.</summary>
		public static string CampaignInviteRole(LanguageCode lang) => T(lang, "Come", "As");

		///	<summary>The label of the button "Invite", in the reader's language.</summary>
		public static string BtnInvite(LanguageCode lang) => T(lang, "Invita", "Invite");

		///	<summary>
		///	The text "Invitation sent to {email}: they will find it among their campaigns.", with email, in the
		///	reader's language.
		///	</summary>
		public static string CampaignInviteSent(string email, LanguageCode lang) => T(lang, $"Invito inviato a {email}: lo troverà nelle sue campagne.", $"Invitation sent to {email}: they will find it among their campaigns.");

		///	<summary>The text "This person is already in the campaign.", in the reader's language.</summary>
		public static string CampaignInviteMember(LanguageCode lang) => T(lang, "Questa persona fa già parte della campagna.", "This person is already in the campaign.");

		///	<summary>The text "Pending invitations", in the reader's language.</summary>
		public static string CampaignPendingInvites(LanguageCode lang) => T(lang, "Inviti in attesa", "Pending invitations");

		///	<summary>The label of the button "Withdraw", in the reader's language.</summary>
		public static string BtnWithdraw(LanguageCode lang) => T(lang, "Ritira", "Withdraw");

		///	<summary>The text "you", in the reader's language.</summary>
		public static string CampaignYou(LanguageCode lang) => T(lang, "tu", "you");

		///	<summary>The text "Role", in the reader's language.</summary>
		public static string CampaignChangeRole(LanguageCode lang) => T(lang, "Ruolo", "Role");

		//	Characters
		public static string CampaignCharactersEmpty(LanguageCode lang) => T(lang, "Nessun personaggio al tavolo.", "No characters at the table yet.");

		///	<summary>The text "Bring one of your characters", in the reader's language.</summary>
		public static string CampaignAddCharacter(LanguageCode lang) => T(lang, "Porta un tuo personaggio", "Bring one of your characters");

		///	<summary>
		///	The text "You have no characters to bring (of this edition).", in the reader's language.
		///	</summary>
		public static string CampaignNoCharacterToAdd(LanguageCode lang) => T(lang, "Non hai personaggi da portare (di questa edizione).", "You have no characters to bring (of this edition).");

		///	<summary>The label of the button "Bring", in the reader's language.</summary>
		public static string BtnBring(LanguageCode lang) => T(lang, "Porta", "Bring");

		///	<summary>The label of the button "Open sheet", in the reader's language.</summary>
		public static string BtnOpenSheet(LanguageCode lang) => T(lang, "Apri scheda", "Open sheet");

		///	<summary>The label of the button "Edit sheet", in the reader's language.</summary>
		public static string BtnEditAsMaster(LanguageCode lang) => T(lang, "Modifica scheda", "Edit sheet");

		///	<summary>The label of the button "Remove from the campaign", in the reader's language.</summary>
		public static string BtnTakeOut(LanguageCode lang) => T(lang, "Rimuovi dalla campagna", "Remove from the campaign");

		///	<summary>The label of the button "Remove", in the reader's language.</summary>
		public static string BtnTakeOutShort(LanguageCode lang) => T(lang, "Rimuovi", "Remove");

		///	<summary>The label of the button "Deactivate", in the reader's language.</summary>
		public static string BtnDeactivate(LanguageCode lang) => T(lang, "Disattiva", "Deactivate");

		///	<summary>The label of the button "Activate", in the reader's language.</summary>
		public static string BtnActivate(LanguageCode lang) => T(lang, "Attiva", "Activate");

		///	<summary>The text "Inactive", in the reader's language.</summary>
		public static string CampaignCharacterInactive(LanguageCode lang) => T(lang, "Inattivo", "Inactive");

		///	<summary>
		///	The hint "Stays at the table but is left out of the party of new encounters", in the reader's language.
		///	</summary>
		public static string HintDeactivate(LanguageCode lang) => T(lang, "Resta al tavolo ma non entra nel gruppo dei nuovi incontri", "Stays at the table but is left out of the party of new encounters");

		///	<summary>The label "Campaign", in the reader's language.</summary>
		public static string LabelCampaign(LanguageCode lang) => T(lang, "Campagna", "Campaign");

		///	<summary>The text "Your character", in the reader's language.</summary>
		public static string CharacterYours(LanguageCode lang) => T(lang, "Il tuo personaggio", "Your character");

		///	<summary>The text "Played by {owner}", with owner, in the reader's language.</summary>
		public static string CharacterOf(string owner, LanguageCode lang) => T(lang, $"Personaggio di {owner}", $"Played by {owner}");

		///	<summary>The text "by {email}", with email, in the reader's language.</summary>
		public static string CampaignPlayedBy(string email, LanguageCode lang) => T(lang, $"di {email}", $"by {email}");

		//	Content
		public static string CampaignContentApproved(LanguageCode lang) => T(lang, "Condivisi con il tavolo", "Shared with the table");

		///	<summary>The text "Waiting for approval", in the reader's language.</summary>
		public static string CampaignContentPending(LanguageCode lang) => T(lang, "In attesa di approvazione", "Waiting for approval");

		///	<summary>The text of an empty list "No shared content yet.", in the reader's language.</summary>
		public static string CampaignContentEmpty(LanguageCode lang) => T(lang, "Nessun contenuto condiviso.", "No shared content yet.");

		///	<summary>
		///	The hint "Approved content shows up for everyone in the compendium and in character…", with ruleset, in
		///	the reader's language.
		///	</summary>
		public static string CampaignContentHint(RulesetVersion? ruleset, LanguageCode lang) =>
			T(lang, "I contenuti approvati compaiono a tutti nel compendio e nella creazione dei personaggi.", "Approved content shows up for everyone in the compendium and in character creation.");

		///	<summary>The title "Share one of your Homebrew entries", in the reader's language.</summary>
		public static string CampaignShareTitle(LanguageCode lang) => T(lang, "Condividi un tuo contenuto Homebrew", "Share one of your Homebrew entries");

		///	<summary>The text "A GM or co-GM must approve it.", in the reader's language.</summary>
		public static string CampaignShareHintPlayer(LanguageCode lang) => T(lang, "Un master o un co-master deve approvarlo.", "A GM or co-GM must approve it.");

		///	<summary>The text "Visible to the whole table right away.", in the reader's language.</summary>
		public static string CampaignShareHintMaster(LanguageCode lang) => T(lang, "Visibile subito a tutto il tavolo.", "Visible to the whole table right away.");

		///	<summary>The text "You have no Homebrew to share.", in the reader's language.</summary>
		public static string CampaignNothingToShare(LanguageCode lang) => T(lang, "Non hai contenuti Homebrew da condividere.", "You have no Homebrew to share.");

		///	<summary>The label of the button "Share", in the reader's language.</summary>
		public static string BtnShareWithTable(LanguageCode lang) => T(lang, "Condividi", "Share");

		///	<summary>The label of the button "Approve", in the reader's language.</summary>
		public static string BtnApprove(LanguageCode lang) => T(lang, "Approva", "Approve");

		///	<summary>
		///	The text "by {email} ({r})" when role is { } r, else "by {email}", with email and role, in the reader's
		///	language.
		///	</summary>
		public static string CampaignSharedBy(string email, CampaignRole? role, LanguageCode lang) =>
			role is { } r ? T(lang, $"da {email} ({CampaignRoleName(r, lang).ToLowerInvariant()})", $"by {email} ({CampaignRoleName(r, lang).ToLowerInvariant()})") : T(lang, $"da {email}", $"by {email}");

		///	<summary>The name of each value of kind, in the reader's language.</summary>
		public static string CampaignKindName(string kind, LanguageCode lang) => (kind, lang == LanguageCode.It) switch
		{
			("species", true) => "Specie",
			("subspecies", true) => "Sottospecie",
			("class", true) => "Classe",
			("subclass", true) => "Sottoclasse",
			("background", true) => "Background",
			("feat", true) => "Talento",
			("spell", true) => "Incantesimo",
			("equipment", true) => "Equipaggiamento",
			("monster", true) => "Mostro",
			("magic-item", true) => "Oggetto magico",
			("module", true) => "Modulo di regole",
			("table", true) => "Tabella casuale",
			("npc", true) => "PNG",
			("species", false) => "Species",
			("subspecies", false) => "Subspecies",
			("class", false) => "Class",
			("subclass", false) => "Subclass",
			("background", false) => "Background",
			("feat", false) => "Feat",
			("spell", false) => "Spell",
			("equipment", false) => "Equipment",
			("monster", false) => "Monster",
			("magic-item", false) => "Magic item",
			("module", false) => "Rule module",
			("table", false) => "Random table",
			("npc", false) => "NPC",
			_ => kind
		};

		///	<summary>The text of each http status code, in the reader's language.</summary>
		public static string CampaignActionFailed(System.Net.HttpStatusCode? status, LanguageCode lang) => status switch
		{
			System.Net.HttpStatusCode.Forbidden => T(lang, "Il tuo ruolo non lo permette.", "Your role does not allow it."),
			System.Net.HttpStatusCode.NotFound => T(lang, "Non trovato: aggiorna la pagina.", "Not found: refresh the page."),
			System.Net.HttpStatusCode.Conflict => T(lang, "Già fatto.", "Already done."),
			System.Net.HttpStatusCode.BadRequest => T(lang, "Non è possibile: controlla i limiti (edizione, numero di persone, ultimo master).", "Not possible: check the limits (edition, number of people, last GM)."),
			_ => T(lang, "Qualcosa è andato storto. Riprova.", "Something went wrong. Try again.")
		};

		//	Join page
		public static string CampaignJoinTitle(LanguageCode lang) => T(lang, "Invito a una campagna", "Campaign invitation");

		///	<summary>The text "The link is not valid or was disabled.", in the reader's language.</summary>
		public static string CampaignJoinInvalid(LanguageCode lang) => T(lang, "Il link non è valido o è stato disattivato.", "The link is not valid or was disabled.");

		///	<summary>The text "You are already part of this campaign.", in the reader's language.</summary>
		public static string CampaignJoinAlready(LanguageCode lang) => T(lang, "Fai già parte di questa campagna.", "You are already part of this campaign.");

		///	<summary>The text "You will join as a player.", in the reader's language.</summary>
		public static string CampaignJoinAs(LanguageCode lang) => T(lang, "Entrerai come giocatore.", "You will join as a player.");

		///	<summary>The label of the button "Go to the campaign", in the reader's language.</summary>
		public static string BtnGoToCampaign(LanguageCode lang) => T(lang, "Vai alla campagna", "Go to the campaign");

		//	Requirements of the campaign for a character
		public static string CampaignCheckTitle(LanguageCode lang) => T(lang, "Il personaggio non può unirsi a questa campagna:", "The character cannot join this campaign:");

		///	<summary>Why a character cannot join a campaign, in the reader's language.</summary>
		public static string CampaignIssueText(RealmForge.Shared.DTOs.CampaignCheckIssueDto issue, RulesetVersion? campaignRuleset, LanguageCode lang)
		{
			var what = issue.Kind is { } kind ? $"{CampaignKindName(kind, lang)} «{issue.Name}»" : string.Empty;
			return issue.Issue switch
			{
				CampaignCheckIssue.Edition => T(lang,
					$"è un personaggio {(issue.Ruleset is { } r ? FormatRuleset(r, lang) : "?")}, la campagna usa {(campaignRuleset is { } c ? FormatRuleset(c, lang) : "?")}.",
					$"it is a {(issue.Ruleset is { } r2 ? FormatRuleset(r2, lang) : "?")} character, the campaign uses {(campaignRuleset is { } c2 ? FormatRuleset(c2, lang) : "?")}."),
				CampaignCheckIssue.HomebrewNotShared => T(lang,
					$"{what} è un tuo contenuto Homebrew non ancora condiviso con la campagna (o in attesa di approvazione): condividilo dalla sezione Contenuti.",
					$"{what} is your Homebrew, not yet shared with the campaign (or waiting for approval): share it from the Content tab."),
				CampaignCheckIssue.HomebrewUnavailable => T(lang,
					$"{what} è un contenuto Homebrew di un altro autore che il tavolo non può vedere.",
					$"{what} is someone else's Homebrew the table cannot see."),
				_ => T(lang,
					$"{what} è un contenuto Homebrew di un'altra edizione ({(issue.Ruleset is { } e ? FormatRuleset(e, lang) : "?")}).",
					$"{what} is Homebrew of another edition ({(issue.Ruleset is { } e2 ? FormatRuleset(e2, lang) : "?")}).")
			};
		}

		///	<summary>The title "Frame the portrait", in the reader's language.</summary>
		public static string PortraitCropTitle(LanguageCode lang) => T(lang, "Inquadra il ritratto", "Frame the portrait");

		///	<summary>
		///	The hint "Drag the picture (or use the arrows) to centre it in the frame, and the zoom…", in the reader's
		///	language.
		///	</summary>
		public static string PortraitCropHint(LanguageCode lang) => T(lang, "Trascina l'immagine (o usa le frecce) per centrarla nel riquadro e lo zoom per avvicinarla.", "Drag the picture (or use the arrows) to centre it in the frame, and the zoom to bring it closer.");

		///	<summary>The text "Zoom", in the reader's language.</summary>
		public static string PortraitZoom(LanguageCode lang) => T(lang, "Zoom", "Zoom");

		///	<summary>The label of the button "Change portrait", in the reader's language.</summary>
		public static string BtnPortraitChange(LanguageCode lang) => T(lang, "Cambia ritratto", "Change portrait");

		///	<summary>The label of the button "Campaign", in the reader's language.</summary>
		public static string BtnCampaign(LanguageCode lang) => T(lang, "Campagna", "Campaign");

		///	<summary>The title "Bring the character to a campaign", in the reader's language.</summary>
		public static string SheetCampaignTitle(LanguageCode lang) => T(lang, "Porta il personaggio in una campagna", "Bring the character to a campaign");

		///	<summary>The text "You are not in any campaign.", in the reader's language.</summary>
		public static string SheetCampaignNone(LanguageCode lang) => T(lang, "Non partecipi a nessuna campagna.", "You are not in any campaign.");

		///	<summary>
		///	The text "The character now sits at the table of “{name}”.", with name, in the reader's language.
		///	</summary>
		public static string SheetCampaignJoined(string name, LanguageCode lang) => T(lang, $"Il personaggio siede ora al tavolo di «{name}».", $"The character now sits at the table of “{name}”.");

		///	<summary>The text "Already at the table", in the reader's language.</summary>
		public static string SheetCampaignAlready(LanguageCode lang) => T(lang, "Già al tavolo", "Already at the table");

		///	<summary>
		///	The text "The character left the table of “{name}”.", with name, in the reader's language.
		///	</summary>
		public static string SheetCampaignLeft(string name, LanguageCode lang) => T(lang, $"Il personaggio ha lasciato il tavolo di «{name}».", $"The character left the table of “{name}”.");

		//	Notes
		public static string CampaignTabNotes(LanguageCode lang) => T(lang, "Note", "Notes");

		///	<summary>The name of each campaign note kind, in the reader's language.</summary>
		public static string CampaignNoteKindName(CampaignNoteKind kind, LanguageCode lang) => (kind, lang == LanguageCode.It) switch
		{
			(CampaignNoteKind.Private, true) => "Personali",
			(CampaignNoteKind.Masters, true) => "Per i master",
			(CampaignNoteKind.Journal, true) => "Diario di viaggio",
			(CampaignNoteKind.Private, false) => "Private",
			(CampaignNoteKind.Masters, false) => "For the GMs",
			_ => "Travel journal"
		};

		///	<summary>The hint of each campaign note kind, in the reader's language.</summary>
		public static string CampaignNoteKindHint(CampaignNoteKind kind, LanguageCode lang) => kind switch
		{
			CampaignNoteKind.Private => T(lang, "Solo tu le vedi.", "Only you see them."),
			CampaignNoteKind.Masters => T(lang, "Le vedono e le scrivono solo master e co-master.", "Only GMs and co-GMs see and write them."),
			_ => T(lang, "Il diario del gruppo: tutti leggono e scrivono.", "The party's journal: everyone reads and writes.")
		};

		///	<summary>The text of an empty list "No notes yet.", in the reader's language.</summary>
		public static string CampaignNotesEmpty(LanguageCode lang) => T(lang, "Ancora nessuna nota.", "No notes yet.");

		///	<summary>The label of the button "New note", in the reader's language.</summary>
		public static string BtnNewNote(LanguageCode lang) => T(lang, "Nuova nota", "New note");

		///	<summary>The title "Title", in the reader's language.</summary>
		public static string CampaignNoteTitle(LanguageCode lang) => T(lang, "Titolo", "Title");

		///	<summary>The text "Text (Markdown)", in the reader's language.</summary>
		public static string CampaignNoteBody(LanguageCode lang) => T(lang, "Testo (Markdown)", "Text (Markdown)");

		///	<summary>
		///	The text "Text (Markdown; type @ to mention characters, NPCs, places and pages)", in the reader's
		///	language.
		///	</summary>
		public static string CampaignNoteBodyMentions(LanguageCode lang) => T(lang, "Testo (Markdown; scrivi @ per citare personaggi, PNG, luoghi e pagine)", "Text (Markdown; type @ to mention characters, NPCs, places and pages)");

		///	<summary>The text "Master's secrets", in the reader's language.</summary>
		public static string NoteSecrets(LanguageCode lang) => T(lang, "Segreti del Master", "Master's secrets");

		///	<summary>
		///	The hint "Only who runs the table sees them: what really lies behind this page", in the reader's
		///	language.
		///	</summary>
		public static string NoteSecretsHint(LanguageCode lang) => T(lang, "Visibili solo a chi conduce il tavolo: cosa c'è davvero dietro questa pagina", "Only who runs the table sees them: what really lies behind this page");

		///	<summary>The text "Mention", in the reader's language.</summary>
		public static string MentionPick(LanguageCode lang) => T(lang, "Cita", "Mention");

		///	<summary>The name of each value of kind, in the reader's language.</summary>
		public static string MentionKind(string kind, LanguageCode lang) => kind switch
		{
			"character" => T(lang, "Personaggio", "Character"),
			"npc" => T(lang, "PNG", "NPC"),
			"shop" => T(lang, "Negozio", "Shop"),
			"faction" => T(lang, "Fazione", "Faction"),
			"handout" => T(lang, "Dispensa", "Handout"),
			"map" => T(lang, "Mappa", "Map"),
			_ => T(lang, "Pagina", "Page")
		};

		///	<summary>The text "edited", in the reader's language.</summary>
		public static string CampaignNoteEdited(LanguageCode lang) => T(lang, "modificata", "edited");

		///	<summary>The text of an empty list "Write a title or a text.", in the reader's language.</summary>
		public static string CampaignNoteEmpty(LanguageCode lang) => T(lang, "Scrivi un titolo o un testo.", "Write a title or a text.");

		//	Nickname
		public static string NicknameTitle(LanguageCode lang) => T(lang, "Nickname", "Nickname");

		///	<summary>
		///	The hint "The name other players see instead of your e-mail. It is unique: nobody else…", in the reader's
		///	language.
		///	</summary>
		public static string NicknameHint(LanguageCode lang) => T(lang, "Il nome con cui ti vedono gli altri giocatori, al posto dell'e-mail. È unico: nessun altro può usarlo.",
			"The name other players see instead of your e-mail. It is unique: nobody else can use it.");

		///	<summary>The placeholder "E.g. Victor10", in the reader's language.</summary>
		public static string NicknamePlaceholder(LanguageCode lang) => T(lang, "Es. Victor10", "E.g. Victor10");

		///	<summary>The label of the button "Save", in the reader's language.</summary>
		public static string BtnSaveNickname(LanguageCode lang) => T(lang, "Salva", "Save");

		///	<summary>The text "Others now see you as {name}.", with name, in the reader's language.</summary>
		public static string NicknameSaved(string name, LanguageCode lang) => T(lang, $"Ora gli altri ti vedono come {name}.", $"Others now see you as {name}.");

		///	<summary>
		///	The text "Nickname removed: others see only the first letters of your e-mail.", in the reader's language.
		///	</summary>
		public static string NicknameRemoved(LanguageCode lang) => T(lang, "Nickname rimosso: gli altri vedono solo le prime lettere della tua e-mail.", "Nickname removed: others see only the first letters of your e-mail.");

		///	<summary>
		///	The text "This nickname is already used by another account.", in the reader's language.
		///	</summary>
		public static string NicknameTaken(LanguageCode lang) => T(lang, "Questo nickname è già usato da un altro account.", "This nickname is already used by another account.");

		///	<summary>
		///	The text "3 to 24 characters: letters, digits, spaces, dots, dashes or underscores.", in the reader's
		///	language.
		///	</summary>
		public static string NicknameInvalid(LanguageCode lang) => T(lang, "Da 3 a 24 caratteri: lettere, numeri, spazi, punti, trattini o trattini bassi.", "3 to 24 characters: letters, digits, spaces, dots, dashes or underscores.");

		///	<summary>
		///	The hint "Choose a nickname in your account: at the table the others will see it, not…", in the reader's
		///	language.
		///	</summary>
		public static string NicknameMissingHint(LanguageCode lang) => T(lang, "Scegli un nickname nel tuo account: al tavolo gli altri vedranno quello, non la tua e-mail.",
			"Choose a nickname in your account: at the table the others will see it, not your e-mail.");

		//	Sheet opened by a master
		public static string SheetEditingAsMaster(string owner, LanguageCode lang) =>
			T(lang, $"Stai modificando il personaggio di {owner} come master: le modifiche valgono per il personaggio stesso.",
				$"You are editing {owner}'s character as GM: changes apply to the character itself.");

		///	<summary>The text "Last changed by {email}", with email, in the reader's language.</summary>
		public static string SheetLastEditedBy(string email, LanguageCode lang) => T(lang, $"Ultima modifica di {email}", $"Last changed by {email}");
	}
}
