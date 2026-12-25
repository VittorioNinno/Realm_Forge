using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A campaign in the list of the current user: their role, how many people and characters, and (for masters and
	///	co-masters) the entries waiting for approval.
	///	</summary>
	public record CampaignSummaryDto(
		Guid Id,
		string Name,
		RulesetVersion? Ruleset,
		CampaignRole MyRole,
		int Members,
		int Characters,
		int PendingContents,
		DateTimeOffset UpdatedAt,
		DateTimeOffset? TableOpenedAt = null,

		//	The account's tutorial campaign
		bool IsTutorial = false);

	///	<summary>
	///	A campaign whose virtual tabletop is open now: who opened it and when. Mine: the account itself opened it.
	///	</summary>
	public record CampaignLiveTableDto(Guid CampaignId, string CampaignName, DateTimeOffset OpenedAt, string OpenedBy, bool Mine);

	///	<summary>The Obsidian vault of a campaign: its files (notes and pictures), how big, when last uploaded.</summary>
	public record VaultIndexDto(List<VaultEntryDto> Files, int Notes, int Images, long Bytes, DateTimeOffset? UpdatedAt);

	///	<summary>A file of a campaign's vault: its path, whether it is a note or a picture, and its size in bytes.</summary>
	public record VaultEntryDto(string Path, bool IsNote, int Size);

	///	<summary>A note of the vault opened for reading: its path, its Markdown text and when it last changed.</summary>
	public record VaultNoteDto(string Path, string Text, DateTimeOffset UpdatedAt);

	///	<summary>A note found by a search (a piece of its text around the words) or linking to another.</summary>
	public record VaultHitDto(string Path, string? Snippet);

	///	<summary>Files of a vault sent together: a note with its Text, a picture with its bytes in Base64.</summary>
	public class VaultUploadDto
	{
		//	The files sent
		public List<VaultUploadFileDto> Files { get; set; } = new();
	}

	///	<summary>One file of a vault upload: its path, and the text of a note or the Base64 bytes of a picture.</summary>
	public class VaultUploadFileDto
	{
		//	The path of the file in the vault ("NPC/Strahd.md")
		public string Path { get; set; } = string.Empty;

		//	The text of a note
		public string? Text { get; set; }

		//	The bytes of a picture, in Base64
		public string? Base64 { get; set; }
	}

	///	<summary>A device linked as table screen; Key (the link's secret) only when just made, never again.</summary>
	public record TableScreenLinkDto(Guid Id, DateTimeOffset CreatedAt, string? Key = null);

	///	<summary>Where a table-screen link leads.</summary>
	public record TableScreenTargetDto(Guid CampaignId, string CampaignName);

	///	<summary>
	///	An invitation the current user received (accept or decline).
	///	</summary>
	public record CampaignInvitationDto(Guid Id, Guid CampaignId, string CampaignName, CampaignRole Role, string InvitedBy, DateTimeOffset CreatedAt);

	///	<summary>
	///	A member as the others see them: the nickname (never the e-mail address).
	///	</summary>
	public record CampaignMemberDto(string UserId, string Name, CampaignRole Role, bool IsMe, DateTimeOffset JoinedAt, string Color = PlayerColors.Master);

	///	<summary>
	///	An invitation sent and not answered yet (shown to masters and co-masters).
	///	</summary>
	public record CampaignPendingInviteDto(Guid Id, string Name, CampaignRole Role, string InvitedBy, DateTimeOffset CreatedAt);

	///	<summary>
	///	A character taking part in the campaign. CanOpen: the owner, masters and co-masters open the sheet; CanEdit:
	///	masters and co-masters change the character itself, not only a view of it.
	///	</summary>
	public record CampaignCharacterDto(CharacterSummaryDto Character, string OwnerId, string OwnerName, bool IsMine, bool CanOpen, bool CanEdit, bool CanRemove,
		bool Active = true);

	///	<summary>Whether a character of the campaign takes part in the table or sits out.</summary>
	public class CampaignCharacterActiveDto
	{
		//	Whether the character takes part in the table
		public bool Active { get; set; }
	}

	///	<summary>
	///	A Homebrew entry shared with the campaign. Kind: species, subspecies, class, subclass, background, feat, spell,
	///	equipment; Link: the client route of its page.
	///	</summary>
	public record CampaignContentDto(
		Guid EntityId,
		string Kind,
		string Name,
		string Link,
		CampaignContentStatus Status,
		string SharedById,
		string SharedBy,
		CampaignRole? SharedByRole,
		DateTimeOffset CreatedAt,
		bool CanRemove,
		bool CanReview);

	///	<summary>
	///	Everything the campaign page shows, with what the current user is allowed to do.
	///	</summary>
	public record CampaignDetailDto(
		Guid Id,
		string Name,
		string Description,
		RulesetVersion? Ruleset,
		CampaignRole MyRole,
		string? InviteCode,
		List<CampaignMemberDto> Members,
		List<CampaignPendingInviteDto> Invites,
		List<CampaignCharacterDto> Characters,
		List<CampaignContentDto> Contents,
		DateTimeOffset CreatedAt,
		DateTimeOffset UpdatedAt,
		CampaignLiveTableDto? Table = null,

		//	The account's tutorial campaign: nobody else joins (no invites, no link)
		bool IsTutorial = false);

	///	<summary>A campaign as it is created or changed: its name, description and edition.</summary>
	public class SaveCampaignDto
	{
		//	The name of the campaign
		public string Name { get; set; } = string.Empty;

		//	The description (Markdown)
		public string? Description { get; set; }

		//	The edition of its characters; null for any
		public RulesetVersion? Ruleset { get; set; }
	}

	///	<summary>An invitation sent to an account by e-mail, with the role it will have.</summary>
	public class CampaignInviteRequestDto
	{
		//	The e-mail address of the account to invite
		public string Email { get; set; } = string.Empty;

		//	The role it will have
		public CampaignRole Role { get; set; } = CampaignRole.Player;
	}

	///	<summary>The new role a master gives a member.</summary>
	public class CampaignRoleRequestDto
	{
		//	The new role
		public CampaignRole Role { get; set; }
	}

	///	<summary>The character brought to the campaign.</summary>
	public class CampaignCharacterRequestDto
	{
		//	The character
		public Guid CharacterId { get; set; }
	}

	///	<summary>The Homebrew entry shared with the campaign.</summary>
	public class CampaignContentRequestDto
	{
		//	The Homebrew entry
		public Guid EntityId { get; set; }
	}

	///	<summary>The code of an invite link, used to join the campaign.</summary>
	public class CampaignJoinRequestDto
	{
		//	The code of the link
		public string Code { get; set; } = string.Empty;
	}

	///	<summary>
	///	What an invite link shows before joining.
	///	</summary>
	public record CampaignJoinPreviewDto(Guid Id, string Name, RulesetVersion? Ruleset, int Members, bool AlreadyMember);

	///	<summary>
	///	One reason a character cannot join: Kind and Name of the Homebrew entry (null for the edition), Ruleset of the
	///	character or of the entry when the edition is the problem.
	///	</summary>
	public record CampaignCheckIssueDto(CampaignCheckIssue Issue, string? Kind, string? Name, RulesetVersion? Ruleset, Guid? EntityId = null);

	///	<summary>Whether a character can join the campaign, and the issues that stop it or need attention.</summary>
	public record CampaignCharacterCheckDto(bool Ok, List<CampaignCheckIssueDto> Issues);

	///	<summary>
	///	A campaign note (Markdown). Author: nickname; CanEdit/CanDelete: what the reader may do.
	///	</summary>
	public record CampaignNoteDto(Guid Id, CampaignNoteKind Kind, string Title, string Body, string AuthorId, string Author, bool IsMine,
		DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, bool CanEdit, bool CanDelete, string? Secret = null);

	///	<summary>A campaign note as it is created or changed: its kind, title, Markdown body and the masters' secrets.</summary>
	public class SaveCampaignNoteDto
	{
		//	Who reads the note: its author only, the masters, or the whole table in the journal
		public CampaignNoteKind Kind { get; set; } = CampaignNoteKind.Journal;

		//	The title
		public string Title { get; set; } = string.Empty;

		//	The text (Markdown)
		public string Body { get; set; } = string.Empty;
		//	The masters' secrets (journal pages; only who runs the table)
		public string? Secret { get; set; }
	}

	///	<summary>
	///	Something of the campaign a note can mention with @: a character, an NPC, a shop, a faction, a handout, a map
	///	(masters), a page of the journal. In the text: @[Name](kind:id).
	///	</summary>
	public record MentionDto(string Kind, Guid Id, string Name);

	///	<summary>
	///	A Homebrew entry of the current user that could be shared with a campaign.
	///	</summary>
	public record ShareableEntryDto(Guid EntityId, string Kind, string Name, RulesetVersion Ruleset);
}

namespace RealmForge.Shared.DTOs
{
	///	<summary>The account's tutorial campaign (null: not made yet) and whether it is hidden from the list.</summary>
	public record TutorialStateDto(Guid? CampaignId, bool Hidden);

	///	<summary>Whether the tutorial campaign is hidden from the account's lists.</summary>
	public class TutorialHiddenDto
	{
		//	Whether it is hidden
		public bool Hidden { get; set; }
	}
}
