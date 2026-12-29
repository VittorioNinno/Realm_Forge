using RealmForge.Shared.Enums;

namespace RealmForge.Shared.DTOs
{
	///	<summary>How the catalogue of the public Homebrew is ordered.</summary>
	public enum ShowcaseSort
	{
		Trending = 0,
		Votes = 1,
		Uses = 2,
		Name = 3
	}

	///	<summary>
	///	A public Homebrew entry in the catalogue: its author, its votes (Recent: of the last thirty days), how many campaigns
	///	and copies of other people use it, and whether the reader voted for it or wrote it.
	///	</summary>
	public record ShowcaseEntryDto(Guid Id, string Kind, string Name, string Link, RulesetVersion Ruleset, string Author, int Votes, int Recent, int Uses, bool Voted, bool IsMine);

	///	<summary>A page of the catalogue, with how many entries match and how many there are of each kind.</summary>
	public record ShowcasePageDto(List<ShowcaseEntryDto> Items, int Total, Dictionary<string, int> Kinds);

	///	<summary>The votes of an entry after the reader's own.</summary>
	public record ShowcaseVoteDto(int Votes, bool Voted, bool IsMine);

	///	<summary>The order of the catalogue: the same everywhere, so that two entries never swap places between two pages.</summary>
	public static class ShowcaseRules
	{
		//	The entries of a page
		public const int PageSize = 24;

		//	How far back the votes of the trending ones go
		public static readonly TimeSpan TrendingSpan = TimeSpan.FromDays(30);

		///	<summary>The entries in the order asked for; ties go to the most voted, the most used, then by name.</summary>
		public static IEnumerable<ShowcaseEntryDto> Order(IEnumerable<ShowcaseEntryDto> entries, ShowcaseSort sort)
		{
			var ordered = sort switch
			{
				ShowcaseSort.Votes => entries.OrderByDescending(e => e.Votes).ThenByDescending(e => e.Uses),
				ShowcaseSort.Uses => entries.OrderByDescending(e => e.Uses).ThenByDescending(e => e.Votes),
				ShowcaseSort.Name => entries.OrderBy(e => 0),
				_ => entries.OrderByDescending(e => e.Recent).ThenByDescending(e => e.Votes).ThenByDescending(e => e.Uses)
			};
			return ordered.ThenBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(e => e.Id);
		}
	}
}
