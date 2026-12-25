using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the soundboard of the table.</summary>
	public static partial class UiText
	{
		///	<summary>The text "Soundboard", in the reader's language.</summary>
		public static string VttToolSounds(LanguageCode lang) => T(lang, "Soundboard", "Soundboard");

		///	<summary>
		///	The hint "Tracks loop and stay in time for the whole table; effects play once.", in the reader's
		///	language.
		///	</summary>
		public static string SoundsHint(LanguageCode lang) => T(lang,
			"Le tracce vanno in loop e restano sincronizzate per tutto il tavolo; gli effetti suonano una volta.",
			"Tracks loop and stay in time for the whole table; effects play once.");

		///	<summary>The text "Name (e.g. Rain in the tavern)", in the reader's language.</summary>
		public static string SoundName(LanguageCode lang) => T(lang, "Nome (es. Pioggia in taverna)", "Name (e.g. Rain in the tavern)");

		///	<summary>The text "Audio", in the reader's language.</summary>
		public static string CampaignTabAudio(LanguageCode lang) => T(lang, "Audio", "Audio");

		///	<summary>The text "Audio and sounds", in the reader's language.</summary>
		public static string SoundsKicker(LanguageCode lang) => T(lang, "Audio e suoni", "Audio and sounds");

		///	<summary>
		///	The hint "Prepare tracks, effects and sound scenes here: at the table you find them…", in the reader's
		///	language.
		///	</summary>
		public static string SoundsPageHint(LanguageCode lang) => T(lang,
			"Prepara qui tracce, effetti e scene sonore: al tavolo li trovi pronti nella soundboard. L'ascolto da questa pagina resta sul tuo dispositivo.",
			"Prepare tracks, effects and sound scenes here: at the table you find them ready in the soundboard. Listening from this page stays on your device.");

		///	<summary>The text "Link (https)", in the reader's language.</summary>
		public static string SoundSourceLink(LanguageCode lang) => T(lang, "Link (https)", "Link (https)");

		///	<summary>The text "Local file", in the reader's language.</summary>
		public static string SoundSourceFile(LanguageCode lang) => T(lang, "File locale", "Local file");

		///	<summary>The text "Choose an audio file (.mp3, .ogg, .m4a, .wav)", in the reader's language.</summary>
		public static string SoundFilePick(LanguageCode lang) => T(lang, "Scegli un file audio (.mp3, .ogg, .m4a, .wav)", "Choose an audio file (.mp3, .ogg, .m4a, .wav)");

		///	<summary>
		///	The text "Up to 4 MB a file · {used} of {max} MB used", with used and max, in the reader's language.
		///	</summary>
		public static string SoundFileLimits(string used, string max, LanguageCode lang) => T(lang, $"Fino a 4 MB per file · usati {used} di {max} MB", $"Up to 4 MB a file · {used} of {max} MB used");

		///	<summary>The text "The file is over 4 MB.", in the reader's language.</summary>
		public static string SoundFileTooBig(LanguageCode lang) => T(lang, "Il file supera i 4 MB.", "The file is over 4 MB.");

		///	<summary>
		///	The text "The audio files of the campaign would pass 30 MB: remove some first.", in the reader's
		///	language.
		///	</summary>
		public static string SoundFileNoRoom(LanguageCode lang) => T(lang, "I file audio della campagna supererebbero i 30 MB: rimuovine qualcuno.", "The audio files of the campaign would pass 30 MB: remove some first.");

		///	<summary>
		///	The text "Choose an mp3, ogg, m4a or wav file and give it a name.", in the reader's language.
		///	</summary>
		public static string SoundFileInvalid(LanguageCode lang) => T(lang, "Scegli un file mp3, ogg, m4a o wav e dagli un nome.", "Choose an mp3, ogg, m4a or wav file and give it a name.");

		///	<summary>The text "Uploading…", in the reader's language.</summary>
		public static string SoundUploading(LanguageCode lang) => T(lang, "Caricamento…", "Uploading…");

		///	<summary>The text "Playback mode", in the reader's language.</summary>
		public static string SoundMode(LanguageCode lang) => T(lang, "Modalità di riproduzione", "Playback mode");

		///	<summary>The text "Track (loop)", in the reader's language.</summary>
		public static string SoundModeLoop(LanguageCode lang) => T(lang, "Traccia (loop)", "Track (loop)");

		///	<summary>The text "Effect (1×)", in the reader's language.</summary>
		public static string SoundModeOnce(LanguageCode lang) => T(lang, "Effetto (1×)", "Effect (1×)");

		///	<summary>The text "Loop", in the reader's language.</summary>
		public static string SoundBadgeLoop(LanguageCode lang) => T(lang, "Loop", "Loop");

		///	<summary>The text "Effect 1×", in the reader's language.</summary>
		public static string SoundBadgeOnce(LanguageCode lang) => T(lang, "Effetto 1×", "Effect 1×");

		///	<summary>The text "Link", in the reader's language.</summary>
		public static string SoundFromLink(LanguageCode lang) => T(lang, "Link", "Link");

		///	<summary>The text "File", in the reader's language.</summary>
		public static string SoundFromFile(LanguageCode lang) => T(lang, "File", "File");

		///	<summary>The title "No sounds yet.", in the reader's language.</summary>
		public static string SoundsEmptyTitle(LanguageCode lang) => T(lang, "Nessun suono ancora.", "No sounds yet.");

		///	<summary>The text "{n} tracks (loop)", with n, in the reader's language.</summary>
		public static string SoundTracksCount(int n, LanguageCode lang) => T(lang, n == 1 ? "1 traccia (loop)" : $"{n} tracce (loop)", n == 1 ? "1 track (loop)" : $"{n} tracks (loop)");

		///	<summary>The text "{n} effects (1×)", with n, in the reader's language.</summary>
		public static string SoundEffectsCount(int n, LanguageCode lang) => T(lang, n == 1 ? "1 effetto (1×)" : $"{n} effetti (1×)", n == 1 ? "1 effect (1×)" : $"{n} effects (1×)");

		///	<summary>The title "Add to the soundboard", in the reader's language.</summary>
		public static string SoundAddTitle(LanguageCode lang) => T(lang, "Aggiungi alla soundboard", "Add to the soundboard");

		///	<summary>The text of each value of filter, in the reader's language.</summary>
		public static string SoundFilter(string filter, LanguageCode lang) => filter switch
		{
			"loop" => T(lang, "Tracce (loop)", "Tracks (loop)"),
			"once" => T(lang, "Effetti (1×)", "Effects (1×)"),
			_ => T(lang, "Tutti", "All")
		};

		///	<summary>The text "Search a sound…", in the reader's language.</summary>
		public static string SoundSearch(LanguageCode lang) => T(lang, "Cerca suono…", "Search a sound…");

		///	<summary>The text "Stop all", in the reader's language.</summary>
		public static string SoundStopAll(LanguageCode lang) => T(lang, "Ferma tutto", "Stop all");

		///	<summary>The text "No sound with this filter.", in the reader's language.</summary>
		public static string SoundsNoneHere(LanguageCode lang) => T(lang, "Nessun suono con questo filtro.", "No sound with this filter.");

		///	<summary>The text "Listen here", in the reader's language.</summary>
		public static string SoundPreview(LanguageCode lang) => T(lang, "Ascolta qui", "Listen here");

		///	<summary>The text "Stop listening", in the reader's language.</summary>
		public static string SoundPreviewStop(LanguageCode lang) => T(lang, "Ferma l'ascolto", "Stop listening");

		///	<summary>The text "Audio link (https)", in the reader's language.</summary>
		public static string SoundUrl(LanguageCode lang) => T(lang, "Link audio (https)", "Audio link (https)");

		///	<summary>The text "Effect (once)", in the reader's language.</summary>
		public static string SoundEffect(LanguageCode lang) => T(lang, "Effetto (una volta)", "Effect (once)");

		///	<summary>The text "Volume", in the reader's language.</summary>
		public static string SoundVolume(LanguageCode lang) => T(lang, "Volume", "Volume");

		///	<summary>The text "Add sound", in the reader's language.</summary>
		public static string SoundAdd(LanguageCode lang) => T(lang, "Aggiungi suono", "Add sound");

		///	<summary>The text "Tracks", in the reader's language.</summary>
		public static string SoundTracks(LanguageCode lang) => T(lang, "Tracce", "Tracks");

		///	<summary>The text "Effects", in the reader's language.</summary>
		public static string SoundEffects(LanguageCode lang) => T(lang, "Effetti", "Effects");

		///	<summary>The text "Sound scenes", in the reader's language.</summary>
		public static string SoundScenes(LanguageCode lang) => T(lang, "Scene sonore", "Sound scenes");

		///	<summary>
		///	The hint "A scene starts a track, up to four ambience loops (rain, crowd, fire) and an…", in the reader's
		///	language.
		///	</summary>
		public static string SoundScenesHint(LanguageCode lang) => T(lang,
			"Una scena avvia insieme una traccia, fino a quattro loop d'ambiente (pioggia, folla, fuoco) e un effetto iniziale; collegata a una mappa, parte quando la mostri ai giocatori.",
			"A scene starts a track, up to four ambience loops (rain, crowd, fire) and an opening effect together; tied to a map, it starts when you show that map to the players.");

		///	<summary>The text "New scene", in the reader's language.</summary>
		public static string SoundSceneNew(LanguageCode lang) => T(lang, "Nuova scena", "New scene");

		///	<summary>The text "Scene name (e.g. Tavern in the rain)", in the reader's language.</summary>
		public static string SoundSceneName(LanguageCode lang) => T(lang, "Nome della scena (es. Taverna sotto la pioggia)", "Scene name (e.g. Tavern in the rain)");

		///	<summary>The text "None", in the reader's language.</summary>
		public static string SoundSceneNone(LanguageCode lang) => T(lang, "Nessuna", "None");

		///	<summary>The text "Ambience loops (up to {max})", with max, in the reader's language.</summary>
		public static string SoundSceneLayers(int max, LanguageCode lang) => T(lang, $"Loop d'ambiente (fino a {max})", $"Ambience loops (up to {max})");

		///	<summary>The text "Effect at the start", in the reader's language.</summary>
		public static string SoundSceneCue(LanguageCode lang) => T(lang, "Effetto all'avvio", "Effect at the start");

		///	<summary>The text "Start when I show this map", in the reader's language.</summary>
		public static string SoundSceneOnMap(LanguageCode lang) => T(lang, "Avvia quando mostro questa mappa", "Start when I show this map");

		///	<summary>The text "Starts with its map", in the reader's language.</summary>
		public static string SoundSceneMapLinked(LanguageCode lang) => T(lang, "Parte con la sua mappa", "Starts with its map");

		///	<summary>The text "Start the scene for everyone", in the reader's language.</summary>
		public static string SoundScenePlay(LanguageCode lang) => T(lang, "Avvia la scena per tutti", "Start the scene for everyone");

		///	<summary>The text "Name the scene and pick at least one sound.", in the reader's language.</summary>
		public static string SoundSceneInvalid(LanguageCode lang) => T(lang, "Dai un nome alla scena e scegli almeno un suono.", "Name the scene and pick at least one sound.");

		///	<summary>What a sound scene holds (track, loops, effect), in the reader's language.</summary>
		public static string SoundSceneSummary(bool track, int loops, bool cue, LanguageCode lang)
		{
			var parts = new List<string>();
			if (track)
			{
				parts.Add(T(lang, "traccia", "track"));
			}
			if (loops > 0)
			{
				parts.Add(T(lang, $"{loops} loop", loops == 1 ? "1 loop" : $"{loops} loops"));
			}
			if (cue)
			{
				parts.Add(T(lang, "effetto", "effect"));
			}
			return string.Join(" + ", parts);
		}

		///	<summary>The text "Play at the table", in the reader's language.</summary>
		public static string SoundPlay(LanguageCode lang) => T(lang, "Riproduci al tavolo", "Play at the table");

		///	<summary>The text "Silence", in the reader's language.</summary>
		public static string SoundStop(LanguageCode lang) => T(lang, "Silenzio", "Silence");

		///	<summary>
		///	The text of an empty list "Add a link or upload an audio file to build the soundboard.", in the reader's
		///	language.
		///	</summary>
		public static string SoundsEmpty(LanguageCode lang) => T(lang, "Aggiungi un link o carica un file audio per creare la soundboard.", "Add a link or upload an audio file to build the soundboard.");

		///	<summary>The text "A name and an https link are needed.", in the reader's language.</summary>
		public static string SoundInvalid(LanguageCode lang) => T(lang, "Servono un nome e un link https.", "A name and an https link are needed.");

		///	<summary>The text "Turn the table's sound on", in the reader's language.</summary>
		public static string SoundUnlock(LanguageCode lang) => T(lang, "Attiva l'audio del tavolo", "Turn the table's sound on");

		///	<summary>The text "Mute (only for you)", in the reader's language.</summary>
		public static string SoundMute(LanguageCode lang) => T(lang, "Silenzia (solo per te)", "Mute (only for you)");

		///	<summary>The text "Sound on", in the reader's language.</summary>
		public static string SoundUnmute(LanguageCode lang) => T(lang, "Riattiva l'audio", "Sound on");
	}
}
