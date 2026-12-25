using System.Net.Http.Json;

namespace RealmForge.Client.Services
{
	///	<summary>
	///	Reads the error answer of the API (ProblemDetails: title and detail), in one place for every client service. A body
	///	that is missing or not JSON gives an empty problem, so a refusal never throws while its reason is read.
	///	</summary>
	public static class ApiProblem
	{
		///	<summary>The title and the detail of a ProblemDetails answer; null fields when the answer has none.</summary>
		public sealed record Problem(string? Title, string? Detail);

		///	<summary>The problem in the answer, or an empty one when the body cannot be read.</summary>
		public static async Task<Problem> ReadAsync(HttpResponseMessage response)
		{
			try
			{
				var problem = await response.Content.ReadFromJsonAsync<Problem>();
				return new Problem(Clean(problem?.Title), Clean(problem?.Detail));
			}
			catch (Exception)
			{
				return new Problem(null, null);
			}
		}

		///	<summary>The title of the problem, or null when there is none.</summary>
		public static async Task<string?> TitleAsync(HttpResponseMessage response) => (await ReadAsync(response)).Title;

		private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text;
	}
}
