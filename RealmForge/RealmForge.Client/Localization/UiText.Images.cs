using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the Images page and of the image pickers (tokens, monster and NPC portraits), in Italian and English.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The title "Images", in the reader's language.</summary>
		public static string ImagesTitle(LanguageCode lang) => T(lang, "Immagini", "Images");

		///	<summary>The subtitle "Portraits for tokens, monsters and NPCs", in the reader's language.</summary>
		public static string ImagesSubtitle(LanguageCode lang) => T(lang, "Ritratti per segnalini, mostri e PNG", "Portraits for tokens, monsters and NPCs");

		///	<summary>The text "Sign in to upload your images.", in the reader's language.</summary>
		public static string ImagesSignIn(LanguageCode lang) => T(lang, "Accedi per caricare le tue immagini.", "Sign in to upload your images.");

		///	<summary>
		///	The text of an empty list "No images. Upload one: use it for the tokens of the virtual tabletop and as…",
		///	in the reader's language.
		///	</summary>
		public static string ImagesEmpty(LanguageCode lang) => T(lang,
			"Nessuna immagine. Caricane una: la puoi usare per i segnalini del tavolo virtuale e come ritratto di un mostro o di un PNG.",
			"No images. Upload one: use it for the tokens of the virtual tabletop and as the portrait of a monster or an NPC.");

		///	<summary>The text "Upload images", in the reader's language.</summary>
		public static string ImageUpload(LanguageCode lang) => T(lang, "Carica immagini", "Upload images");

		///	<summary>The text "Name", in the reader's language.</summary>
		public static string ImageName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The text "None", in the reader's language.</summary>
		public static string ImageNone(LanguageCode lang) => T(lang, "Nessuna", "None");

		///	<summary>The text "Image not uploaded: use a JPEG, PNG or WebP.", in the reader's language.</summary>
		public static string ImageTooLarge(LanguageCode lang) => T(lang, "Immagine non caricata: usa un JPEG, PNG o WebP.", "Image not uploaded: use a JPEG, PNG or WebP.");

		///	<summary>The text "Use it for a monster or an NPC…", in the reader's language.</summary>
		public static string ImageAssign(LanguageCode lang) => T(lang, "Usala per un mostro o un PNG…", "Use it for a monster or an NPC…");

		///	<summary>The text "Image", in the reader's language.</summary>
		public static string ImagePick(LanguageCode lang) => T(lang, "Immagine", "Image");

		///	<summary>The text "Current image", in the reader's language.</summary>
		public static string ImageCurrent(LanguageCode lang) => T(lang, "Immagine attuale", "Current image");

		///	<summary>The text "Add image", in the reader's language.</summary>
		public static string ImageAdd(LanguageCode lang) => T(lang, "Aggiungi immagine", "Add image");

		///	<summary>The text "Art", in the reader's language.</summary>
		public static string ToolArt(LanguageCode lang) => T(lang, "Immagine", "Art");
	}
}
