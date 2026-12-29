using RealmForge.Shared.DTOs;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the catalogue of the public Homebrew.</summary>
	public static partial class UiText
	{
		///	<summary>The name of the catalogue in the menu, in the reader's language.</summary>
		public static string NavShowcase(LanguageCode lang) => T(lang, "Catalogo Homebrew", "Homebrew catalogue");

		///	<summary>The line under the title, in the reader's language.</summary>
		public static string ShowcaseSubtitle(LanguageCode lang) => T(lang, "Le creazioni pubbliche della comunità", "What the community made public");

		///	<summary>The name of an order of the catalogue, in the reader's language.</summary>
		public static string ShowcaseSortName(ShowcaseSort sort, LanguageCode lang) => sort switch
		{
			ShowcaseSort.Votes => T(lang, "Più votati", "Most voted"),
			ShowcaseSort.Uses => T(lang, "Più utilizzati", "Most used"),
			ShowcaseSort.Name => T(lang, "A-Z", "A-Z"),
			_ => T(lang, "Di tendenza", "Trending")
		};

		///	<summary>What an order of the catalogue looks at, in the reader's language.</summary>
		public static string ShowcaseSortHint(ShowcaseSort sort, LanguageCode lang) => sort switch
		{
			ShowcaseSort.Votes => T(lang, "Tutti i voti ricevuti", "All the votes received"),
			ShowcaseSort.Uses => T(lang, "Le campagne che li usano e le copie fatte da altri", "The campaigns that use them and the copies others made"),
			ShowcaseSort.Name => T(lang, "In ordine alfabetico", "In alphabetical order"),
			_ => T(lang, "I voti degli ultimi 30 giorni", "The votes of the last 30 days")
		};

		///	<summary>The placeholder of the search, in the reader's language.</summary>
		public static string ShowcaseSearch(LanguageCode lang) => T(lang, "Cerca per nome o autore", "Search by name or author");

		///	<summary>The choice "every kind", in the reader's language.</summary>
		public static string ShowcaseAllKinds(LanguageCode lang) => T(lang, "Tutti i tipi", "Every kind");

		///	<summary>The choice "both editions", in the reader's language.</summary>
		public static string ShowcaseAllEditions(LanguageCode lang) => T(lang, "Tutte le edizioni", "Both editions");

		///	<summary>How many entries match, in the reader's language.</summary>
		public static string ShowcaseCount(int count, LanguageCode lang) => count == 1 ? T(lang, "1 creazione", "1 entry") : T(lang, $"{count} creazioni", $"{count} entries");

		///	<summary>Nothing in the catalogue, or nothing that matches, in the reader's language.</summary>
		public static string ShowcaseEmpty(bool filtered, LanguageCode lang) => filtered
			? T(lang, "Nessuna creazione corrisponde ai filtri.", "Nothing matches the filters.")
			: T(lang, "Il catalogo è ancora vuoto: rendi pubblica una tua creazione per essere il primo.", "The catalogue is still empty: make something of yours public to be the first.");

		///	<summary>The author of an entry, in the reader's language.</summary>
		public static string ShowcaseBy(string author, LanguageCode lang) => T(lang, $"di {author}", $"by {author}");

		///	<summary>How many uses, in the reader's language.</summary>
		public static string ShowcaseUses(int count, LanguageCode lang) => count == 1 ? T(lang, "1 utilizzo", "1 use") : T(lang, $"{count} utilizzi", $"{count} uses");

		///	<summary>What the vote button does, in the reader's language.</summary>
		public static string ShowcaseVote(bool voted, LanguageCode lang) => voted ? T(lang, "Togli il voto", "Take the vote back") : T(lang, "Vota", "Vote");

		///	<summary>Why the vote button is off, in the reader's language.</summary>
		public static string ShowcaseCannotVote(bool mine, LanguageCode lang) => mine
			? T(lang, "È una tua creazione", "You made this")
			: T(lang, "Accedi per votare", "Sign in to vote");

		///	<summary>The text "Previous", in the reader's language.</summary>
		public static string ShowcasePrevious(LanguageCode lang) => T(lang, "Precedenti", "Previous");

		///	<summary>The text "Next", in the reader's language.</summary>
		public static string ShowcaseNext(LanguageCode lang) => T(lang, "Successive", "Next");

		///	<summary>The page and how many there are, in the reader's language.</summary>
		public static string ShowcasePage(int page, int pages, LanguageCode lang) => T(lang, $"Pagina {page} di {pages}", $"Page {page} of {pages}");

		///	<summary>The catalogue could not be read, in the reader's language.</summary>
		public static string ShowcaseFailed(LanguageCode lang) => T(lang, "Il catalogo non è raggiungibile: riprova tra poco.", "The catalogue cannot be reached: try again soon.");
	}
}
