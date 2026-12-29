using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the scenes the masters prepare.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Scenes", in the reader's language.</summary>
		public static string CampaignTabScenes(LanguageCode lang) => T(lang, "Scene", "Scenes");

		///	<summary>What a scene is, in the reader's language.</summary>
		public static string ScenesHint(LanguageCode lang) => T(lang,
			"Prepara prima della sessione cosa va al tavolo insieme: mappa, handout, incontro e suoni. Al momento giusto parte tutto con un tocco. Le vedono solo i master.",
			"Prepare before the session what goes on the table together: map, handout, encounter and sounds. When the time comes it all starts with one tap. Only the masters see them.");

		///	<summary>The text "New scene", in the reader's language.</summary>
		public static string SceneNew(LanguageCode lang) => T(lang, "Nuova scena", "New scene");

		///	<summary>The text "No scenes yet.", in the reader's language.</summary>
		public static string ScenesEmpty(LanguageCode lang) => T(lang, "Ancora nessuna scena.", "No scenes yet.");

		///	<summary>The label "Name", in the reader's language.</summary>
		public static string SceneName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>An example of a name, in the reader's language.</summary>
		public static string SceneNamePlaceholder(LanguageCode lang) => T(lang, "L'agguato al ponte", "The ambush at the bridge");

		///	<summary>The label of a part of the scene, in the reader's language.</summary>
		public static string ScenePart(SceneStep part, LanguageCode lang) => part switch
		{
			SceneStep.Map => T(lang, "Mappa", "Map"),
			SceneStep.Handout or SceneStep.FullHandout => T(lang, "Handout", "Handout"),
			SceneStep.Encounter => T(lang, "Incontro", "Encounter"),
			_ => T(lang, "Suoni", "Sounds")
		};

		///	<summary>The choice "none" of a part of the scene, in the reader's language.</summary>
		public static string SceneNone(LanguageCode lang) => T(lang, "Nessuno", "None");

		///	<summary>The handout in place of the map, in the reader's language.</summary>
		public static string SceneHandoutFull(LanguageCode lang) => T(lang, "Mostralo a tutto schermo al posto della mappa", "Show it full screen in place of the map");

		///	<summary>An encounter needs a map, in the reader's language.</summary>
		public static string SceneEncounterNeedsMap(LanguageCode lang) => T(lang, "Scegli prima una mappa: l'incontro parte lì.", "Pick a map first: the encounter starts there.");

		///	<summary>The label "Note for the masters", in the reader's language.</summary>
		public static string SceneNote(LanguageCode lang) => T(lang, "Appunti per i master", "Notes for the masters");

		///	<summary>The text "Start", in the reader's language.</summary>
		public static string SceneStart(LanguageCode lang) => T(lang, "Avvia", "Start");

		///	<summary>The scene started, or what did not, in the reader's language.</summary>
		public static string SceneStarted(string name, IReadOnlyCollection<SceneStep> failed, LanguageCode lang) => failed.Count == 0
			? T(lang, $"«{name}» è al tavolo.", $"\"{name}\" is on the table.")
			: T(lang, $"«{name}»: non è partito {string.Join(", ", failed.Select(f => ScenePart(f, lang).ToLowerInvariant()))}. Forse è stato eliminato.",
				$"\"{name}\": {string.Join(", ", failed.Select(f => ScenePart(f, lang).ToLowerInvariant()))} did not start. Maybe it was deleted.");

		///	<summary>A part of the scene deleted from the campaign, in the reader's language.</summary>
		public static string SceneGone(LanguageCode lang) => T(lang, "eliminato", "deleted");

		///	<summary>What a scene needs, in the reader's language.</summary>
		public static string SceneInvalid(LanguageCode lang) => T(lang, "Servono un nome e almeno una cosa da avviare.", "It needs a name and at least one thing to start.");

		///	<summary>The confirmation to take a scene away, in the reader's language.</summary>
		public static string SceneDeleteConfirm(string name, LanguageCode lang) => T(lang, $"Elimini la scena «{name}»? Mappa, handout e incontro restano.", $"Delete the scene \"{name}\"? Map, handout and encounter stay.");

		///	<summary>The text "Move up" or "Move down", in the reader's language.</summary>
		public static string SceneMove(bool up, LanguageCode lang) => up ? T(lang, "Sposta su", "Move up") : T(lang, "Sposta giù", "Move down");
	}
}
