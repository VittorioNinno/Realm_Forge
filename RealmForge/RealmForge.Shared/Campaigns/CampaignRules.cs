namespace RealmForge.Shared.Campaigns;

///	<summary>
///	Role of an account in a campaign. A campaign always has at least one master.
///	</summary>
public enum CampaignRole
{
	//	Absolute authority: promotes and demotes, removes members and any shared content, edits every character
	Master = 1,

	//	Helps the masters: invites players, approves and removes content (not the masters' own), edits every character
	CoMaster = 2,

	Player = 3
}

///	<summary>
///	A Homebrew entry offered to a campaign: the masters' entries are approved at once, the players' wait for a master
///	or a co-master.
///	</summary>
public enum CampaignContentStatus
{
	Pending = 1,
	Approved = 2
}

///	<summary>
///	Why a character cannot join a campaign.
///	</summary>
public enum CampaignCheckIssue
{
	//	The campaign is of another edition
	Edition = 1,

	//	Homebrew of the owner that is not shared with the campaign (or not approved yet)
	HomebrewNotShared = 2,

	//	Someone else's Homebrew the table cannot see
	HomebrewUnavailable = 3,

	//	Homebrew of another edition than the campaign's
	HomebrewEdition = 4
}

///	<summary>
///	Notes of a campaign: private (only the author), for the masters (masters and co-masters), the shared journal
///	(every member writes, like a travel diary of the party).
///	</summary>
public enum CampaignNoteKind
{
	Private = 1,
	Masters = 2,
	Journal = 3
}

///	<summary>
///	Who may do what in a campaign. Used by the API (the rule) and by the client (which buttons to show).
///	</summary>
public static class CampaignRules
{
	///	<summary>Whether a role is master.</summary>
	public static bool IsMaster(CampaignRole role) => role == CampaignRole.Master;

	//	Masters and co-masters run the table: they see and edit every character, approve and remove content
	public static bool RunsTheTable(CampaignRole role) => role is CampaignRole.Master or CampaignRole.CoMaster;

	//	An open table closes on its own only after two hours with nothing happening at it (no token moved, nothing drawn, no
	//	dice rolled, no fight changed), in case nobody closed it: a long session stays open however long it lasts
	public const int TableIdleHours = 2;

	//	lastActivity: the latest change at the table (maps, encounters, rolls); the opening counts as the first one
	public static bool IsTableOpen(DateTimeOffset? openedAt, DateTimeOffset? lastActivity, DateTimeOffset now)
	{
		if (openedAt is not { } at || at > now.AddMinutes(1))
		{
			return false;
		}
		var last = lastActivity is { } active && active > at ? active : at;
		return now - last < TimeSpan.FromHours(TableIdleHours);
	}

	///	<summary>Whether a role may change the campaign itself.</summary>
	public static bool CanEditCampaign(CampaignRole role) => IsMaster(role);

	///	<summary>Whether a role may delete the campaign.</summary>
	public static bool CanDeleteCampaign(CampaignRole role) => IsMaster(role);

	//	Co-masters invite players; only masters invite (or later promote) co-masters and masters
	public static bool CanInvite(CampaignRole role, CampaignRole invitedAs) =>
		IsMaster(role) || (role == CampaignRole.CoMaster && invitedAs == CampaignRole.Player);

	///	<summary>Whether a role may make or revoke the invite link.</summary>
	public static bool CanManageInviteLink(CampaignRole role) => RunsTheTable(role);

	///	<summary>Whether a role may change the roles of the members.</summary>
	public static bool CanChangeRoles(CampaignRole role) => IsMaster(role);

	//	Masters remove anyone (the last master stays, see LeavesAMaster); everyone can leave
	public static bool CanRemoveMember(CampaignRole role, bool self) => self || IsMaster(role);

	///	<summary>
	///	True when, after the change, the campaign still has a master.
	///	</summary>
	public static bool LeavesAMaster(int masters, CampaignRole before, CampaignRole? after) =>
		before != CampaignRole.Master || after == CampaignRole.Master || masters > 1;

	//	Shared content: approved at once for masters and co-masters, pending for players
	public static CampaignContentStatus StatusOfNewShare(CampaignRole role) =>
		RunsTheTable(role) ? CampaignContentStatus.Approved : CampaignContentStatus.Pending;

	///	<summary>Whether a role may approve the entries the players share.</summary>
	public static bool CanReview(CampaignRole role) => RunsTheTable(role);

	///	<summary>
	///	Removing an entry from the campaign: masters remove anything; co-masters their own and the players' (not the
	///	ones shared by a master); a player withdraws only what they shared.
	///	</summary>
	public static bool CanRemoveContent(CampaignRole role, bool sharedByMe, CampaignRole? sharerRole) => role switch
	{
		CampaignRole.Master => true,
		CampaignRole.CoMaster => sharedByMe || sharerRole != CampaignRole.Master,
		_ => sharedByMe
	};

	//	Characters: the owner adds and removes their own; masters and co-masters edit and can take one out
	public static bool CanEditCharacter(CampaignRole role, bool owner) => owner || RunsTheTable(role);

	///	<summary>Whether a member may take a character out of the campaign.</summary>
	public static bool CanRemoveCharacter(CampaignRole role, bool owner) => owner || RunsTheTable(role);

	//	Notes: the private ones are the author's alone; the masters' notes are read and written by masters and co-masters;
	//	the journal is everyone's
	public static bool CanReadNotes(CampaignNoteKind kind, CampaignRole role) => kind switch
	{
		CampaignNoteKind.Masters => RunsTheTable(role),
		_ => true
	};

	///	<summary>Whether a role may write notes of a kind.</summary>
	public static bool CanWriteNotes(CampaignNoteKind kind, CampaignRole role) => CanReadNotes(kind, role);

	//	Only the author changes a note
	public static bool CanEditNote(bool author) => author;

	///	<summary>
	///	Deleting a note: the author; in the masters' notes and the journal also the masters, and the co-masters for
	///	notes not written by a master. Nobody else touches a private note.
	///	</summary>
	public static bool CanDeleteNote(CampaignNoteKind kind, CampaignRole role, bool author, CampaignRole? authorRole) =>
		author || (kind != CampaignNoteKind.Private && (role == CampaignRole.Master || (role == CampaignRole.CoMaster && authorRole != CampaignRole.Master)));
}

///	<summary>What ties two people of a campaign.</summary>
public enum BondKind
{
	Ally = 0,
	Friend = 1,
	Family = 2,
	Love = 3,
	Mentor = 4,
	Debt = 5,
	Rival = 6,
	Enemy = 7,
	Other = 8
}
