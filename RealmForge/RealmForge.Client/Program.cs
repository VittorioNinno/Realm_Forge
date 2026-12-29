using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RealmForge.Client;
using Microsoft.AspNetCore.Components.Authorization;
using RealmForge.Client.Services;

namespace RealmForge.Client
{
	///	<summary>
	///	Blazor WebAssembly entry point: HttpClient pipeline (error banner, bearer token and refresh),
	///	authentication state, data services and the saved UI language.
	///	</summary>
	public class Program
	{
		///	<summary>Builds and runs the client: the root components, the HTTP clients and handlers, and the services.</summary>
		public static async Task Main(string[] args)
		{
			var builder = WebAssemblyHostBuilder.CreateDefault(args);

			builder.RootComponents.Add<App>("#app");
			builder.RootComponents.Add<HeadOutlet>("head::after");

			//	API base URL comes from wwwroot/appsettings*.json, falling back to the client's own origin (hosted deployment)
			var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;

			//	Failed API calls are reported to ApiErrorState and shown by the layout banner
			//	Pipeline: ApiErrorHandler (reports final failures) -> TableScreenHandler (the table screen's calls) -> AuthHeaderHandler (bearer token + refresh) -> network
			builder.Services.AddScoped<ApiErrorState>();
			builder.Services.AddScoped<TokenStore>();
			builder.Services.AddScoped(sp => new HttpClient(new ApiErrorHandler(sp.GetRequiredService<ApiErrorState>())
			{
				InnerHandler = new TableScreenHandler
				{
					InnerHandler = new AuthHeaderHandler(sp.GetRequiredService<TokenStore>())
					{
						InnerHandler = new HttpClientHandler()
					}
				}
			})
			{
				BaseAddress = new Uri(apiBaseUrl)
			});

			//	Authentication state for AuthorizeView and the account page
			builder.Services.AddAuthorizationCore();
			builder.Services.AddCascadingAuthenticationState();
			builder.Services.AddScoped<AuthService>();
			builder.Services.AddScoped<PasskeyService>();
			builder.Services.AddScoped<CrossTabService>();
			builder.Services.AddScoped<TokenAuthenticationStateProvider>();
			builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<TokenAuthenticationStateProvider>());

			//	API data management service
			builder.Services.AddScoped<SpeciesDataService>();
			builder.Services.AddScoped<SubspeciesDataService>();
			builder.Services.AddScoped<FeatDataService>();
			builder.Services.AddScoped<BackgroundDataService>();
			builder.Services.AddScoped<SpellDataService>();
			builder.Services.AddScoped<ClassDataService>();
			builder.Services.AddScoped<EquipmentDataService>();
			builder.Services.AddScoped<MagicItemDataService>();
			builder.Services.AddScoped<MonsterDataService>();
			builder.Services.AddScoped<ImageDataService>();
			builder.Services.AddScoped<RuleModuleDataService>();
			builder.Services.AddScoped<WrappedDataService>();
			builder.Services.AddScoped<TutorialDataService>();
			builder.Services.AddScoped<BondDataService>();
			builder.Services.AddScoped<BoardDataService>();
			builder.Services.AddScoped<RandomTableDataService>();
			builder.Services.AddScoped<EncounterDataService>();
			builder.Services.AddScoped<CampaignDataService>();
			builder.Services.AddScoped<TableReadingService>();
			builder.Services.AddScoped<TransferDataService>();
			builder.Services.AddScoped<LiveTableService>();
			builder.Services.AddScoped<TrashDataService>();
			builder.Services.AddScoped<CharacterDataService>();
			builder.Services.AddScoped<HeroDataService>();
			builder.Services.AddScoped<ShareDataService>();
			builder.Services.AddScoped<AdminDataService>();

			//	Rules glossary: kept in memory for the whole session, it also links the terms in the other modules
			builder.Services.AddScoped<GlossaryService>();
			builder.Services.AddScoped<PinService>();
			builder.Services.AddScoped<SiteTourService>();
			builder.Services.AddScoped<Dice3dService>();
			builder.Services.AddScoped<AchievementDataService>();
			builder.Services.AddScoped<VaultDataService>();
			builder.Services.AddScoped<LoreDataService>();
			builder.Services.AddScoped<BackstoryChatService>();

			//	UI language state management service
			builder.Services.AddSingleton<LanguageStateService>();

			var host = builder.Build();

			//	Restore the saved UI language before the first render (no flash of the default language)
			await host.Services.GetRequiredService<LanguageStateService>().InitializeAsync();

			await host.RunAsync();
		}
	}
}