using RealmForge.Shared.Campaigns;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>
	///	Texts of the virtual tabletop of a campaign.
	///	</summary>
	public static partial class UiText
	{
		///	<summary>The text "Save", in the reader's language.</summary>
		public static string MapSave(LanguageCode lang) => T(lang, "Salva", "Save");

		///	<summary>The text "Zoom", in the reader's language.</summary>
		public static string MapZoom(LanguageCode lang) => T(lang, "Zoom", "Zoom");

		///	<summary>The text "New map", in the reader's language.</summary>
		public static string MapNew(LanguageCode lang) => T(lang, "Nuova mappa", "New map");

		///	<summary>The text "Map {number}", with number, in the reader's language.</summary>
		public static string MapDefaultName(int number, LanguageCode lang) => T(lang, $"Mappa {number}", $"Map {number}");

		///	<summary>
		///	The text "No maps yet: create one from a picture (a dungeon plan, a town, a…", in the reader's language.
		///	</summary>
		public static string MapEmptyMaster(LanguageCode lang) => T(lang,
			"Nessuna mappa: creane una con un'immagine (una pianta del dungeon, una città, un campo di battaglia) e mostrala al tavolo quando serve.",
			"No maps yet: create one from a picture (a dungeon plan, a town, a battlefield) and show it to the table when needed.");

		///	<summary>
		///	The text "The master has not shown any map yet. This page updates on its own.", in the reader's language.
		///	</summary>
		public static string MapEmptyPlayer(LanguageCode lang) => T(lang,
			"Il master non ha ancora mostrato nessuna mappa. Questa pagina si aggiorna da sola.",
			"The master has not shown any map yet. This page updates on its own.");

		///	<summary>The text "not shown", in the reader's language.</summary>
		public static string MapNotShown(LanguageCode lang) => T(lang, "non mostrata", "not shown");

		///	<summary>The text "Map and grid", in the reader's language.</summary>
		public static string MapSettings(LanguageCode lang) => T(lang, "Mappa e griglia", "Map and grid");

		///	<summary>The text "Name", in the reader's language.</summary>
		public static string MapName(LanguageCode lang) => T(lang, "Nome", "Name");

		///	<summary>The text "Cell (px)", in the reader's language.</summary>
		public static string MapGrid(LanguageCode lang) => T(lang, "Casella (px)", "Cell (px)");

		///	<summary>The text "Offset X", in the reader's language.</summary>
		public static string MapOffsetX(LanguageCode lang) => T(lang, "Scostamento X", "Offset X");

		///	<summary>The text "Offset Y", in the reader's language.</summary>
		public static string MapOffsetY(LanguageCode lang) => T(lang, "Scostamento Y", "Offset Y");

		///	<summary>The text "Show to the players", in the reader's language.</summary>
		public static string MapShown(LanguageCode lang) => T(lang, "Mostra ai giocatori", "Show to the players");

		///	<summary>The text "Add tokens", in the reader's language.</summary>
		public static string MapAddTokens(LanguageCode lang) => T(lang, "Aggiungi segnalini", "Add tokens");

		///	<summary>The text "Monster or NPC (e.g. Goblin)…", in the reader's language.</summary>
		public static string MapMonsterSearch(LanguageCode lang) => T(lang, "Mostro o PNG (es. Goblin)…", "Monster or NPC (e.g. Goblin)…");

		///	<summary>The hint "Marker name…", in the reader's language.</summary>
		public static string MapMarkerHint(LanguageCode lang) => T(lang, "Nome del segnalino…", "Marker name…");

		///	<summary>The text "Colour", in the reader's language.</summary>
		public static string MapColor(LanguageCode lang) => T(lang, "Colore", "Colour");

		///	<summary>The text "Size (cells)", in the reader's language.</summary>
		public static string MapTokenSize(LanguageCode lang) => T(lang, "Dimensione (caselle)", "Size (cells)");

		///	<summary>The text "Hidden from the players", in the reader's language.</summary>
		public static string MapTokenHidden(LanguageCode lang) => T(lang, "Nascosto ai giocatori", "Hidden from the players");

		///	<summary>
		///	The hint "Select a token to change its size, hide it or remove it; drag it to move it.", in the reader's
		///	language.
		///	</summary>
		public static string MapTokenHint(LanguageCode lang) => T(lang,
			"Seleziona un segnalino per cambiarne la dimensione, nasconderlo o toglierlo; trascinalo per spostarlo.",
			"Select a token to change its size, hide it or remove it; drag it to move it.");

		///	<summary>
		///	The hint "Drag your character's token to move it: the others see it move within a…", in the reader's
		///	language.
		///	</summary>
		public static string MapPlayerHint(LanguageCode lang) => T(lang,
			"Trascina il segnalino del tuo personaggio per muoverlo: gli altri lo vedono spostarsi in un paio di secondi.",
			"Drag your character's token to move it: the others see it move within a couple of seconds.");

		///	<summary>The text "Import a map file", in the reader's language.</summary>
		public static string MapImport(LanguageCode lang) => T(lang, "Importa file con muri", "Import file with walls");

		///	<summary>The text while a map file is read, in the reader's language.</summary>
		public static string MapImporting(LanguageCode lang) => T(lang, "Lettura…", "Reading…");

		///	<summary>What files can be imported, in the reader's language.</summary>
		public static string MapImportHint(LanguageCode lang) => T(lang,
			"File Universal VTT (.dd2vtt, .uvtt, .df2vtt) di Dungeondraft, DungeonFog e altri: immagine, griglia, muri, porte e luci",
			"Universal VTT files (.dd2vtt, .uvtt, .df2vtt) of Dungeondraft, DungeonFog and others: picture, grid, walls, doors and lights");

		///	<summary>What a map file holds, in the reader's language.</summary>
		public static string MapImportFound(int walls, int doors, int lights, LanguageCode lang) => T(lang,
			$"Dal file: {walls} caselle di muri, {doors} {(doors == 1 ? "porta" : "porte")}, {lights} {(lights == 1 ? "luce" : "luci")}. Potrai ritoccarle con gli strumenti del terreno.",
			$"From the file: {walls} wall cells, {doors} {(doors == 1 ? "door" : "doors")}, {lights} {(lights == 1 ? "light" : "lights")}. You can touch them up with the terrain tools.");

		///	<summary>The lights of the file on a dark map, in the reader's language.</summary>
		public static string MapImportLights(LanguageCode lang) => T(lang,
			"Mappa buia con le luci del file: ogni giocatore vede ciò che vede il suo personaggio", "Dark map with the lights of the file: each player sees what their character sees");

		///	<summary>The name of an imported door, in the reader's language.</summary>
		public static string MapImportDoor(LanguageCode lang) => T(lang, "Porta", "Door");

		///	<summary>The name of an imported light, in the reader's language.</summary>
		public static string MapImportLight(LanguageCode lang) => T(lang, "Luce", "Light");

		///	<summary>Why a map file could not be read, in the reader's language.</summary>
		public static string MapImportFailed(string? reason, LanguageCode lang) => reason switch
		{
			"size" => T(lang, "La mappa è troppo grande.", "The map is too large."),
			"picture" => T(lang, "Il browser non riesce ad aprire l'immagine dentro il file.", "The browser cannot open the picture inside the file."),
			_ => T(lang, "Non è un file Universal VTT leggibile.", "Not a readable Universal VTT file.")
		};

		///	<summary>The text "Choose the picture", in the reader's language.</summary>
		public static string MapPickImage(LanguageCode lang) => T(lang, "Scegli l'immagine", "Choose the picture");

		///	<summary>
		///	The hint "The picture is scaled down to 2048 px on its longer side. Once created,…", in the reader's
		///	language.
		///	</summary>
		public static string MapNewHint(LanguageCode lang) => T(lang,
			"L'immagine viene ridotta a 2048 px sul lato lungo. Dopo averla creata, regola la dimensione della casella finché la griglia combacia con quella della mappa.",
			"The picture is scaled down to 2048 px on its longer side. Once created, adjust the cell size until the grid matches the map's.");

		///	<summary>The text "The picture cannot be read or is too large.", in the reader's language.</summary>
		public static string MapImageTooLarge(LanguageCode lang) => T(lang, "Immagine non leggibile o troppo grande.", "The picture cannot be read or is too large.");

		///	<summary>The error "Saving failed, try again.", in the reader's language.</summary>
		public static string MapSaveFailed(LanguageCode lang) => T(lang, "Salvataggio non riuscito, riprova.", "Saving failed, try again.");

		///	<summary>The error "Move failed: the token goes back.", in the reader's language.</summary>
		public static string MapMoveFailed(LanguageCode lang) => T(lang, "Spostamento non riuscito: il segnalino torna dov'era.", "Move failed: the token goes back.");

		///	<summary>
		///	The confirmation "Delete the map “{name}” with all its tokens?", with name, in the reader's language.
		///	</summary>
		public static string MapDeleteConfirm(string name, LanguageCode lang) => T(lang,
			$"Eliminare la mappa «{name}» con tutti i suoi segnalini?", $"Delete the map “{name}” with all its tokens?");

		///	<summary>The text "Maps", in the reader's language.</summary>
		public static string CampaignTabMaps(LanguageCode lang) => T(lang, "Mappe", "Maps");

		///	<summary>The text "Grid", in the reader's language.</summary>
		public static string MapGridType(LanguageCode lang) => T(lang, "Griglia", "Grid");

		///	<summary>The name of each grid type, in the reader's language.</summary>
		public static string MapGridTypeName(GridType type, LanguageCode lang) => type switch
		{
			GridType.HexRows => T(lang, "Esagoni (a righe)", "Hexes (in rows)"),
			GridType.HexColumns => T(lang, "Esagoni (a colonne)", "Hexes (in columns)"),
			_ => T(lang, "Quadrati", "Squares")
		};

		///	<summary>
		///	The hint "Here you prepare maps and tokens away from the players' eyes. At the virtual…", in the reader's
		///	language.
		///	</summary>
		public static string MapPrepHint(LanguageCode lang) => T(lang,
			"Qui prepari mappe e segnalini lontano dagli occhi dei giocatori. Al tavolo virtuale scegli quale mappa mostrare.",
			"Here you prepare maps and tokens away from the players' eyes. At the virtual tabletop you choose which map to show.");

		///	<summary>The name of each token kind, in the reader's language.</summary>
		public static string TokenKindName(TokenKind kind, LanguageCode lang) => kind switch
		{
			TokenKind.Character => T(lang, "Personaggio", "Character"),
			TokenKind.Npc => T(lang, "PNG", "NPC"),
			TokenKind.Monster => T(lang, "Mostro", "Monster"),
			_ => T(lang, "Segnalino", "Marker")
		};

		///	<summary>The text "AC {value}", with value, in the reader's language.</summary>
		public static string TokenArmorClass(int value, LanguageCode lang) => T(lang, $"CA {value}", $"AC {value}");

		///	<summary>The text "HP {current}/{max}", with current, max and temp, in the reader's language.</summary>
		public static string TokenHitPoints(int current, int max, LanguageCode lang, int temp = 0) => T(lang, $"PF {current}/{max}", $"HP {current}/{max}") + TempHp(temp);

		//	Temporary hit points after the hit points: "12/15 +3" (nothing without them)
		public static string TempHp(int temp) => temp > 0 ? $" +{temp}" : string.Empty;

		///	<summary>The text "HP {max}", with max, in the reader's language.</summary>
		public static string TokenHitPointsMax(int max, LanguageCode lang) => T(lang, $"PF {max}", $"HP {max}");

		///	<summary>
		///	The text "Lv. {level} · {classLine}", with level and classLine, in the reader's language.
		///	</summary>
		public static string TokenLevel(int level, string classLine, LanguageCode lang) => T(lang, $"Liv. {level} · {classLine}", $"Lv. {level} · {classLine}");

		///	<summary>The text "Open the sheet", in the reader's language.</summary>
		public static string TokenOpenSheet(LanguageCode lang) => T(lang, "Apri la scheda", "Open the sheet");

		///	<summary>The text "Open the monster's page", in the reader's language.</summary>
		public static string TokenOpenMonster(LanguageCode lang) => T(lang, "Apri la scheda del mostro", "Open the monster's page");

		///	<summary>The text "Close", in the reader's language.</summary>
		public static string TokenClose(LanguageCode lang) => T(lang, "Chiudi", "Close");

		///	<summary>The title "Virtual tabletop", in the reader's language.</summary>
		public static string VttTitle(LanguageCode lang) => T(lang, "Tavolo virtuale", "Virtual tabletop");

		///	<summary>The text "Back to the campaign", in the reader's language.</summary>
		public static string VttBack(LanguageCode lang) => T(lang, "Torna alla campagna", "Back to the campaign");

		///	<summary>The text "Select and move tokens", in the reader's language.</summary>
		public static string VttToolSelect(LanguageCode lang) => T(lang, "Seleziona e sposta i segnalini", "Select and move tokens");

		///	<summary>The text "Move the view", in the reader's language.</summary>
		public static string VttToolPan(LanguageCode lang) => T(lang, "Sposta la vista", "Move the view");

		///	<summary>The text "Ruler", in the reader's language.</summary>
		public static string VttToolRuler(LanguageCode lang) => T(lang, "Righello", "Ruler");

		///	<summary>The text "Tokens and map", in the reader's language.</summary>
		public static string VttToolTokens(LanguageCode lang) => T(lang, "Segnalini e mappa", "Tokens and map");

		///	<summary>The text "Full screen", in the reader's language.</summary>
		public static string VttFullscreen(LanguageCode lang) => T(lang, "Schermo intero", "Full screen");

		///	<summary>The text "Fit to screen", in the reader's language.</summary>
		public static string VttFit(LanguageCode lang) => T(lang, "Adatta allo schermo", "Fit to screen");

		///	<summary>The text "Show to the players", in the reader's language.</summary>
		public static string VttDisplay(LanguageCode lang) => T(lang, "Mostra ai giocatori", "Show to the players");

		///	<summary>The text "Visible to the players", in the reader's language.</summary>
		public static string VttDisplayed(LanguageCode lang) => T(lang, "Visibile ai giocatori", "Visible to the players");

		///	<summary>The text "Prepare maps", in the reader's language.</summary>
		public static string VttPrepare(LanguageCode lang) => T(lang, "Prepara le mappe", "Prepare maps");

		///	<summary>The text "ft", in the reader's language.</summary>
		public static string VttUnit(LanguageCode lang) => T(lang, "m", "ft");

		///	<summary>The distance of one cell in the reader's unit: 1.5 metres or 5 feet.</summary>
		public static double VttPerCell(LanguageCode lang) => lang == LanguageCode.It ? 1.5 : 5;

		///	<summary>The text "Duplicate", in the reader's language.</summary>
		public static string MapDuplicate(LanguageCode lang) => T(lang, "Duplica", "Duplicate");

		///	<summary>The text "{name} (copy)", with name, in the reader's language.</summary>
		public static string MapCopyName(string name, LanguageCode lang) => T(lang, $"{name} (copia)", $"{name} (copy)");

		///	<summary>The text "Align the grid", in the reader's language.</summary>
		public static string MapCalibrate(LanguageCode lang) => T(lang, "Allinea la griglia", "Align the grid");

		///	<summary>
		///	The hint "Drag a box exactly over one cell drawn on the map, then save." when type == GridType.Square,
		///	else "Drag a box around one hexagon drawn on the map (flat side to flat side),…", with type, in the
		///	reader's language.
		///	</summary>
		public static string MapCalibrateHint(GridType type, LanguageCode lang) => type == GridType.Square
			? T(lang, "Trascina un riquadro esattamente sopra una casella disegnata sulla mappa, poi salva.",
				"Drag a box exactly over one cell drawn on the map, then save.")
			: T(lang, "Trascina un riquadro attorno a un esagono disegnato sulla mappa (da lato piatto a lato piatto), poi salva.",
				"Drag a box around one hexagon drawn on the map (flat side to flat side), then save.");

		///	<summary>The text "Spell area", in the reader's language.</summary>
		public static string VttToolArea(LanguageCode lang) => T(lang, "Area di un incantesimo", "Spell area");

		///	<summary>The text "Draw", in the reader's language.</summary>
		public static string VttToolDraw(LanguageCode lang) => T(lang, "Disegna", "Draw");

		///	<summary>The text "Text and notes", in the reader's language.</summary>
		public static string VttToolText(LanguageCode lang) => T(lang, "Testo e note", "Text and notes");

		///	<summary>The text "Erase", in the reader's language.</summary>
		public static string VttToolErase(LanguageCode lang) => T(lang, "Cancella", "Erase");

		///	<summary>The name of each shape kind, in the reader's language.</summary>
		public static string AreaName(ShapeKind kind, LanguageCode lang) => kind switch
		{
			ShapeKind.Sphere => T(lang, "Sfera", "Sphere"),
			ShapeKind.Line => T(lang, "Linea", "Line"),
			ShapeKind.Cube => T(lang, "Cubo", "Cube"),
			_ => T(lang, "Cono", "Cone")
		};

		///	<summary>The hint "Text…", in the reader's language.</summary>
		public static string VttTextHint(LanguageCode lang) => T(lang, "Testo…", "Text…");

		///	<summary>The text "Shown to the players", in the reader's language.</summary>
		public static string VttTextShared(LanguageCode lang) => T(lang, "Visibile ai giocatori", "Shown to the players");

		///	<summary>The text "Ping a spot", in the reader's language.</summary>
		public static string VttToolPing(LanguageCode lang) => T(lang, "Segnala un punto (ping)", "Ping a spot");

		///	<summary>The text "Stop the players' areas and pings", in the reader's language.</summary>
		public static string VttLockPlayers(LanguageCode lang) => T(lang, "Blocca aree e ping dei giocatori", "Stop the players' areas and pings");

		///	<summary>
		///	The text "The players' areas and pings are stopped: click to allow them", in the reader's language.
		///	</summary>
		public static string VttUnlockPlayers(LanguageCode lang) => T(lang, "Aree e ping dei giocatori bloccati: clic per sbloccarli", "The players' areas and pings are stopped: click to allow them");

		///	<summary>The text of each value of slot, in the reader's language.</summary>
		public static string VttTurnSlot(int slot, LanguageCode lang) => slot switch
		{
			1 => T(lang, "Azioni", "Actions"),
			2 => T(lang, "Azioni bonus", "Bonus actions"),
			_ => T(lang, "Reazioni", "Reactions")
		};

		///	<summary>
		///	The text "Pact ({level}): {left}/{max}", with left, max and level, in the reader's language.
		///	</summary>
		public static string VttPactSlots(int left, int max, int level, LanguageCode lang) => T(lang, $"Patto ({level}°): {left}/{max}", $"Pact ({level}): {left}/{max}");

		///	<summary>The text "Spell attack", in the reader's language.</summary>
		public static string VttSpellAttack(LanguageCode lang) => T(lang, "Attacco con incantesimo", "Spell attack");

		///	<summary>The text "DC {dc} · Attack {attack}", with dc and attack, in the reader's language.</summary>
		public static string VttSpellNumbers(int dc, string attack, LanguageCode lang) => T(lang, $"CD {dc} · Attacco {attack}", $"DC {dc} · Attack {attack}");

		///	<summary>The text "Innate spells", in the reader's language.</summary>
		public static string VttInnateSpells(LanguageCode lang) => T(lang, "Incantesimi innati", "Innate spells");

		///	<summary>The text "Uses left", in the reader's language.</summary>
		public static string VttResources(LanguageCode lang) => T(lang, "Usi rimasti", "Uses left");

		///	<summary>The text "Feats", in the reader's language.</summary>
		public static string VttFeats(LanguageCode lang) => T(lang, "Talenti", "Feats");

		///	<summary>The text "Lv. {level}", with level, in the reader's language.</summary>
		public static string VttFeatureLevel(int level, LanguageCode lang) => T(lang, $"Liv. {level}", $"Lv. {level}");

		///	<summary>The text "Details", in the reader's language.</summary>
		public static string VttMonsterDetails(LanguageCode lang) => T(lang, "Caratteristiche", "Details");

		///	<summary>The text "Skills", in the reader's language.</summary>
		public static string VttMonsterSkills(LanguageCode lang) => T(lang, "Abilità", "Skills");

		///	<summary>The text "Vulnerabilities", in the reader's language.</summary>
		public static string VttMonsterVulnerable(LanguageCode lang) => T(lang, "Vulnerabilità", "Vulnerabilities");

		///	<summary>The text "Resistances", in the reader's language.</summary>
		public static string VttMonsterResistant(LanguageCode lang) => T(lang, "Resistenze", "Resistances");

		///	<summary>The text "Damage immunities", in the reader's language.</summary>
		public static string VttMonsterImmune(LanguageCode lang) => T(lang, "Immunità ai danni", "Damage immunities");

		///	<summary>The text "Condition immunities", in the reader's language.</summary>
		public static string VttMonsterConditionImmune(LanguageCode lang) => T(lang, "Immunità alle condizioni", "Condition immunities");

		///	<summary>The text "Senses", in the reader's language.</summary>
		public static string VttMonsterSenses(LanguageCode lang) => T(lang, "Sensi", "Senses");

		///	<summary>The text "Languages", in the reader's language.</summary>
		public static string VttMonsterLanguages(LanguageCode lang) => T(lang, "Linguaggi", "Languages");

		///	<summary>The text of each value of key, in the reader's language.</summary>
		public static string VttSheetTab(string key, LanguageCode lang) => key switch
		{
			"actions" => T(lang, "Azioni", "Actions"),
			"spells" => T(lang, "Incantesimi", "Spells"),
			"features" => T(lang, "Privilegi", "Features"),
			"notes" => T(lang, "Note", "Notes"),
			"loot" => T(lang, "Bottino", "Loot"),
			_ => T(lang, "Generale", "General")
		};

		///	<summary>
		///	The text "Cantrips" when level == 0, else "Level {level}", with level, in the reader's language.
		///	</summary>
		public static string VttSpellLevelName(int level, LanguageCode lang) => level == 0 ? T(lang, "Trucchetti", "Cantrips") : T(lang, $"{level}° livello", $"Level {level}");

		///	<summary>The hint "The players see this map: click to hide it.", in the reader's language.</summary>
		public static string VttHideHint(LanguageCode lang) => T(lang, "I giocatori vedono questa mappa: clic per nasconderla.", "The players see this map: click to hide it.");

		///	<summary>The text "Click", in the reader's language.</summary>
		public static string VttEraseClick(LanguageCode lang) => T(lang, "Clic", "Click");

		///	<summary>The text "Area", in the reader's language.</summary>
		public static string VttEraseArea(LanguageCode lang) => T(lang, "Area", "Area");

		///	<summary>
		///	The text "Down and unconscious: no actions, bonus actions or reactions until back…", in the reader's
		///	language.
		///	</summary>
		public static string VttDownNoActions(LanguageCode lang) => T(lang,
			"A terra, privo di sensi: niente azioni, azioni bonus né reazioni finché non torna sopra 0 punti ferita.",
			"Down and unconscious: no actions, bonus actions or reactions until back above 0 hit points.");

		///	<summary>The text "Down", in the reader's language.</summary>
		public static string VttDownState(LanguageCode lang) => T(lang, "A terra", "Down");

		///	<summary>The text "Your turn", in the reader's language.</summary>
		public static string VttTurnYours(LanguageCode lang) => T(lang, "Il tuo turno", "Your turn");

		///	<summary>The text "Turn", in the reader's language.</summary>
		public static string VttTurnNotYours(LanguageCode lang) => T(lang, "Turno", "Turn");

		///	<summary>The text "Action", in the reader's language.</summary>
		public static string VttTurnAction(LanguageCode lang) => T(lang, "Azione", "Action");

		///	<summary>The text "Bonus action", in the reader's language.</summary>
		public static string VttTurnBonus(LanguageCode lang) => T(lang, "Azione bonus", "Bonus action");

		///	<summary>The text "Reaction", in the reader's language.</summary>
		public static string VttTurnReaction(LanguageCode lang) => T(lang, "Reazione", "Reaction");

		///	<summary>The text "Interaction", in the reader's language.</summary>
		public static string VttTurnInteraction(LanguageCode lang) => T(lang, "Interazione", "Interaction");

		///	<summary>The text "available", in the reader's language.</summary>
		public static string VttTurnFree(LanguageCode lang) => T(lang, "disponibile", "available");

		///	<summary>The text "used", in the reader's language.</summary>
		public static string VttTurnUsed(LanguageCode lang) => T(lang, "usata", "used");

		///	<summary>The text "attacks {made}/{most}", with made and most, in the reader's language.</summary>
		public static string VttTurnAttacks(int made, int most, LanguageCode lang) => T(lang, $"attacchi {made}/{most}", $"attacks {made}/{most}");
		//	The standard actions of the rules, by their glossary key (both editions)
		public static string VttStandardAction(string key, LanguageCode lang) => key switch
		{
			"dash" => T(lang, "Scatto", "Dash"),
			"disengage" => T(lang, "Disimpegno", "Disengage"),
			"dodge" => T(lang, "Schivata", "Dodge"),
			"help" => T(lang, "Aiuto", "Help"),
			"hide" => T(lang, "Nascondersi", "Hide"),
			"influence" => T(lang, "Influenzare", "Influence"),
			"ready" => T(lang, "Preparare", "Ready"),
			"search" => T(lang, "Cercare", "Search"),
			"study" => T(lang, "Studiare", "Study"),
			"utilize" => T(lang, "Utilizzare", "Utilize"),
			"use-an-object" => T(lang, "Usare un oggetto", "Use an Object"),
			_ => key
		};

		///	<summary>The text "Opportunity Attack", in the reader's language.</summary>
		public static string VttOpportunityAttack(LanguageCode lang) => T(lang, "Attacco di opportunità", "Opportunity Attack");

		///	<summary>The name of each value of kind, in the reader's language.</summary>
		public static string VttTurnKind(string kind, LanguageCode lang) => kind switch
		{
			"dash" => T(lang, "Scatto", "Dash"),
			"disengage" => T(lang, "Disimpegno", "Disengage"),
			"dodge" => T(lang, "Schivata", "Dodge"),
			"help" => T(lang, "Aiuto", "Help"),
			"hide" => T(lang, "Nascondersi", "Hide"),
			"ready" => T(lang, "Preparare", "Ready"),
			_ => kind
		};

		///	<summary>The hint of each value of kind, in the reader's language.</summary>
		public static string VttTurnKindHint(string kind, LanguageCode lang) => kind switch
		{
			"dash" => T(lang, "Usa l'azione: il movimento di questo turno raddoppia", "Takes the action: the movement of this turn doubles"),
			"disengage" => T(lang, "Usa l'azione: uscire dalla portata dei nemici non provoca attacchi di opportunità", "Takes the action: leaving the enemies' reach provokes no attacks of opportunity"),
			"dodge" => T(lang, "Usa l'azione: gli attacchi contro di te hanno svantaggio fino al tuo prossimo turno", "Takes the action: attacks against you have disadvantage until your next turn"),
			"help" => T(lang, "Usa l'azione: un alleato ha vantaggio nella prossima prova o attacco", "Takes the action: an ally has advantage on the next check or attack"),
			"hide" => T(lang, "Usa l'azione: una prova di Furtività per nasconderti", "Takes the action: a Stealth check to hide"),
			"ready" => T(lang, "Usa l'azione ora: quando l'innesco scatta, l'azione preparata si fa con la reazione", "Takes the action now: when the trigger comes, the readied action is made with the reaction"),
			_ => kind
		};

		///	<summary>The text "Use bonus action", in the reader's language.</summary>
		public static string VttTurnBonusUse(LanguageCode lang) => T(lang, "Usa azione bonus", "Use bonus action");

		///	<summary>The hint "Marks the bonus action of the turn as used", in the reader's language.</summary>
		public static string VttTurnBonusHint(LanguageCode lang) => T(lang, "Segna l'azione bonus del turno come usata", "Marks the bonus action of the turn as used");

		///	<summary>
		///	The text "No ranged weapon in the equipment" when kind == "ranged", else "No melee weapon in the
		///	equipment", with kind, in the reader's language.
		///	</summary>
		public static string VttTurnWieldNone(string kind, LanguageCode lang) => kind == "ranged" ? T(lang, "Nessuna arma a distanza nell'equipaggiamento", "No ranged weapon in the equipment") : T(lang, "Nessuna arma da mischia nell'equipaggiamento", "No melee weapon in the equipment");

		///	<summary>
		///	The hint "The first change of the turn is the free interaction, a second one takes the…", in the reader's
		///	language.
		///	</summary>
		public static string VttTurnWieldHint(LanguageCode lang) => T(lang, "Il primo cambio del turno è l'interazione gratuita, il secondo usa l'azione", "The first change of the turn is the free interaction, a second one takes the action");

		///	<summary>The text "Weapon in hand", in the reader's language.</summary>
		public static string VttTurnWield(LanguageCode lang) => T(lang, "Arma in mano", "Weapon in hand");

		///	<summary>
		///	The text "Ranged" when kind == "ranged", else "Melee", with kind, in the reader's language.
		///	</summary>
		public static string VttTurnWieldKind(string kind, LanguageCode lang) => kind == "ranged" ? T(lang, "A distanza", "Ranged") : T(lang, "In mischia", "Melee");

		///	<summary>
		///	The text "{reactor}: attack of opportunity on {target}", with reactor and target, in the reader's
		///	language.
		///	</summary>
		public static string VttOpportunity(string reactor, string target, LanguageCode lang) => T(lang, $"{reactor}: attacco di opportunità su {target}", $"{reactor}: attack of opportunity on {target}");

		///	<summary>The text "Attack", in the reader's language.</summary>
		public static string VttOpportunityTake(LanguageCode lang) => T(lang, "Attacca", "Attack");

		///	<summary>The text "Let it go", in the reader's language.</summary>
		public static string VttOpportunityPass(LanguageCode lang) => T(lang, "Lascia andare", "Let it go");

		///	<summary>The text "No melee attack: the chance is gone.", in the reader's language.</summary>
		public static string VttOpportunityNoAttack(LanguageCode lang) => T(lang, "Nessun attacco in mischia: l'occasione è persa.", "No melee attack: the chance is gone.");

		///	<summary>The text "Features to use", in the reader's language.</summary>
		public static string VttFeatureUses(LanguageCode lang) => T(lang, "Privilegi da usare", "Features to use");

		///	<summary>The text of each value of slot, in the reader's language.</summary>
		public static string VttFeatureSlot(int slot, LanguageCode lang) => slot switch
		{
			1 => T(lang, "Azione", "Action"),
			2 => T(lang, "Azione bonus", "Bonus action"),
			3 => T(lang, "Reazione", "Reaction"),
			_ => T(lang, "Libero", "Free")
		};

		///	<summary>The text "{left}/{most} left", with left and most, in the reader's language.</summary>
		public static string VttFeatureLeft(int left, int most, LanguageCode lang) => T(lang, $"{left}/{most} rimasti", $"{left}/{most} left");

		///	<summary>The text "How many points", in the reader's language.</summary>
		public static string VttFeatureAmount(LanguageCode lang) => T(lang, "Quanti punti", "How many points");

		///	<summary>The text "Use", in the reader's language.</summary>
		public static string VttFeatureUse(LanguageCode lang) => T(lang, "Usa", "Use");

		///	<summary>The text "{name}: used.", with name, in the reader's language.</summary>
		public static string VttFeatureUsed(string name, LanguageCode lang) => T(lang, $"{name}: usato.", $"{name}: used.");

		///	<summary>
		///	The text "{name}: +{value} hit points.", with name and value, in the reader's language.
		///	</summary>
		public static string VttFeatureHealed(string name, int value, LanguageCode lang) => T(lang, $"{name}: +{value} punti ferita.", $"{name}: +{value} hit points.");

		///	<summary>
		///	The text "{name}: {value} temporary hit points.", with name and value, in the reader's language.
		///	</summary>
		public static string VttFeatureTemp(string name, int value, LanguageCode lang) => T(lang, $"{name}: {value} punti ferita temporanei.", $"{name}: {value} temporary hit points.");

		///	<summary>The text "Side panel", in the reader's language.</summary>
		public static string VttDrawer(LanguageCode lang) => T(lang, "Pannello laterale", "Side panel");

		///	<summary>The text "Pin to the side panel", in the reader's language.</summary>
		public static string VttPin(LanguageCode lang) => T(lang, "Blocca nel pannello laterale", "Pin to the side panel");

		///	<summary>The text "Unpin: back over the map", in the reader's language.</summary>
		public static string VttUnpin(LanguageCode lang) => T(lang, "Sblocca: torna sopra la mappa", "Unpin: back over the map");

		///	<summary>The text "Miss", in the reader's language.</summary>
		public static string VttMissed(LanguageCode lang) => T(lang, "Mancato", "Miss");

		///	<summary>The text "Hit", in the reader's language.</summary>
		public static string VttHit(LanguageCode lang) => T(lang, "Colpito", "Hit");

		///	<summary>The text "One initiative roll per group of like enemies", in the reader's language.</summary>
		public static string VttGroupInit(LanguageCode lang) => T(lang, "Un tiro di iniziativa per gruppo di nemici uguali", "One initiative roll per group of like enemies");

		///	<summary>The text "Initiative order vertical", in the reader's language.</summary>
		public static string VttInitVertical(LanguageCode lang) => T(lang, "Ordine di iniziativa in verticale", "Initiative order vertical");

		///	<summary>The text "Initiative order horizontal", in the reader's language.</summary>
		public static string VttInitHorizontal(LanguageCode lang) => T(lang, "Ordine di iniziativa in orizzontale", "Initiative order horizontal");

		///	<summary>The text "Walls or closed doors are in the way.", in the reader's language.</summary>
		public static string VttWayBlocked(LanguageCode lang) => T(lang, "Muri o porte chiuse sbarrano la strada.", "Walls or closed doors are in the way.");

		///	<summary>The text "No way through", in the reader's language.</summary>
		public static string VttWayBlockedShort(LanguageCode lang) => T(lang, "Nessun passaggio", "No way through");

		// ----- The map editor -----
		public static string MapShownShort(LanguageCode lang) => T(lang, "Visibile ai giocatori", "Shown to the players");

		///	<summary>The text "Click", in the reader's language.</summary>
		public static string MapHintClick(LanguageCode lang) => T(lang, "Clic", "Click");

		///	<summary>The text "first free cell", in the reader's language.</summary>
		public static string MapHintClickWhere(LanguageCode lang) => T(lang, "prima casella libera", "first free cell");

		///	<summary>The text "Drag", in the reader's language.</summary>
		public static string MapHintDrag(LanguageCode lang) => T(lang, "Trascina", "Drag");

		///	<summary>The text "wherever you like", in the reader's language.</summary>
		public static string MapHintDragWhere(LanguageCode lang) => T(lang, "dove vuoi", "wherever you like");

		///	<summary>The text "Characters", in the reader's language.</summary>
		public static string MapAddCharacters(LanguageCode lang) => T(lang, "Personaggi", "Characters");

		///	<summary>The text "Add the marker", in the reader's language.</summary>
		public static string MapAddMarker(LanguageCode lang) => T(lang, "Aggiungi il segnalino", "Add the marker");

		///	<summary>
		///	The text "No group kept: gather monsters in the drawer and keep them under a name.", in the reader's
		///	language.
		///	</summary>
		public static string VttGroupsNone(LanguageCode lang) => T(lang, "Nessun gruppo salvato: raccogli dei mostri nel cassetto e salvali con un nome.", "No group kept: gather monsters in the drawer and keep them under a name.");

		///	<summary>
		///	The hint "Click: on the first free cell · drag onto the map: wherever you like", in the reader's
		///	language.
		///	</summary>
		public static string MapDragHint(LanguageCode lang) => T(lang, "Clic: nella prima casella libera · trascina sulla mappa: dove vuoi", "Click: on the first free cell · drag onto the map: wherever you like");

		///	<summary>The text "Encounters", in the reader's language.</summary>
		public static string VttToolEncounters(LanguageCode lang) => T(lang, "Incontri", "Encounters");

		///	<summary>The text "Treasure", in the reader's language.</summary>
		public static string VttToolTreasure(LanguageCode lang) => T(lang, "Tesori", "Treasure");

		///	<summary>The text "Progress clocks", in the reader's language.</summary>
		public static string VttToolProgress(LanguageCode lang) => T(lang, "Orologi di avanzamento", "Progress clocks");

		///	<summary>
		///	The text "No encounter to play: prepare one on the campaign page.", in the reader's language.
		///	</summary>
		public static string VttEncountersNone(LanguageCode lang) => T(lang, "Nessun incontro da giocare: preparane uno nella pagina della campagna.", "No encounter to play: prepare one on the campaign page.");

		///	<summary>The text "Go to its map", in the reader's language.</summary>
		public static string VttEncounterGoTo(LanguageCode lang) => T(lang, "Vai alla mappa", "Go to its map");

		///	<summary>The text "A fight is already under way on this map", in the reader's language.</summary>
		public static string VttEncounterBusy(LanguageCode lang) => T(lang, "Su questa mappa c'è già un combattimento", "A fight is already under way on this map");

		///	<summary>The text "Prepare the encounters in the campaign", in the reader's language.</summary>
		public static string VttEncountersPage(LanguageCode lang) => T(lang, "Prepara gli incontri nella campagna", "Prepare the encounters in the campaign");

		///	<summary>The text "Live", in the reader's language.</summary>
		public static string VttEncounterLive(LanguageCode lang) => T(lang, "In corso", "Live");

		///	<summary>The text "Prepared", in the reader's language.</summary>
		public static string VttEncounterPrep(LanguageCode lang) => T(lang, "In preparazione", "Prepared");

		///	<summary>The text "Linked map", in the reader's language.</summary>
		public static string VttEncounterMap(LanguageCode lang) => T(lang, "Mappa collegata", "Linked map");

		///	<summary>The text "No map", in the reader's language.</summary>
		public static string VttEncounterNoMap(LanguageCode lang) => T(lang, "Nessuna mappa", "No map");

		///	<summary>The text "Participants", in the reader's language.</summary>
		public static string VttEncounterSides(LanguageCode lang) => T(lang, "Partecipanti", "Participants");

		///	<summary>
		///	The text "{characters} PCs vs {monsters} {enemies}", with characters and monsters, in the reader's
		///	language.
		///	</summary>
		public static string VttEncounterVersus(int characters, int monsters, LanguageCode lang) => T(lang,
			$"{characters} PG vs {monsters} {(monsters == 1 ? "nemico" : "nemici")}", $"{characters} PCs vs {monsters} {(monsters == 1 ? "enemy" : "enemies")}");

		///	<summary>The text "Initiative", in the reader's language.</summary>
		public static string VttEncounterInitiative(LanguageCode lang) => T(lang, "Iniziativa", "Initiative");

		///	<summary>The text "End", in the reader's language.</summary>
		public static string VttEncounterEnd(LanguageCode lang) => T(lang, "Termina", "End");

		///	<summary>The text "Not shown", in the reader's language.</summary>
		public static string MapHiddenShort(LanguageCode lang) => T(lang, "Non mostrata", "Not shown");

		///	<summary>The text "View", in the reader's language.</summary>
		public static string MapViewAs(LanguageCode lang) => T(lang, "Vista", "View");

		///	<summary>The text "Editor", in the reader's language.</summary>
		public static string MapViewEditor(LanguageCode lang) => T(lang, "Editor", "Editor");

		///	<summary>The text "Players' view", in the reader's language.</summary>
		public static string MapViewPlayers(LanguageCode lang) => T(lang, "Vista giocatori", "Players' view");

		///	<summary>The text "Select", in the reader's language.</summary>
		public static string MapBrushSelect(LanguageCode lang) => T(lang, "Seleziona", "Select");

		///	<summary>The text "Brush", in the reader's language.</summary>
		public static string MapBrushCell(LanguageCode lang) => T(lang, "Pennello", "Brush");

		///	<summary>The text "Box", in the reader's language.</summary>
		public static string MapBrushBox(LanguageCode lang) => T(lang, "Rettangolo", "Box");

		///	<summary>The name of each value of zone, in the reader's language.</summary>
		public static string MapZoneName(string zone, LanguageCode lang) => zone switch
		{
			"walkable" => T(lang, "Camminabile", "Walkable"),
			"wall" => T(lang, "Muro", "Wall"),
			"difficult" => T(lang, "Difficile", "Difficult"),
			"door" => T(lang, "Porta", "Door"),
			"half" => T(lang, "Mezzo muro", "Low wall"),
			"three" => T(lang, "Copertura ¾", "¾ cover"),
			_ => T(lang, "Nebbia", "Fog")
		};

		///	<summary>The text of each value of zone, in the reader's language.</summary>
		public static string MapZoneTitle(string zone, LanguageCode lang) => zone switch
		{
			"walkable" => T(lang, "Zona camminabile", "Walkable ground"),
			"wall" => T(lang, "Muro o ostacolo", "Wall or obstacle"),
			"difficult" => T(lang, "Terreno difficile", "Difficult terrain"),
			"door" => T(lang, "Porta o passaggio", "Door or passage"),
			"half" => T(lang, "Mezza copertura", "Half cover"),
			"three" => T(lang, "Copertura tre quarti", "Three-quarters cover"),
			_ => T(lang, "Nebbia di guerra", "Fog of war")
		};

		///	<summary>The hint of each value of zone, in the reader's language.</summary>
		public static string MapZoneHint(string zone, LanguageCode lang) => zone switch
		{
			"walkable" => T(lang, "Libera: cancella muri, terreno difficile e porte", "Free: clears walls, difficult terrain and doors"),
			"wall" => T(lang, "I PG non la attraversano: girano intorno a muri e colonne", "Characters cannot cross it: they go around walls and columns"),
			"difficult" => T(lang, "Ogni casella costa il doppio del movimento", "Every cell costs double movement"),
			"door" => T(lang, "Si passa, se la porta che ci sta sopra è aperta", "Passable, when the door token on it is open"),
			"half" => T(lang, "Muretto o barile: +2 alla CA di chi è dietro, si scavalca come terreno difficile", "Low wall or barrel: +2 AC behind it, crossed as difficult terrain"),
			"three" => T(lang, "Feritoia o tronco: +5 alla CA di chi è dietro, non si attraversa", "Arrow slit or trunk: +5 AC behind it, not crossed"),
			_ => T(lang, "Rivela o oscura le celle per i giocatori", "Reveals or covers the cells for the players")
		};

		///	<summary>
		///	The text "Walls: {walls} · Difficult: {difficult} · Doors: {doors}", with walls, difficult and doors, in
		///	the reader's language.
		///	</summary>
		public static string MapZoneCounts(int walls, int difficult, int doors, LanguageCode lang) => T(lang,
			$"Muri: {walls} · Difficili: {difficult} · Porte: {doors}", $"Walls: {walls} · Difficult: {difficult} · Doors: {doors}");

		///	<summary>The text "Show the zones' colours", in the reader's language.</summary>
		public static string MapShowZones(LanguageCode lang) => T(lang, "Mostra i colori delle zone", "Show the zones' colours");

		///	<summary>The text "Zones and fog", in the reader's language.</summary>
		public static string MapTabZones(LanguageCode lang) => T(lang, "Zone e nebbia", "Zones and fog");

		///	<summary>The text "Map and grid", in the reader's language.</summary>
		public static string MapTabGrid(LanguageCode lang) => T(lang, "Mappa e griglia", "Map and grid");

		///	<summary>The text "Tokens ({count})", with count, in the reader's language.</summary>
		public static string MapTabTokens(int count, LanguageCode lang) => T(lang, $"Segnalini ({count})", $"Tokens ({count})");

		///	<summary>The title "Zone brush", in the reader's language.</summary>
		public static string MapZonesTitle(LanguageCode lang) => T(lang, "Pennello delle zone", "Zone brush");

		///	<summary>
		///	The text "Pick a zone and paint the cells on the map, one by one or with a box: the…", in the reader's
		///	language.
		///	</summary>
		public static string MapZonesHelp(LanguageCode lang) => T(lang,
			"Scegli una zona e dipingi le celle sulla mappa, una per una o con un rettangolo: il movimento dei giocatori ne tiene conto.",
			"Pick a zone and paint the cells on the map, one by one or with a box: the players' movement follows it.");

		///	<summary>The title "Quick actions", in the reader's language.</summary>
		public static string MapQuickTitle(LanguageCode lang) => T(lang, "Azioni rapide", "Quick actions");

		///	<summary>The text "Wall the edge", in the reader's language.</summary>
		public static string MapWallEdge(LanguageCode lang) => T(lang, "Muri sul bordo", "Wall the edge");

		///	<summary>The text "All walkable", in the reader's language.</summary>
		public static string MapAllWalkable(LanguageCode lang) => T(lang, "Tutto camminabile", "All walkable");

		///	<summary>The text "Cover the whole map", in the reader's language.</summary>
		public static string MapFogAll(LanguageCode lang) => T(lang, "Oscura tutta la mappa", "Cover the whole map");

		///	<summary>The text "Reveal the whole map", in the reader's language.</summary>
		public static string MapRevealAll(LanguageCode lang) => T(lang, "Rivela tutta la mappa", "Reveal the whole map");

		///	<summary>The title "Movement rules", in the reader's language.</summary>
		public static string MapRulesTitle(LanguageCode lang) => T(lang, "Regole di movimento", "Movement rules");

		///	<summary>The text "Characters do not cross walls and closed doors", in the reader's language.</summary>
		public static string MapBlockPlayers(LanguageCode lang) => T(lang, "I PG non attraversano muri e porte chiuse", "Characters do not cross walls and closed doors");

		///	<summary>The text "Fog of war on", in the reader's language.</summary>
		public static string MapFogEnabled(LanguageCode lang) => T(lang, "Nebbia di guerra attiva", "Fog of war on");

		///	<summary>The text "Beyond the movement speed.", in the reader's language.</summary>
		public static string VttTooFar(LanguageCode lang) => T(lang, "Oltre la velocità di movimento.", "Beyond the movement speed.");

		///	<summary>The text "Remove the drawings you see", in the reader's language.</summary>
		public static string VttClearAll(LanguageCode lang) => T(lang, "Rimuovi i disegni che vedi", "Remove the drawings you see");

		///	<summary>The text "Remove my drawings", in the reader's language.</summary>
		public static string VttClearMine(LanguageCode lang) => T(lang, "Rimuovi i miei disegni", "Remove my drawings");

		///	<summary>The text "Under the other tokens", in the reader's language.</summary>
		public static string MapTokenBelow(LanguageCode lang) => T(lang, "Sotto gli altri segnalini", "Under the other tokens");

		///	<summary>The text "Fog of war", in the reader's language.</summary>
		public static string VttToolFog(LanguageCode lang) => T(lang, "Nebbia di guerra", "Fog of war");

		///	<summary>The text "Fog on", in the reader's language.</summary>
		public static string VttFogOn(LanguageCode lang) => T(lang, "Nebbia attiva", "Fog on");

		///	<summary>The text "Status", in the reader's language.</summary>
		public static string VttFogGroupState(LanguageCode lang) => T(lang, "Stato", "Status");

		///	<summary>The text "Mode", in the reader's language.</summary>
		public static string VttFogGroupMode(LanguageCode lang) => T(lang, "Modalità", "Mode");

		///	<summary>The text "Tool", in the reader's language.</summary>
		public static string VttFogGroupTool(LanguageCode lang) => T(lang, "Strumento", "Tool");

		///	<summary>The text "Whole map", in the reader's language.</summary>
		public static string VttFogGroupGlobal(LanguageCode lang) => T(lang, "Tutta la mappa", "Whole map");

		///	<summary>The text "Reveal", in the reader's language.</summary>
		public static string VttFogReveal(LanguageCode lang) => T(lang, "Rivela", "Reveal");

		///	<summary>The text "Cover", in the reader's language.</summary>
		public static string VttFogCover(LanguageCode lang) => T(lang, "Copri", "Cover");

		///	<summary>The text "Box", in the reader's language.</summary>
		public static string VttFogRect(LanguageCode lang) => T(lang, "Riquadro", "Box");

		///	<summary>The text "Brush", in the reader's language.</summary>
		public static string VttFogBrush(LanguageCode lang) => T(lang, "Pennello", "Brush");

		///	<summary>The text "Brush cells", in the reader's language.</summary>
		public static string VttFogBrushSize(LanguageCode lang) => T(lang, "Caselle del pennello", "Brush cells");

		///	<summary>
		///	The text "The fog has too many steps: use Reveal all or Cover all and start again.", in the reader's
		///	language.
		///	</summary>
		public static string VttFogFull(LanguageCode lang) => T(lang,
			"La nebbia ha troppi passaggi: usa Rivela tutto o Copri tutto e ricomincia.", "The fog has too many steps: use Reveal all or Cover all and start again.");

		///	<summary>The text "Reveal all", in the reader's language.</summary>
		public static string VttFogRevealAll(LanguageCode lang) => T(lang, "Rivela tutto", "Reveal all");

		///	<summary>The text "Cover all", in the reader's language.</summary>
		public static string VttFogCoverAll(LanguageCode lang) => T(lang, "Copri tutto", "Cover all");

		///	<summary>The text "Bring the players' view here", in the reader's language.</summary>
		public static string VttFocus(LanguageCode lang) => T(lang, "Porta qui la vista dei giocatori", "Bring the players' view here");

		///	<summary>The text "Combat", in the reader's language.</summary>
		public static string VttCombat(LanguageCode lang) => T(lang, "Combattimento", "Combat");

		///	<summary>
		///	The text "Prepare an encounter in the campaign's Encounters tab to start it here.", in the reader's
		///	language.
		///	</summary>
		public static string VttNoEncounters(LanguageCode lang) => T(lang,
			"Prepara un incontro nella scheda Incontri della campagna per avviarlo qui.", "Prepare an encounter in the campaign's Encounters tab to start it here.");

		///	<summary>The text "Start on the map", in the reader's language.</summary>
		public static string VttStartCombat(LanguageCode lang) => T(lang, "Avvia sulla mappa", "Start on the map");

		///	<summary>The text "Round {round}", with round, in the reader's language.</summary>
		public static string VttRound(int round, LanguageCode lang) => T(lang, $"Round {round}", $"Round {round}");

		///	<summary>The text "No fight under way", in the reader's language.</summary>
		public static string VttNoFight(LanguageCode lang) => T(lang, "Nessuno scontro attivo", "No fight under way");

		///	<summary>The text "From an encounter", in the reader's language.</summary>
		public static string VttFromEncounter(LanguageCode lang) => T(lang, "Da incontro", "From an encounter");

		///	<summary>The text "Ask for initiative", in the reader's language.</summary>
		public static string VttAskInitiative(LanguageCode lang) => T(lang, "Richiedi iniziativa", "Ask for initiative");

		///	<summary>The text "Initiative phase", in the reader's language.</summary>
		public static string VttInitPhase(LanguageCode lang) => T(lang, "Fase di iniziativa", "Initiative phase");

		///	<summary>The hint "Roll or write the values", in the reader's language.</summary>
		public static string VttInitPhaseHint(LanguageCode lang) => T(lang, "Tira o inserisci i valori", "Roll or write the values");

		///	<summary>The text "Mod {bonus}", with bonus, in the reader's language.</summary>
		public static string VttInitMod(string bonus, LanguageCode lang) => T(lang, $"Mod {bonus}", $"Mod {bonus}");

		///	<summary>The text "Roll ({bonus})", with bonus, in the reader's language.</summary>
		public static string VttInitRoll(string bonus, LanguageCode lang) => T(lang, $"Tira ({bonus})", $"Roll ({bonus})");

		///	<summary>The text "Roll all", in the reader's language.</summary>
		public static string VttRollAll(LanguageCode lang) => T(lang, "Tira tutti", "Roll all");

		///	<summary>
		///	The hint "Roll for whoever is missing, but the players' characters", in the reader's language.
		///	</summary>
		public static string VttRollAllHint(LanguageCode lang) => T(lang, "Tira per chi manca, tranne i personaggi dei giocatori", "Roll for whoever is missing, but the players' characters");

		///	<summary>The text "Start", in the reader's language.</summary>
		public static string VttBegin(LanguageCode lang) => T(lang, "Avvia", "Start");

		///	<summary>The text "Active turn", in the reader's language.</summary>
		public static string VttActiveTurn(LanguageCode lang) => T(lang, "Turno attivo", "Active turn");

		///	<summary>The text "Next", in the reader's language.</summary>
		public static string VttTurnShort(LanguageCode lang) => T(lang, "Avanti", "Next");

		///	<summary>The label "Round", in the reader's language.</summary>
		public static string VttRoundLabel(LanguageCode lang) => T(lang, "Round", "Round");

		///	<summary>The text "Previous turn", in the reader's language.</summary>
		public static string VttPreviousTurn(LanguageCode lang) => T(lang, "Turno precedente", "Previous turn");

		///	<summary>The text "Show the enemies' health to the players", in the reader's language.</summary>
		public static string VttShowHealth(LanguageCode lang) => T(lang, "Mostra ai giocatori la salute dei nemici", "Show the enemies' health to the players");

		///	<summary>The text "Hide the enemies' health from the players", in the reader's language.</summary>
		public static string VttHideHealth(LanguageCode lang) => T(lang, "Nascondi ai giocatori la salute dei nemici", "Hide the enemies' health from the players");

		///	<summary>The text "Next turn", in the reader's language.</summary>
		public static string VttNextTurn(LanguageCode lang) => T(lang, "Turno successivo", "Next turn");

		///	<summary>The text "End", in the reader's language.</summary>
		public static string VttEndCombat(LanguageCode lang) => T(lang, "Termina", "End");

		///	<summary>The text "Hit points (max {max})", with max, in the reader's language.</summary>
		public static string TokenHp(int max, LanguageCode lang) => T(lang, $"Punti ferita (max {max})", $"Hit points (max {max})");

		///	<summary>The text "Conditions", in the reader's language.</summary>
		public static string TokenConditions(LanguageCode lang) => T(lang, "Condizioni", "Conditions");

		///	<summary>The text "Rolls", in the reader's language.</summary>
		public static string TokenRolls(LanguageCode lang) => T(lang, "Tiri", "Rolls");

		///	<summary>The text "Initiative", in the reader's language.</summary>
		public static string RollInitiative(LanguageCode lang) => T(lang, "Iniziativa", "Initiative");

		///	<summary>The text "{weapon}: attack", with weapon, in the reader's language.</summary>
		public static string RollAttack(string weapon, LanguageCode lang) => T(lang, $"{weapon}: attacco", $"{weapon}: attack");

		///	<summary>The text "{weapon}: damage", with weapon, in the reader's language.</summary>
		public static string RollDamage(string weapon, LanguageCode lang) => T(lang, $"{weapon}: danni", $"{weapon}: damage");

		///	<summary>The text "{ability} save", with ability, in the reader's language.</summary>
		public static string RollSave(string ability, LanguageCode lang) => T(lang, $"TS {ability}", $"{ability} save");

		///	<summary>The text "{ability} check", with ability, in the reader's language.</summary>
		public static string RollCheck(string ability, LanguageCode lang) => T(lang, $"Prova {ability}", $"{ability} check");

		///	<summary>The text "Rename", in the reader's language.</summary>
		public static string TokenRename(LanguageCode lang) => T(lang, "Rinomina", "Rename");

		///	<summary>The text "HP", in the reader's language.</summary>
		public static string ToolHp(LanguageCode lang) => T(lang, "PF", "HP");

		///	<summary>The text "Max HP", in the reader's language.</summary>
		public static string ToolHpMax(LanguageCode lang) => T(lang, "PF massimi", "Max HP");

		///	<summary>The text "changed from the sheet", in the reader's language.</summary>
		public static string ToolHpOnSheet(LanguageCode lang) => T(lang, "si cambiano dalla scheda", "changed from the sheet");

		///	<summary>The text "Hide", in the reader's language.</summary>
		public static string ToolHide(LanguageCode lang) => T(lang, "Nascondi", "Hide");

		///	<summary>The text "Ring", in the reader's language.</summary>
		public static string ToolRing(LanguageCode lang) => T(lang, "Anello", "Ring");

		///	<summary>The text "Size", in the reader's language.</summary>
		public static string ToolSize(LanguageCode lang) => T(lang, "Taglia", "Size");

		///	<summary>The text "More", in the reader's language.</summary>
		public static string ToolMore(LanguageCode lang) => T(lang, "Altro", "More");

		///	<summary>The text "No conditions.", in the reader's language.</summary>
		public static string ToolNoConditions(LanguageCode lang) => T(lang, "Nessuna condizione.", "No conditions.");

		///	<summary>The name of each value of cells, in the reader's language.</summary>
		public static string ToolSizeName(int cells, LanguageCode lang) => cells switch
		{
			1 => T(lang, "Media (1)", "Medium (1)"),
			2 => T(lang, "Grande (2)", "Large (2)"),
			3 => T(lang, "Enorme (3)", "Huge (3)"),
			4 => T(lang, "Mastodontica (4)", "Gargantuan (4)"),
			_ => $"{cells}×{cells}"
		};

		///	<summary>The text "Can also be moved by", in the reader's language.</summary>
		public static string ToolControlledBy(LanguageCode lang) => T(lang, "Possono muoverlo anche", "Can also be moved by");

		///	<summary>The text "Duplicate", in the reader's language.</summary>
		public static string ToolDuplicate(LanguageCode lang) => T(lang, "Duplica", "Duplicate");

		///	<summary>The hint "Drag it on the map, or use the arrow keys.", in the reader's language.</summary>
		public static string ToolMoveHint(LanguageCode lang) => T(lang,
			"Trascinalo sulla mappa, oppure usa le frecce della tastiera.", "Drag it on the map, or use the arrow keys.");

		///	<summary>The text "Initiative", in the reader's language.</summary>
		public static string VttInitiative(LanguageCode lang) => T(lang, "Iniziativa", "Initiative");

		///	<summary>The text "Dice", in the reader's language.</summary>
		public static string VttDice(LanguageCode lang) => T(lang, "Dadi", "Dice");

		///	<summary>The text "Table", in the reader's language.</summary>
		public static string VttTableShort(LanguageCode lang) => T(lang, "Tavolo", "Table");

		///	<summary>The text "Panels", in the reader's language.</summary>
		public static string VttPanels(LanguageCode lang) => T(lang, "Pannelli", "Panels");

		///	<summary>The text "Initiative", in the reader's language.</summary>
		public static string VttInitShort(LanguageCode lang) => T(lang, "Iniziativa", "Initiative");

		///	<summary>The text "Search a character, NPC or monster…", in the reader's language.</summary>
		public static string MapCatalogSearch(LanguageCode lang) => T(lang, "Cerca PG, PNG o mostro…", "Search a character, NPC or monster…");

		///	<summary>The name of each value of kind, in the reader's language.</summary>
		public static string MapCatalogKind(string kind, LanguageCode lang) => kind switch
		{
			"character" => T(lang, "Personaggi", "Characters"),
			"npc" => T(lang, "PNG", "NPCs"),
			_ => T(lang, "Mostri", "Monsters")
		};

		///	<summary>The text "No match.", in the reader's language.</summary>
		public static string MapCatalogNone(LanguageCode lang) => T(lang, "Nessun risultato.", "No match.");

		///	<summary>The text "Every character is on the map already.", in the reader's language.</summary>
		public static string MapCatalogAllPlaced(LanguageCode lang) => T(lang, "Tutti i personaggi sono già sulla mappa.", "Every character is on the map already.");

		///	<summary>
		///	The text "{more} more: type a name to find them.", with more, in the reader's language.
		///	</summary>
		public static string MapCatalogMore(int more, LanguageCode lang) => T(lang, $"Altri {more}: scrivi il nome per trovarli.", $"{more} more: type a name to find them.");

		///	<summary>The text "Fight with the tokens", in the reader's language.</summary>
		public static string VttQuickCombat(LanguageCode lang) => T(lang, "Combattimento con i segnalini", "Fight with the tokens");

		///	<summary>
		///	The text of an empty list "Put characters and monsters on the map to fight.", in the reader's language.
		///	</summary>
		public static string VttQuickCombatEmpty(LanguageCode lang) => T(lang, "Metti sulla mappa personaggi e mostri per combattere.", "Put characters and monsters on the map to fight.");

		///	<summary>The text "Roll initiative and start", in the reader's language.</summary>
		public static string VttQuickCombatStart(LanguageCode lang) => T(lang, "Tira l'iniziativa e inizia", "Roll initiative and start");

		///	<summary>The text "No fight under way.", in the reader's language.</summary>
		public static string VttNoCombat(LanguageCode lang) => T(lang, "Nessun combattimento in corso.", "No fight under way.");

		///	<summary>The text "Add to the initiative", in the reader's language.</summary>
		public static string VttJoinFight(LanguageCode lang) => T(lang, "Aggiungi all'iniziativa", "Add to the initiative");

		///	<summary>The text "Remove from the initiative", in the reader's language.</summary>
		public static string VttLeaveFight(LanguageCode lang) => T(lang, "Togli dall'iniziativa", "Remove from the initiative");

		///	<summary>The text "Start a fight with this token", in the reader's language.</summary>
		public static string VttFightAlone(LanguageCode lang) => T(lang, "Inizia un combattimento con questo segnalino", "Start a fight with this token");

		///	<summary>The text "Initiative", in the reader's language.</summary>
		public static string ToolAdd(LanguageCode lang) => T(lang, "Iniziativa", "Initiative");

		///	<summary>The text "Out", in the reader's language.</summary>
		public static string ToolOut(LanguageCode lang) => T(lang, "Fuori", "Out");

		///	<summary>The name of each prop type, in the reader's language.</summary>
		public static string PropTypeName(PropType type, LanguageCode lang) => type switch
		{
			PropType.Gate => T(lang, "Cancello", "Gate"),
			PropType.Window => T(lang, "Finestra", "Window"),
			PropType.Chest => T(lang, "Forziere", "Chest"),
			PropType.Lever => T(lang, "Leva", "Lever"),
			PropType.Trap => T(lang, "Trappola", "Trap"),
			PropType.Secret => T(lang, "Passaggio segreto", "Secret passage"),
			PropType.Item => T(lang, "Oggetto", "Item"),
			PropType.Stairs => T(lang, "Scale", "Stairs"),
			PropType.Portal => T(lang, "Portale", "Portal"),
			_ => T(lang, "Porta", "Door")
		};

		///	<summary>The name of each state of each kind of object, in the reader's language.</summary>
		public static string PropStateName(PropType type, PropState state, LanguageCode lang) => (type, state) switch
		{
			(PropType.Item, _) => T(lang, "A terra", "On the ground"),
			(PropType.Stairs or PropType.Portal, PropState.Open) => T(lang, "Attivo", "Active"),
			(PropType.Stairs or PropType.Portal, PropState.Closed) => T(lang, "Inattivo", "Inactive"),
			(PropType.Stairs or PropType.Portal, PropState.Broken) => T(lang, "Distrutto", "Destroyed"),
			(PropType.Lever, PropState.Open) => T(lang, "Alzata", "Up"),
			(PropType.Lever, PropState.Closed) => T(lang, "Abbassata", "Down"),
			(PropType.Trap, PropState.Closed) => T(lang, "Armata", "Armed"),
			(PropType.Trap, PropState.Open) => T(lang, "Scattata", "Sprung"),
			(PropType.Trap, PropState.Broken) => T(lang, "Disinnescata", "Disarmed"),
			(_, PropState.Open) => T(lang, "Aperto", "Open"),
			(_, PropState.Ajar) => T(lang, "Socchiuso", "Ajar"),
			(_, PropState.Locked) => T(lang, "Chiuso a chiave", "Locked"),
			(_, PropState.Barred) => T(lang, "Sbarrato", "Barred"),
			(_, PropState.Broken) => T(lang, "Rotto", "Broken"),
			(_, PropState.Empty) => T(lang, "Vuoto", "Empty"),
			_ => T(lang, "Chiuso", "Closed")
		};

		///	<summary>The action that changes the state of an object (open, close, unlock…), in the reader's language.</summary>
		public static string PropAction(PropType type, PropState state, LanguageCode lang) => (type, state) switch
		{
			(PropType.Lever, PropState.Open) => T(lang, "Abbassa", "Pull down"),
			(PropType.Lever, _) => T(lang, "Alza", "Pull up"),
			(PropType.Stairs or PropType.Portal, PropState.Open) => T(lang, "Disattiva", "Turn off"),
			(PropType.Stairs or PropType.Portal, _) => T(lang, "Attiva", "Turn on"),
			(_, PropState.Open) => T(lang, "Chiudi", "Close"),
			_ => T(lang, "Apri", "Open")
		};

		///	<summary>The text "It does not move: {type}.", with type and state, in the reader's language.</summary>
		public static string PropStuck(PropType type, PropState state, LanguageCode lang) =>
			T(lang, $"Non si muove: {PropStateName(type, state, lang).ToLowerInvariant()}.", $"It does not move: {PropStateName(type, state, lang).ToLowerInvariant()}.");

		///	<summary>The text "The players can use it", in the reader's language.</summary>
		public static string PropPlayers(LanguageCode lang) => T(lang, "I giocatori possono usarlo", "The players can use it");

		///	<summary>The text "Objects", in the reader's language.</summary>
		public static string PropAdd(LanguageCode lang) => T(lang, "Oggetti", "Objects");

		///	<summary>The text "State", in the reader's language.</summary>
		public static string ToolState(LanguageCode lang) => T(lang, "Stato", "State");

		// ===== The layout of the table: dock, side panel, quick sheet =====

		///	<summary>The text "Round", the same in both languages.</summary>
		public static string VttRoundWord(LanguageCode lang) => "Round";

		///	<summary>The text "Dice", in the reader's language.</summary>
		public static string VttDiceShort(LanguageCode lang) => T(lang, "Dadi", "Dice");

		///	<summary>The text "Tokens", in the reader's language.</summary>
		public static string VttTokensShort(LanguageCode lang) => T(lang, "Segnalini", "Tokens");

		///	<summary>The text "Rolls", in the reader's language.</summary>
		public static string VttTabRolls(LanguageCode lang) => T(lang, "Tiri", "Rolls");

		///	<summary>The text "Roll log", in the reader's language.</summary>
		public static string VttRollLog(LanguageCode lang) => T(lang, "Log dei tiri", "Roll log");

		///	<summary>The text "Tokens and map", in the reader's language.</summary>
		public static string VttTokensMap(LanguageCode lang) => T(lang, "Segnalini e mappa", "Tokens and map");

		///	<summary>The text "Hide the panel", in the reader's language.</summary>
		public static string VttPanelHide(LanguageCode lang) => T(lang, "Nascondi il pannello", "Hide the panel");

		///	<summary>The text "Show the panel", in the reader's language.</summary>
		public static string VttPanelShow(LanguageCode lang) => T(lang, "Mostra il pannello", "Show the panel");

		///	<summary>The text "Open the dice console", in the reader's language.</summary>
		public static string VttOpenDice(LanguageCode lang) => T(lang, "Apri la console dei dadi", "Open the dice console");

		///	<summary>The text "Sheet", in the reader's language.</summary>
		public static string VttQuickSheet(LanguageCode lang) => T(lang, "Scheda", "Sheet");

		///	<summary>The text "Quick sheet on the side", in the reader's language.</summary>
		public static string VttQuickSheetOpen(LanguageCode lang) => T(lang, "Scheda rapida a lato", "Quick sheet on the side");

		///	<summary>The text "Open the full sheet", in the reader's language.</summary>
		public static string VttQuickSheetFull(LanguageCode lang) => T(lang, "Apri la scheda completa", "Open the full sheet");

		///	<summary>The text "Hit points", in the reader's language.</summary>
		public static string VttHitPointsShort(LanguageCode lang) => T(lang, "Punti ferita", "Hit points");

		///	<summary>The text "Saving throws", in the reader's language.</summary>
		public static string VttSaves(LanguageCode lang) => T(lang, "Tiri salvezza", "Saving throws");

		///	<summary>The text "Passive senses", in the reader's language.</summary>
		public static string VttPassives(LanguageCode lang) => T(lang, "Sensi passivi", "Passive senses");

		///	<summary>The text "Skills", in the reader's language.</summary>
		public static string VttSkills(LanguageCode lang) => T(lang, "Abilità", "Skills");

		///	<summary>The text "Attacks", in the reader's language.</summary>
		public static string VttQuickAttacks(LanguageCode lang) => T(lang, "Attacchi", "Attacks");

		///	<summary>The text "On the map ({count})", with count, in the reader's language.</summary>
		public static string VttOnMap(int count, LanguageCode lang) => T(lang, $"Sulla mappa ({count})", $"On the map ({count})");

		///	<summary>The text of an empty list "No tokens on the map.", in the reader's language.</summary>
		public static string VttOnMapEmpty(LanguageCode lang) => T(lang, "Nessun segnalino sulla mappa.", "No tokens on the map.");

		///	<summary>The text "Center", in the reader's language.</summary>
		public static string VttCenter(LanguageCode lang) => T(lang, "Centra", "Center");

		///	<summary>The text "Proficiency", in the reader's language.</summary>
		public static string VttProficiency(LanguageCode lang) => T(lang, "Competenza", "Proficiency");

		///	<summary>The text "Bonus", the same in both languages.</summary>
		public static string VttBonus(LanguageCode lang) => "Bonus";

		///	<summary>The text "Walking", in the reader's language.</summary>
		public static string VttWalk(LanguageCode lang) => T(lang, "Camminata", "Walking");

		///	<summary>The text "Speed", in the reader's language.</summary>
		public static string VttSpeed(LanguageCode lang) => T(lang, "Velocità", "Speed");

		///	<summary>The text "Armor", in the reader's language.</summary>
		public static string VttArmor(LanguageCode lang) => T(lang, "Armatura", "Armor");

		///	<summary>The text "Class (AC)", in the reader's language.</summary>
		public static string VttArmorClass(LanguageCode lang) => T(lang, "Classe (CA)", "Class (AC)");

		///	<summary>The text "Perception", in the reader's language.</summary>
		public static string VttPassivePerception(LanguageCode lang) => T(lang, "Percezione", "Perception");

		///	<summary>The text "Investigation", in the reader's language.</summary>
		public static string VttPassiveInvestigation(LanguageCode lang) => T(lang, "Indagare", "Investigation");

		///	<summary>The text "Insight", in the reader's language.</summary>
		public static string VttPassiveInsight(LanguageCode lang) => T(lang, "Intuizione", "Insight");

		///	<summary>The text "At the table", in the reader's language.</summary>
		public static string VttNpcPersonality(LanguageCode lang) => T(lang, "Al tavolo", "At the table");

		///	<summary>The text "Secrets", in the reader's language.</summary>
		public static string VttNpcSecrets(LanguageCode lang) => T(lang, "Segreti", "Secrets");

		///	<summary>The text "Traits", in the reader's language.</summary>
		public static string VttTraits(LanguageCode lang) => T(lang, "Tratti", "Traits");

		///	<summary>The text "Actions", in the reader's language.</summary>
		public static string VttActions(LanguageCode lang) => T(lang, "Azioni", "Actions");

		///	<summary>The text "Bonus actions", in the reader's language.</summary>
		public static string VttBonusActions(LanguageCode lang) => T(lang, "Azioni bonus", "Bonus actions");

		///	<summary>The text "Reactions", in the reader's language.</summary>
		public static string VttReactions(LanguageCode lang) => T(lang, "Reazioni", "Reactions");

		///	<summary>The text "Legendary actions", in the reader's language.</summary>
		public static string VttLegendary(LanguageCode lang) => T(lang, "Azioni leggendarie", "Legendary actions");

		///	<summary>The text "Below", in the reader's language.</summary>
		public static string ToolBelow(LanguageCode lang) => T(lang, "Sotto", "Below");

		///	<summary>The text "Assign", in the reader's language.</summary>
		public static string ToolAssign(LanguageCode lang) => T(lang, "Assegna", "Assign");

		///	<summary>The text "Back", in the reader's language.</summary>
		public static string ToolBack(LanguageCode lang) => T(lang, "Indietro", "Back");

		///	<summary>The text "Heal", in the reader's language.</summary>
		public static string ToolHeal(LanguageCode lang) => T(lang, "Cura", "Heal");

		///	<summary>The text "Damage", in the reader's language.</summary>
		public static string ToolDamage(LanguageCode lang) => T(lang, "Danno", "Damage");

		///	<summary>The text "Amount", in the reader's language.</summary>
		public static string ToolHpAmount(LanguageCode lang) => T(lang, "Quantità", "Amount");

		///	<summary>The text "Armour class", in the reader's language.</summary>
		public static string ToolArmorClass(LanguageCode lang) => T(lang, "Classe armatura", "Armour class");

		///	<summary>The text "Hit points shown to the players", in the reader's language.</summary>
		public static string ToolHpShown(LanguageCode lang) => T(lang, "PF visibili ai giocatori", "Hit points shown to the players");

		///	<summary>The text "Hit points hidden from the players", in the reader's language.</summary>
		public static string ToolHpHidden(LanguageCode lang) => T(lang, "PF nascosti ai giocatori", "Hit points hidden from the players");

		///	<summary>The text "{name} (copy)", with name, in the reader's language.</summary>
		public static string TokenCopyName(string name, LanguageCode lang) => T(lang, $"{name} (copia)", $"{name} (copy)");

		///	<summary>The text "Temporary HP", in the reader's language.</summary>
		public static string ToolTempHp(LanguageCode lang) => T(lang, "PF temporanei", "Temporary HP");

		///	<summary>The text "Change max HP", in the reader's language.</summary>
		public static string ToolHpMaxEdit(LanguageCode lang) => T(lang, "Modifica PF max", "Change max HP");

		///	<summary>The text "Current HP", in the reader's language.</summary>
		public static string ToolHpNow(LanguageCode lang) => T(lang, "PF attuali", "Current HP");

		// ===== The table open now =====

		///	<summary>The text "Start the table", in the reader's language.</summary>
		public static string TableOpen(LanguageCode lang) => T(lang, "Avvia il tavolo", "Start the table");

		///	<summary>
		///	The hint "The players get a notice and find the table at the top of the campaign.", in the reader's
		///	language.
		///	</summary>
		public static string TableOpenHint(LanguageCode lang) => T(lang,
			"I giocatori ricevono un avviso e trovano il tavolo in cima alla campagna.", "The players get a notice and find the table at the top of the campaign.");

		///	<summary>The text "Close the table", in the reader's language.</summary>
		public static string TableClose(LanguageCode lang) => T(lang, "Chiudi il tavolo", "Close the table");

		///	<summary>The text "Table open", in the reader's language.</summary>
		public static string TableLive(LanguageCode lang) => T(lang, "Tavolo aperto", "Table open");

		///	<summary>The text "At the table now", in the reader's language.</summary>
		public static string TableLiveNow(LanguageCode lang) => T(lang, "Al tavolo ora", "At the table now");

		///	<summary>
		///	The title "The table of “{campaign}” is open", with campaign, in the reader's language.
		///	</summary>
		public static string TableLiveTitle(string campaign, LanguageCode lang) => T(lang, $"Il tavolo di «{campaign}» è aperto", $"The table of “{campaign}” is open");

		///	<summary>The text "Session in progress", in the reader's language.</summary>
		public static string TableSessionLive(LanguageCode lang) => T(lang, "Sessione in corso", "Session in progress");

		///	<summary>Who opened the table and at what time, in the reader's language.</summary>
		public static string TableOpenedBy(string name, DateTimeOffset at, LanguageCode lang)
		{
			var time = at.ToLocalTime().ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
			return string.IsNullOrWhiteSpace(name)
				? T(lang, $"Aperto alle {time}", $"Opened at {time}")
				: T(lang, $"Aperto da {name} alle {time}", $"Opened by {name} at {time}");
		}

		///	<summary>The text "Join the table", in the reader's language.</summary>
		public static string TableJoin(LanguageCode lang) => T(lang, "Entra al tavolo", "Join the table");

		///	<summary>The text "Notify me outside this tab too", in the reader's language.</summary>
		public static string TableNotifyMe(LanguageCode lang) => T(lang, "Avvisami anche fuori dalla scheda", "Notify me outside this tab too");

		///	<summary>The text "Browser notices on", in the reader's language.</summary>
		public static string TableNotifyOn(LanguageCode lang) => T(lang, "Avvisi del browser attivi", "Browser notices on");

		///	<summary>The text "Dismiss", in the reader's language.</summary>
		public static string TableDismiss(LanguageCode lang) => T(lang, "Chiudi l'avviso", "Dismiss");

		// ===== Fighting on the map: aiming, casting, dropped weapons, loot =====

		///	<summary>The text "Replace the picture", in the reader's language.</summary>
		public static string MapReplaceImage(LanguageCode lang) => T(lang, "Sostituisci immagine", "Replace the picture");

		///	<summary>The text "Open the item's card", in the reader's language.</summary>
		public static string VttGroundInfo(LanguageCode lang) => T(lang, "Apri la scheda dell'oggetto", "Open the item's card");

		///	<summary>
		///	The text "Next to &lt;strong&gt;{who}&lt;/strong&gt; (within 5 ft)", with who, in the reader's language.
		///	</summary>
		public static string VttGroundNext(string who, LanguageCode lang) => T(lang, $"Accanto a <strong>{who}</strong> (entro 1,5 m)", $"Next to <strong>{who}</strong> (within 5 ft)");

		///	<summary>The text "Costs: the action of the turn", in the reader's language.</summary>
		public static string VttGroundCost(LanguageCode lang) => T(lang, "Costa: l'azione del turno", "Costs: the action of the turn");

		///	<summary>The text "Who takes it", in the reader's language.</summary>
		public static string VttGroundWho(LanguageCode lang) => T(lang, "Chi lo prende", "Who takes it");

		///	<summary>The text "Put in the pack", in the reader's language.</summary>
		public static string VttGroundPack(LanguageCode lang) => T(lang, "Metti nello zaino", "Put in the pack");

		///	<summary>The text "Take in hand", in the reader's language.</summary>
		public static string VttGroundWield(LanguageCode lang) => T(lang, "Prendi e impugna", "Take in hand");

		///	<summary>
		///	The text "Too far to pick it up ({distance})", with distance, in the reader's language.
		///	</summary>
		public static string VttGroundFar(string distance, LanguageCode lang) => T(lang, $"Troppo lontano per raccoglierlo ({distance})", $"Too far to pick it up ({distance})");

		///	<summary>The text "None of your tokens is on the map", in the reader's language.</summary>
		public static string VttGroundNobody(LanguageCode lang) => T(lang, "Nessun tuo segnalino sulla mappa", "None of your tokens is on the map");

		///	<summary>
		///	The hint "Move one of your tokens to a cell next to it (within 5 ft) to take it.", in the reader's
		///	language.
		///	</summary>
		public static string VttGroundFarHint(LanguageCode lang) => T(lang, "Muovi un tuo segnalino in una casella accanto (entro 1,5 m) per prenderlo.", "Move one of your tokens to a cell next to it (within 5 ft) to take it.");

		///	<summary>The text "{who} takes it in hand.", with who, in the reader's language.</summary>
		public static string VttTakenInHand(string who, LanguageCode lang) => T(lang, $"{who} lo impugna.", $"{who} takes it in hand.");

		///	<summary>The text "Read only", in the reader's language.</summary>
		public static string VttSheetReadOnly(LanguageCode lang) => T(lang, "Sola lettura", "Read only");

		///	<summary>The hint "An ally's sheet: you see it, you do not use it.", in the reader's language.</summary>
		public static string VttSheetReadOnlyHint(LanguageCode lang) => T(lang, "La scheda di un alleato: la vedi, non la usi.", "An ally's sheet: you see it, you do not use it.");

		///	<summary>
		///	The text "{attack}: pick the target on the map", with attack, in the reader's language.
		///	</summary>
		public static string VttAimStart(string attack, LanguageCode lang) => T(lang, $"{attack}: scegli il bersaglio sulla mappa", $"{attack}: pick the target on the map");

		///	<summary>
		///	The hint "Click a highlighted target (yellow: with disadvantage). Esc to cancel.", in the reader's
		///	language.
		///	</summary>
		public static string VttAimHint(LanguageCode lang) => T(lang, "Clic su un bersaglio evidenziato (giallo: con svantaggio). Esc per annullare.", "Click a highlighted target (yellow: with disadvantage). Esc to cancel.");

		///	<summary>The name of each value of key, in the reader's language.</summary>
		public static string VttMetamagicName(string key, LanguageCode lang) => key switch
		{
			"careful" => T(lang, "Incantesimo preciso", "Careful Spell"),
			"distant" => T(lang, "Incantesimo distante", "Distant Spell"),
			"empowered" => T(lang, "Incantesimo potenziato", "Empowered Spell"),
			"extended" => T(lang, "Incantesimo esteso", "Extended Spell"),
			"heightened" => T(lang, "Incantesimo intensificato", "Heightened Spell"),
			"quickened" => T(lang, "Incantesimo rapido", "Quickened Spell"),
			"seeking" => T(lang, "Incantesimo mirato", "Seeking Spell"),
			"subtle" => T(lang, "Incantesimo celato", "Subtle Spell"),
			"transmuted" => T(lang, "Incantesimo trasmutato", "Transmuted Spell"),
			_ => T(lang, "Incantesimo raddoppiato", "Twinned Spell")
		};

		///	<summary>The hint of each value of key, in the reader's language.</summary>
		public static string VttMetamagicHint(string key, LanguageCode lang) => key switch
		{
			"careful" => T(lang, "Scegli le creature che superano da sole il tiro salvezza (nessun danno se il successo dimezza)", "Choose the creatures that succeed on the save by themselves (no damage where a success halves it)"),
			"distant" => T(lang, "Gittata raddoppiata; a contatto diventa 9 metri", "Twice the range; a touch becomes 30 feet"),
			"empowered" => T(lang, "Ritira i dadi dei danni più bassi (fino al modificatore di Carisma)", "Reroll the lowest damage dice (up to the Charisma modifier)"),
			"heightened" => T(lang, "Un bersaglio ha svantaggio al tiro salvezza", "One target has disadvantage on the save"),
			"quickened" => T(lang, "Lanciato come azione bonus invece che come azione", "Cast as a bonus action instead of an action"),
			"seeking" => T(lang, "Se l'attacco manca, il d20 si ritira una volta", "If the attack misses, the d20 is rolled again once"),
			"transmuted" => T(lang, "Cambia il tipo di danni con un altro della lista", "Change the damage type to another of the list"),
			"subtle" => T(lang, "Lanciato senza componenti verbali né somatiche", "Cast without verbal or somatic components"),
			"extended" => T(lang, "Durata raddoppiata (fino a 24 ore)", "Twice the duration (up to 24 hours)"),
			"twinned" => T(lang, "Un secondo bersaglio per un incantesimo che ne colpisce uno solo", "A second target for a spell that has only one"),
			_ => string.Empty
		};

		///	<summary>
		///	The text "Twinned Spell works only on a spell with a single target other than the caster.", in the
		///	reader's language.
		///	</summary>
		public static string VttTwinnedNo(LanguageCode lang) => T(lang,
			"Incantesimo raddoppiato vale solo per un incantesimo con un solo bersaglio, che non sia l'incantatore.",
			"Twinned Spell works only on a spell with a single target other than the caster.");

		///	<summary>
		///	The text "Twinned Spell: first target {first}, choose the second", with first, in the reader's language.
		///	</summary>
		public static string VttTwinnedSecond(string first, LanguageCode lang) => T(lang, $"Incantesimo raddoppiato: primo bersaglio {first}, scegli il secondo", $"Twinned Spell: first target {first}, choose the second");

		///	<summary>The text "Choose a target other than the first", in the reader's language.</summary>
		public static string VttTwinnedOther(LanguageCode lang) => T(lang, "Scegli un bersaglio diverso dal primo", "Choose a target other than the first");

		///	<summary>
		///	The text "twice the duration ({duration} × 2, up to 24 hours)", with duration, in the reader's language.
		///	</summary>
		public static string VttExtendedDone(string? duration, LanguageCode lang) => T(lang,
			string.IsNullOrWhiteSpace(duration) ? "durata raddoppiata" : $"durata raddoppiata ({duration} × 2, max 24 ore)",
			string.IsNullOrWhiteSpace(duration) ? "twice the duration" : $"twice the duration ({duration} × 2, up to 24 hours)");

		///	<summary>The text "without verbal or somatic components", in the reader's language.</summary>
		public static string VttSubtleDone(LanguageCode lang) => T(lang, "senza componenti verbali né somatiche", "without verbal or somatic components");

		///	<summary>
		///	The text "{who} cannot cast spells: {condition}.", with who and condition, in the reader's language.
		///	</summary>
		public static string VttCastDown(string who, string condition, LanguageCode lang) => T(lang,
			$"{who} non può lanciare incantesimi: è {condition.ToLowerInvariant()}.", $"{who} cannot cast spells: {condition.ToLowerInvariant()}.");

		///	<summary>
		///	The text "{who} is inside {spell}: no verbal components (Subtle Spell does without them).", with who and
		///	spell, in the reader's language.
		///	</summary>
		public static string VttCastSilenced(string who, string spell, LanguageCode lang) => T(lang,
			$"{who} è dentro {spell}: niente componenti verbali (Incantesimo celato le evita).", $"{who} is inside {spell}: no verbal components (Subtle Spell does without them).");

		///	<summary>
		///	The text "A free hand is needed for the somatic components (or a focus in hand when…", in the reader's
		///	language.
		///	</summary>
		public static string VttCastNoHand(LanguageCode lang) => T(lang,
			"Serve una mano libera per le componenti somatiche (o un focus in mano se l'incantesimo ha componenti materiali, o il talento Incantatore da guerra).",
			"A free hand is needed for the somatic components (or a focus in hand when the spell has a material component, or the War Caster feat).");

		///	<summary>
		///	The text "The material components are needed: a spellcasting focus or a component…", in the reader's
		///	language.
		///	</summary>
		public static string VttCastNoFocus(LanguageCode lang) => T(lang,
			"Servono le componenti materiali: un focus da incantatore o una borsa per componenti nell'equipaggiamento.",
			"The material components are needed: a spellcasting focus or a component pouch in the equipment.");

		///	<summary>The text "Costly component: {material}", with material, in the reader's language.</summary>
		public static string VttCastMaterial(string material, LanguageCode lang) => T(lang, $"Componente con un costo: {material}", $"Costly component: {material}");

		///	<summary>The text "Item of the pack to spend", in the reader's language.</summary>
		public static string VttCastMaterialPick(LanguageCode lang) => T(lang, "Oggetto dello zaino da consumare", "Item of the pack to spend");

		///	<summary>The text "I have it, cast", in the reader's language.</summary>
		public static string VttCastMaterialHave(LanguageCode lang) => T(lang, "Ce l'ho, lancia", "I have it, cast");

		///	<summary>The text "Spend and cast", in the reader's language.</summary>
		public static string VttCastMaterialSpend(LanguageCode lang) => T(lang, "Consuma e lancia", "Spend and cast");

		///	<summary>The text "Cast anyway", in the reader's language.</summary>
		public static string VttCastForce(LanguageCode lang) => T(lang, "Lancia comunque", "Cast anyway");

		///	<summary>
		///	The hint "The master's call: the casting ignores the requirement", in the reader's language.
		///	</summary>
		public static string VttCastForceHint(LanguageCode lang) => T(lang, "Decisione del master: il lancio ignora il requisito", "The master's call: the casting ignores the requirement");

		///	<summary>The text "{ready}/{all} ready", with ready and all, in the reader's language.</summary>
		public static string VttInitReady(int ready, int all, LanguageCode lang) => T(lang, $"{ready}/{all} pronti", $"{ready}/{all} ready");

		///	<summary>The text "Roll ({missing})", with missing, in the reader's language.</summary>
		public static string VttRollMissing(int missing, LanguageCode lang) => T(lang, $"Tira ({missing})", $"Roll ({missing})");

		///	<summary>The text "Next:", in the reader's language.</summary>
		public static string VttThen(LanguageCode lang) => T(lang, "Poi:", "Next:");

		///	<summary>The text "Next turn: {name}", with name, in the reader's language.</summary>
		public static string VttNextUp(string name, LanguageCode lang) => T(lang, $"Turno successivo: {name}", $"Next turn: {name}");

		///	<summary>The text "Treasure", in the reader's language.</summary>
		public static string ToolTreasure(LanguageCode lang) => T(lang, "Tesori", "Treasure");

		///	<summary>The hint "Put an item of the party's treasure in the chest", in the reader's language.</summary>
		public static string VttChestTreasureHint(LanguageCode lang) => T(lang, "Metti nel forziere un oggetto del tesoro del gruppo", "Put an item of the party's treasure in the chest");

		///	<summary>
		///	The text "The party's treasure is empty: add items from the Treasure section.", in the reader's language.
		///	</summary>
		public static string VttChestTreasureNone(LanguageCode lang) => T(lang, "Il tesoro del gruppo è vuoto: aggiungi oggetti dalla sezione Tesoro.", "The party's treasure is empty: add items from the Treasure section.");

		///	<summary>The text "Put", in the reader's language.</summary>
		public static string VttChestPut(LanguageCode lang) => T(lang, "Metti", "Put");

		///	<summary>The text "Arcane Apotheosis", in the reader's language.</summary>
		public static string VttApotheosis(LanguageCode lang) => T(lang, "Apoteosi arcana", "Arcane Apotheosis");

		///	<summary>
		///	The hint "With Innate Sorcery active: one Metamagic option for free this turn", in the reader's language.
		///	</summary>
		public static string VttApotheosisHint(LanguageCode lang) => T(lang,
			"Con la Stregoneria innata attiva: un'opzione di metamagia gratis in questo turno",
			"With Innate Sorcery active: one Metamagic option for free this turn");

		///	<summary>The text "{cost} SP", with cost, in the reader's language.</summary>
		public static string VttMetamagicCost(int cost, LanguageCode lang) => T(lang, $"{cost} PS", $"{cost} SP");

		///	<summary>The text "Sorcery Points: {left}", with left, in the reader's language.</summary>
		public static string VttMetamagicPoints(int left, LanguageCode lang) => T(lang, $"Punti stregoneria: {left}", $"Sorcery Points: {left}");

		///	<summary>The text "Summons and mounts", in the reader's language.</summary>
		public static string VttCompanions(LanguageCode lang) => T(lang, "Evocazioni e cavalcature", "Summons and mounts");

		///	<summary>The hint "Creature to summon (e.g. Owl, Wolf)", in the reader's language.</summary>
		public static string VttSummonHint(LanguageCode lang) => T(lang, "Creatura da evocare (es. Gufo, Lupo)", "Creature to summon (e.g. Owl, Wolf)");

		///	<summary>The text "Acts right after me", in the reader's language.</summary>
		public static string VttSummonShare(LanguageCode lang) => T(lang, "Agisce subito dopo di me", "Acts right after me");

		///	<summary>The text "Summon", in the reader's language.</summary>
		public static string VttSummon(LanguageCode lang) => T(lang, "Evoca", "Summon");

		///	<summary>What came ("Wolf ×8 on the map"), in the reader's language.</summary>
		public static string VttSummonDone(string what, int came, int called, LanguageCode lang) =>
			(came == 1 ? T(lang, $"{what} è sulla mappa.", $"{what} is on the map.") : T(lang, $"{what} ×{came} sulla mappa.", $"{what} ×{came} on the map."))
			+ (came < called ? T(lang, $" Per gli altri {called - came} non c'è spazio.", $" There is no room for the other {called - came}.") : string.Empty);

		///	<summary>No free cell for what a spell calls, in the reader's language.</summary>
		public static string VttSummonNoRoom(string with, LanguageCode lang) => T(lang, $"{with}: nessuna casella libera in vista entro la gittata.", $"{with}: no free cell in sight within range.");

		///	<summary>The label of the choice of the creature, in the reader's language.</summary>
		public static string VttSummonWhat(LanguageCode lang) => T(lang, "Cosa evocare", "What to summon");

		///	<summary>The challenge rating of a creature to summon ("CR 1/4"), in the reader's language.</summary>
		public static string VttSummonRating(decimal rating, LanguageCode lang) =>
			$"{T(lang, "GS", "CR")} {(rating == 0.125m ? "1/8" : rating == 0.25m ? "1/4" : rating == 0.5m ? "1/2" : rating.ToString("0", System.Globalization.CultureInfo.InvariantCulture))}";

		///	<summary>What to do to place the next one, in the reader's language.</summary>
		public static string VttSummonPlace(string what, int number, int count, LanguageCode lang) => count == 1
			? T(lang, $"Scegli una casella evidenziata per {what}", $"Choose a highlighted cell for {what}")
			: T(lang, $"{what} {number} di {count}: scegli una casella evidenziata", $"{what} {number} of {count}: choose a highlighted cell");

		///	<summary>The label of the button that places the others by itself, in the reader's language.</summary>
		public static string VttSummonOthers(LanguageCode lang) => T(lang, "Posiziona tu gli altri", "Place the others for me");

		///	<summary>The label of the button that stops calling, in the reader's language.</summary>
		public static string VttSummonEnough(LanguageCode lang) => T(lang, "Bastano questi", "These are enough");

		///	<summary>
		///	The text "No creature of the compendium is called “{name}”.", with name, in the reader's language.
		///	</summary>
		public static string VttSummonUnknown(string name, LanguageCode lang) => T(lang, $"Nessuna creatura del compendio si chiama «{name}».", $"No creature of the compendium is called “{name}”.");

		///	<summary>The text "Dismiss", in the reader's language.</summary>
		public static string VttDismiss(LanguageCode lang) => T(lang, "Congeda", "Dismiss");

		///	<summary>The text "Mount {mount}", with mount, in the reader's language.</summary>
		public static string VttMount(string mount, LanguageCode lang) => T(lang, $"Monta su {mount}", $"Mount {mount}");

		///	<summary>
		///	The text "{rider} rides {mount}: they move together.", with rider and mount, in the reader's language.
		///	</summary>
		public static string VttMounted(string rider, string mount, LanguageCode lang) => T(lang, $"{rider} è in sella a {mount}: si muovono insieme.", $"{rider} rides {mount}: they move together.");

		///	<summary>The text "Riding {mount}", with mount, in the reader's language.</summary>
		public static string VttRiding(string mount, LanguageCode lang) => T(lang, $"In sella a {mount}", $"Riding {mount}");

		///	<summary>The text "Dismount", in the reader's language.</summary>
		public static string VttDismount(LanguageCode lang) => T(lang, "Smonta", "Dismount");

		///	<summary>The text "Aura", in the reader's language.</summary>
		public static string VttAura(LanguageCode lang) => T(lang, "Aura", "Aura");

		///	<summary>
		///	The text "{name}: {reach} around, {every creature}", with name, reach and enemies, in the reader's
		///	language.
		///	</summary>
		public static string VttAuraLine(string name, string reach, bool enemies, LanguageCode lang) =>
			T(lang, $"{name}: {reach} attorno, {(enemies ? "solo i nemici" : "ogni creatura")}", $"{name}: {reach} around, {(enemies ? "enemies only" : "every creature")}");

		///	<summary>The text "Name (e.g. Aura of Protection)", in the reader's language.</summary>
		public static string VttAuraName(LanguageCode lang) => T(lang, "Nome (es. Aura di protezione)", "Name (e.g. Aura of Protection)");

		///	<summary>The text "Radius in cells", in the reader's language.</summary>
		public static string VttAuraRadius(LanguageCode lang) => T(lang, "Raggio in caselle", "Radius in cells");

		///	<summary>The text "Enemies only", in the reader's language.</summary>
		public static string VttAuraEnemies(LanguageCode lang) => T(lang, "Solo i nemici", "Enemies only");

		///	<summary>The text "Add the aura", in the reader's language.</summary>
		public static string VttAuraAdd(LanguageCode lang) => T(lang, "Aggiungi l'aura", "Add the aura");

		///	<summary>The text "Remove the aura", in the reader's language.</summary>
		public static string VttAuraRemove(LanguageCode lang) => T(lang, "Togli l'aura", "Remove the aura");

		///	<summary>
		///	The text "“{name}” moves with {who}: whoever enters it or starts a turn in it is told.", with name and
		///	who, in the reader's language.
		///	</summary>
		public static string VttAuraSet(string name, string who, LanguageCode lang) => T(lang, $"«{name}» si muove con {who}: chi entra o inizia il turno dentro viene segnalato.", $"“{name}” moves with {who}: whoever enters it or starts a turn in it is told.");

		///	<summary>The text "Turn your phone", in the reader's language.</summary>
		public static string VttRotate(LanguageCode lang) => T(lang, "Ruota il telefono", "Turn your phone");

		///	<summary>
		///	The hint "The virtual tabletop needs the screen sideways: the map, the tools and the…", in the reader's
		///	language.
		///	</summary>
		public static string VttRotateHint(LanguageCode lang) => T(lang, "Il tavolo virtuale ha bisogno dello schermo in orizzontale: la mappa, gli strumenti e le schede non stanno in verticale.", "The virtual tabletop needs the screen sideways: the map, the tools and the cards do not fit upright.");

		///	<summary>The text "Back to the campaign", in the reader's language.</summary>
		public static string VttRotateBack(LanguageCode lang) => T(lang, "Torna alla campagna", "Back to the campaign");

		///	<summary>The text of each value of state, in the reader's language.</summary>
		public static string VttConnection(int state, LanguageCode lang) => state switch
		{
			0 => T(lang, "In linea", "Online"),
			1 => T(lang, "Riconnessione…", "Reconnecting…"),
			_ => T(lang, "Disconnesso", "Offline")
		};

		///	<summary>The text "Connected to the table: moves arrive at once", in the reader's language.</summary>
		public static string VttConnectionLive(LanguageCode lang) => T(lang, "Collegato al tavolo: le mosse arrivano subito", "Connected to the table: moves arrive at once");

		///	<summary>The text "The server did not answer: trying again", in the reader's language.</summary>
		public static string VttConnectionRetry(LanguageCode lang) => T(lang, "Il server non ha risposto: nuovo tentativo in corso", "The server did not answer: trying again");

		///	<summary>
		///	The text "No contact since {since}: moves made now may not get through. The table…", with since, in the
		///	reader's language.
		///	</summary>
		public static string VttConnectionLost(DateTime since, LanguageCode lang) => T(lang,
			$"Nessun contatto dalle {since:HH:mm:ss}: le mosse fatte ora potrebbero non arrivare. Il tavolo si aggiorna da solo appena torna la rete",
			$"No contact since {since:HH:mm:ss}: moves made now may not get through. The table updates itself as soon as the network is back");

		///	<summary>The text "Go through: {who}", with who, in the reader's language.</summary>
		public static string VttTravel(string who, LanguageCode lang) => T(lang, $"Passa: {who}", $"Go through: {who}");

		///	<summary>
		///	The hint "Bring one of your creatures next to it to go through", in the reader's language.
		///	</summary>
		public static string VttTravelHint(LanguageCode lang) => T(lang, "Avvicina una tua creatura per passare", "Bring one of your creatures next to it to go through");

		///	<summary>The text "{who} arrived: {where}.", with who and where, in the reader's language.</summary>
		public static string VttTravelled(string who, string where, LanguageCode lang) => T(lang, $"{who} è arrivato: {where}.", $"{who} arrived: {where}.");

		///	<summary>The text "The players' table now shows this map.", in the reader's language.</summary>
		public static string VttTravelShown(LanguageCode lang) => T(lang, "Il tavolo dei giocatori ora mostra questa mappa.", "The players' table now shows this map.");

		///	<summary>The text "Open “{map}”", with map, in the reader's language.</summary>
		public static string VttTravelGo(string map, LanguageCode lang) => T(lang, $"Apri «{map}»", $"Open “{map}”");

		///	<summary>The text of each value of reason, in the reader's language.</summary>
		public static string VttTravelFailed(string? reason, LanguageCode lang) => reason switch
		{
			"inactive" => T(lang, "Non è attivo.", "It is not active."),
			"far" => T(lang, "Troppo lontano: avvicinati.", "Too far: get next to it."),
			"turn" => T(lang, "Non è il suo turno.", "It is not its turn."),
			"nowhere" => T(lang, "Non porta ancora da nessuna parte.", "It leads nowhere yet."),
			"full" => T(lang, "Non c'è spazio dall'altra parte.", "There is no room at the other end."),
			_ => T(lang, "Non si passa.", "It cannot be crossed.")
		};

		///	<summary>The text "Link", in the reader's language.</summary>
		public static string ToolLink(LanguageCode lang) => T(lang, "Collega", "Link");

		///	<summary>The text "Leads to", in the reader's language.</summary>
		public static string VttLinkTo(LanguageCode lang) => T(lang, "Porta a", "Leads to");

		///	<summary>The text "Nowhere", in the reader's language.</summary>
		public static string VttLinkNone(LanguageCode lang) => T(lang, "Da nessuna parte", "Nowhere");

		///	<summary>The text "Both ways", in the reader's language.</summary>
		public static string VttLinkBoth(LanguageCode lang) => T(lang, "Anche al ritorno", "Both ways");

		///	<summary>
		///	The text of an empty list "Add other stairs or another portal (on another map too) to link them.", in the
		///	reader's language.
		///	</summary>
		public static string VttLinkEmpty(LanguageCode lang) => T(lang, "Aggiungi altre scale o un altro portale (anche su un'altra mappa) per collegarli.", "Add other stairs or another portal (on another map too) to link them.");

		///	<summary>The text "Monster drawer", in the reader's language.</summary>
		public static string VttMonsterDrawer(LanguageCode lang) => T(lang, "Cassetto mostri", "Monster drawer");

		///	<summary>
		///	The hint "Search a monster and press the drawer next to it to gather several, then…", in the reader's
		///	language.
		///	</summary>
		public static string VttDrawerHint(LanguageCode lang) => T(lang, "Cerca un mostro e premi il cassetto accanto per raccoglierne più copie, poi piazzale insieme o salvale come gruppo", "Search a monster and press the drawer next to it to gather several, then place them together or save them as a group");

		///	<summary>The text "Put in the drawer", in the reader's language.</summary>
		public static string VttDrawerAdd(LanguageCode lang) => T(lang, "Metti nel cassetto", "Put in the drawer");

		///	<summary>The text "Place hidden from the players", in the reader's language.</summary>
		public static string VttDrawerHidden(LanguageCode lang) => T(lang, "Piazza nascosti ai giocatori", "Place hidden from the players");

		///	<summary>
		///	The text "Place {count} in the middle of the view", with count, in the reader's language.
		///	</summary>
		public static string VttDrawerPlace(int count, LanguageCode lang) => T(lang, $"Piazza {count} al centro della vista", $"Place {count} in the middle of the view");

		///	<summary>The text "Empty", in the reader's language.</summary>
		public static string VttDrawerClear(LanguageCode lang) => T(lang, "Svuota", "Empty");

		///	<summary>The text "Group name (e.g. Goblin patrol)", in the reader's language.</summary>
		public static string VttGroupName(LanguageCode lang) => T(lang, "Nome del gruppo (es. Pattuglia goblin)", "Group name (e.g. Goblin patrol)");

		///	<summary>The text "Save group", in the reader's language.</summary>
		public static string VttGroupSave(LanguageCode lang) => T(lang, "Salva gruppo", "Save group");

		///	<summary>The text "Saved groups", in the reader's language.</summary>
		public static string VttGroups(LanguageCode lang) => T(lang, "Gruppi salvati", "Saved groups");

		///	<summary>The text "Saved groups", in the reader's language.</summary>
		public static string VttGroupsShow(LanguageCode lang) => T(lang, "Gruppi salvati", "Saved groups");

		///	<summary>The text "Place the group in the middle of the view", in the reader's language.</summary>
		public static string VttGroupPlace(LanguageCode lang) => T(lang, "Piazza il gruppo al centro della vista", "Place the group in the middle of the view");

		///	<summary>The text "Open in the drawer", in the reader's language.</summary>
		public static string VttGroupEdit(LanguageCode lang) => T(lang, "Apri nel cassetto", "Open in the drawer");

		///	<summary>The text "Delete the group", in the reader's language.</summary>
		public static string VttGroupDelete(LanguageCode lang) => T(lang, "Elimina il gruppo", "Delete the group");

		///	<summary>The text "{count} monsters placed.", with count, in the reader's language.</summary>
		public static string VttPlaced(int count, LanguageCode lang) => T(lang, count == 1 ? "Piazzato 1 mostro." : $"Piazzati {count} mostri.", count == 1 ? "1 monster placed." : $"{count} monsters placed.");

		///	<summary>The text "There is no free room on the map.", in the reader's language.</summary>
		public static string VttNoRoom(LanguageCode lang) => T(lang, "Non c'è spazio libero sulla mappa.", "There is no free room on the map.");

		///	<summary>
		///	The text "Undo the last edit (Ctrl+Z) · {left} left" when left &gt; 0, else "Nothing to undo", with left,
		///	in the reader's language.
		///	</summary>
		public static string VttUndo(int left, LanguageCode lang) => left > 0
			? T(lang, $"Annulla l'ultima modifica (Ctrl+Z) · {left} disponibili", $"Undo the last edit (Ctrl+Z) · {left} left")
			: T(lang, "Niente da annullare", "Nothing to undo");

		///	<summary>The text "Nothing to undo on this map.", in the reader's language.</summary>
		public static string VttNothingToUndo(LanguageCode lang) => T(lang, "Niente da annullare su questa mappa.", "Nothing to undo on this map.");

		///	<summary>The text of each value of kind, in the reader's language.</summary>
		public static string VttUndone(string kind, LanguageCode lang) => kind switch
		{
			MapUndoKinds.Shapes => T(lang, "Annullata l'ultima modifica ai disegni.", "The last edit of the drawings was undone."),
			MapUndoKinds.Terrain => T(lang, "Annullata l'ultima modifica al terreno.", "The last edit of the terrain was undone."),
			MapUndoKinds.Fog => T(lang, "Annullata l'ultima modifica alla nebbia.", "The last edit of the fog was undone."),
			_ => T(lang, "Annullata l'ultima modifica ai token.", "The last edit of the tokens was undone.")
		};

		///	<summary>The text "Light and vision", in the reader's language.</summary>
		public static string VttLighting(LanguageCode lang) => T(lang, "Luce e visione", "Light and vision");

		///	<summary>The name of each map lighting, in the reader's language.</summary>
		public static string VttLightingName(MapLighting lighting, LanguageCode lang) => lighting switch
		{
			MapLighting.Dim => T(lang, "Penombra", "Dim light"),
			MapLighting.Dark => T(lang, "Buio", "Darkness"),
			_ => T(lang, "Luce piena", "Bright light")
		};

		///	<summary>The text "Dynamic vision", in the reader's language.</summary>
		public static string VttDynamicVision(LanguageCode lang) => T(lang, "Visione dinamica", "Dynamic vision");

		///	<summary>The text "See as the characters", in the reader's language.</summary>
		public static string VttVisionPreview(LanguageCode lang) => T(lang, "Guarda come i PG", "See as the characters");

		///	<summary>The text "Each player sees only what their creatures see", in the reader's language.</summary>
		public static string VttDynamicVisionTip(LanguageCode lang) => T(lang,
			"Ogni giocatore vede solo ciò che vedono le sue creature", "Each player sees only what their creatures see");

		///	<summary>The text "Light and sight", in the reader's language.</summary>
		public static string VttLightAndSight(LanguageCode lang) => T(lang, "Luce e vista", "Light and sight");

		///	<summary>
		///	The text "{name}: bright light {bright}, dim for another {dim}", with name, bright and dim, in the
		///	reader's language.
		///	</summary>
		public static string VttLightLine(string name, string bright, string dim, LanguageCode lang) => T(lang,
			$"{name}: luce intensa {bright}, fioca per altri {dim}", $"{name}: bright light {bright}, dim for another {dim}");

		///	<summary>The text "No light", in the reader's language.</summary>
		public static string VttNoLight(LanguageCode lang) => T(lang, "Nessuna luce", "No light");

		///	<summary>The text "darkvision {range}", with range, in the reader's language.</summary>
		public static string VttDarkvisionLine(string range, LanguageCode lang) => T(lang, $"scurovisione {range}", $"darkvision {range}");

		///	<summary>The text "no darkvision", in the reader's language.</summary>
		public static string VttNoDarkvision(LanguageCode lang) => T(lang, "senza scurovisione", "no darkvision");

		///	<summary>The text "Darkvision", in the reader's language.</summary>
		public static string VttDarkvision(LanguageCode lang) => T(lang, "Scurovisione", "Darkvision");

		///	<summary>The text "from the sheet", in the reader's language.</summary>
		public static string VttFromSheet(LanguageCode lang) => T(lang, "dalla scheda", "from the sheet");

		///	<summary>The text "Set", in the reader's language.</summary>
		public static string VttDarkvisionSave(LanguageCode lang) => T(lang, "Imposta", "Set");

		///	<summary>The text of each value of key, in the reader's language.</summary>
		public static string VttLightPreset(string key, LanguageCode lang) => key switch
		{
			"candle" => T(lang, "Candela", "Candle"),
			"torch" => T(lang, "Torcia", "Torch"),
			"lantern" => T(lang, "Lanterna", "Lantern"),
			"light" => T(lang, "Luce", "Light"),
			"bullseye" => T(lang, "Lanterna a lente", "Bullseye lantern"),
			"daylight" => T(lang, "Luce diurna", "Daylight"),
			_ => T(lang, "Nessuna", "None")
		};

		///	<summary>The text "Grapple", in the reader's language.</summary>
		public static string VttGrapple(LanguageCode lang) => T(lang, "Lotta", "Grapple");

		///	<summary>
		///	The hint "One of the attacks of the Attack action: grapple a creature in reach, which…", in the reader's
		///	language.
		///	</summary>
		public static string VttGrappleHint(LanguageCode lang) => T(lang, "Uno degli attacchi dell'azione Attacco: afferra una creatura a portata, che poi si muove con te (a velocità dimezzata)", "One of the attacks of the Attack action: grapple a creature in reach, which then moves with you (at half speed)");

		///	<summary>The text "Shove", in the reader's language.</summary>
		public static string VttShove(LanguageCode lang) => T(lang, "Spinta", "Shove");

		///	<summary>
		///	The hint "One of the attacks of the Attack action: push a creature in reach 5 feet…", in the reader's
		///	language.
		///	</summary>
		public static string VttShoveHint(LanguageCode lang) => T(lang, "Uno degli attacchi dell'azione Attacco: spingi via di 1,5 m o butta a terra una creatura a portata", "One of the attacks of the Attack action: push a creature in reach 5 feet away or knock it prone");

		///	<summary>
		///	The text "Prone" when kind == "prone", else "Push away", with kind, in the reader's language.
		///	</summary>
		public static string VttShoveKind(string kind, LanguageCode lang) => kind == "prone" ? T(lang, "A terra", "Prone") : T(lang, "Spingi via", "Push away");

		///	<summary>The text "Grappled by {who}: speed 0", with who, in the reader's language.</summary>
		public static string VttGrappledBy(string who, LanguageCode lang) => T(lang, $"Afferrato da {who}: velocità 0", $"Grappled by {who}: speed 0");

		///	<summary>
		///	The text "Grappling {who}: it moves with you, at half speed", with who, in the reader's language.
		///	</summary>
		public static string VttHolding(string who, LanguageCode lang) => T(lang, $"Stai afferrando {who}: si muove con te, a velocità dimezzata", $"Grappling {who}: it moves with you, at half speed");

		///	<summary>The text "Escape", in the reader's language.</summary>
		public static string VttEscape(LanguageCode lang) => T(lang, "Liberati", "Escape");

		///	<summary>
		///	The hint "Takes the action: Athletics or Acrobatics to escape", in the reader's language.
		///	</summary>
		public static string VttEscapeHint(LanguageCode lang) => T(lang, "Usa l'azione: Atletica o Acrobazia per liberarti", "Takes the action: Athletics or Acrobatics to escape");

		///	<summary>The text "Let go", in the reader's language.</summary>
		public static string VttLetGo(LanguageCode lang) => T(lang, "Lascia la presa", "Let go");

		///	<summary>The text "What the conditions stop", in the reader's language.</summary>
		public static string VttLimits(LanguageCode lang) => T(lang, "Cosa impediscono le condizioni", "What the conditions stop");

		///	<summary>The text "Grappled: it cannot move until it escapes.", in the reader's language.</summary>
		public static string VttGrappledMove(LanguageCode lang) => T(lang, "Afferrato: non può muoversi finché non si libera.", "Grappled: it cannot move until it escapes.");

		///	<summary>The text "Something else", in the reader's language.</summary>
		public static string VttReadyOther(LanguageCode lang) => T(lang, "Altro", "Something else");

		///	<summary>The text "What is readied", in the reader's language.</summary>
		public static string VttReadyWhat(LanguageCode lang) => T(lang, "Cosa prepari", "What is readied");

		///	<summary>
		///	The hint "Trigger: e.g. “when the goblin steps out of the wall”", in the reader's language.
		///	</summary>
		public static string VttReadyTriggerHint(LanguageCode lang) => T(lang, "Innesco: es. «quando il goblin esce dal muro»", "Trigger: e.g. “when the goblin steps out of the wall”");

		///	<summary>The text "Ready", in the reader's language.</summary>
		public static string VttReadyGo(LanguageCode lang) => T(lang, "Prepara", "Ready");

		///	<summary>The text "Ready as a reaction", in the reader's language.</summary>
		public static string VttReadySpell(LanguageCode lang) => T(lang, "Prepara come reazione", "Ready as a reaction");

		///	<summary>
		///	The hint "A spell is readied from its tab: the slot is spent now and you hold it with…", in the reader's
		///	language.
		///	</summary>
		public static string VttReadySpellHint(LanguageCode lang) => T(lang, "Un incantesimo si prepara dalla sua scheda: lo slot si spende subito e lo tieni con la concentrazione.", "A spell is readied from its tab: the slot is spent now and you hold it with concentration.");

		///	<summary>The text "Write the trigger of the readied action.", in the reader's language.</summary>
		public static string VttReadyNeedsTrigger(LanguageCode lang) => T(lang, "Scrivi l'innesco dell'azione preparata.", "Write the trigger of the readied action.");

		///	<summary>
		///	The text "“{what}” readied: {trigger}", with what and trigger, in the reader's language.
		///	</summary>
		public static string VttReadied(string what, string trigger, LanguageCode lang) => T(lang, $"«{what}» preparato: {trigger}", $"“{what}” readied: {trigger}");

		///	<summary>
		///	The text "Readied: {what} · when {trigger}", with what and trigger, in the reader's language.
		///	</summary>
		public static string VttReadyBadge(string what, string trigger, LanguageCode lang) => T(lang, $"Preparato: {what} · quando {trigger}", $"Readied: {what} · when {trigger}");

		///	<summary>
		///	The text "{who}: the trigger came ({trigger}) → {what}", with who, what and trigger, in the reader's
		///	language.
		///	</summary>
		public static string VttReadyFired(string who, string what, string trigger, LanguageCode lang) => T(lang, $"{who}: innesco scattato ({trigger}) → {what}", $"{who}: the trigger came ({trigger}) → {what}");

		///	<summary>The text "Trigger", in the reader's language.</summary>
		public static string VttReadyTrigger(LanguageCode lang) => T(lang, "Innesca", "Trigger");

		///	<summary>The text "Use (reaction)", in the reader's language.</summary>
		public static string VttReadyRelease(LanguageCode lang) => T(lang, "Usa (reazione)", "Use (reaction)");

		///	<summary>The text "Let it go", in the reader's language.</summary>
		public static string VttReadyDrop(LanguageCode lang) => T(lang, "Lascia", "Let it go");

		///	<summary>The text "“{what}” used with the reaction.", with what, in the reader's language.</summary>
		public static string VttReadyReleased(string what, LanguageCode lang) => T(lang, $"«{what}» usato con la reazione.", $"“{what}” used with the reaction.");

		///	<summary>
		///	The text "The action and the bonus action of this turn are used", in the reader's language.
		///	</summary>
		public static string VttSpellsGone(LanguageCode lang) => T(lang, "Azione e azione bonus di questo turno sono già usate", "The action and the bonus action of this turn are used");

		///	<summary>The text "Not enough Sorcery Points.", in the reader's language.</summary>
		public static string VttMetamagicNoPoints(LanguageCode lang) => T(lang, "Punti stregoneria insufficienti.", "Not enough Sorcery Points.");

		///	<summary>The text "Metamagic", in the reader's language.</summary>
		public static string VttMetamagic(LanguageCode lang) => T(lang, "Metamagia", "Metamagic");

		///	<summary>The text "Sculpt Spells", in the reader's language.</summary>
		public static string VttSculpt(LanguageCode lang) => T(lang, "Scolpire incantesimi", "Sculpt Spells");

		///	<summary>
		///	The hint "The allies chosen succeed on the save and take no damage", in the reader's language.
		///	</summary>
		public static string VttSculptHint(LanguageCode lang) => T(lang, "Gli alleati scelti superano il tiro salvezza e non subiscono danni", "The allies chosen succeed on the save and take no damage");

		///	<summary>The text "Protect (up to {most})", with most, in the reader's language.</summary>
		public static string VttProtect(int most, LanguageCode lang) => T(lang, $"Proteggi (fino a {most})", $"Protect (up to {most})");

		///	<summary>The text "Confirm the attack", in the reader's language.</summary>
		public static string VttConfirmAttack(LanguageCode lang) => T(lang, "Conferma l'attacco", "Confirm the attack");

		///	<summary>The text "Confirm the spell", in the reader's language.</summary>
		public static string VttConfirmSpell(LanguageCode lang) => T(lang, "Conferma l'incantesimo", "Confirm the spell");

		///	<summary>The confirmation "Confirm", in the reader's language.</summary>
		public static string VttConfirm(LanguageCode lang) => T(lang, "Conferma", "Confirm");

		///	<summary>The text "Targets", in the reader's language.</summary>
		public static string VttTargets(LanguageCode lang) => T(lang, "Bersagli", "Targets");

		///	<summary>The text "Damage type", in the reader's language.</summary>
		public static string VttDamageType(LanguageCode lang) => T(lang, "Tipo di danni", "Damage type");

		///	<summary>
		///	The text "“{spell}”: {save}{, {d2} damage}. The targets roll their save.", with spell, save and damage,
		///	in the reader's language.
		///	</summary>
		public static string VttSavesAsked(string spell, string save, int? damage, LanguageCode lang) =>
			T(lang, $"«{spell}»: {save}{(damage is { } d ? $", {d} danni" : string.Empty)}. I bersagli tirano il tiro salvezza.", $"“{spell}”: {save}{(damage is { } d2 ? $", {d2} damage" : string.Empty)}. The targets roll their save.");

		///	<summary>The title "Saving throws to make", in the reader's language.</summary>
		public static string VttSavesTitle(LanguageCode lang) => T(lang, "Tiri salvezza da fare", "Saving throws to make");

		///	<summary>The text "Roll", in the reader's language.</summary>
		public static string VttSaveRoll(LanguageCode lang) => T(lang, "Tira", "Roll");

		///	<summary>The text "Roll for my creatures", in the reader's language.</summary>
		public static string VttSaveRollMine(LanguageCode lang) => T(lang, "Tira per le mie creature", "Roll for my creatures");

		///	<summary>The text "Made", in the reader's language.</summary>
		public static string VttSaveMade(LanguageCode lang) => T(lang, "Superato", "Made");

		///	<summary>The error "Failed", in the reader's language.</summary>
		public static string VttSaveFailed(LanguageCode lang) => T(lang, "Fallito", "Failed");

		///	<summary>The text "Close the saves left", in the reader's language.</summary>
		public static string VttSaveDismiss(LanguageCode lang) => T(lang, "Chiudi i tiri salvezza rimasti", "Close the saves left");

		///	<summary>The text "protected", in the reader's language.</summary>
		public static string VttSaveProtected(LanguageCode lang) => T(lang, "protetto", "protected");

		///	<summary>The text "disadvantage", in the reader's language.</summary>
		public static string VttSaveDisadvantage(LanguageCode lang) => T(lang, "svantaggio", "disadvantage");

		///	<summary>
		///	The text "{damage}{ } damage{ (half on a success)}", with damage, type and half, in the reader's
		///	language.
		///	</summary>
		public static string VttSaveDamage(int damage, string? type, bool half, LanguageCode lang) =>
			T(lang, $"{damage} danni{(type is null ? string.Empty : " " + type)}{(half ? " (metà se superato)" : string.Empty)}", $"{damage}{(type is null ? string.Empty : " " + type)} damage{(half ? " (half on a success)" : string.Empty)}");

		///	<summary>The text "{dealt} damage", with dealt, in the reader's language.</summary>
		public static string VttSaveDealt(int dealt, LanguageCode lang) => T(lang, $"{dealt} danni", $"{dealt} damage");

		///	<summary>The text "No rest during an encounter.", in the reader's language.</summary>
		public static string VttNoRestInFight(LanguageCode lang) => T(lang, "Durante un incontro non si riposa.", "No rest during an encounter.");

		///	<summary>
		///	The text "Not its turn: in a fight a creature moves only on its own turn.", in the reader's language.
		///	</summary>
		public static string VttNotYourTurn(LanguageCode lang) => T(lang, "Non è il suo turno: in combattimento ci si muove solo nel proprio turno.", "Not its turn: in a fight a creature moves only on its own turn.");

		///	<summary>The text "Give the turn back", in the reader's language.</summary>
		public static string VttTurnReset(LanguageCode lang) => T(lang, "Ridai il turno", "Give the turn back");

		///	<summary>
		///	The hint "Action, bonus action, reaction and movement of this turn are available again", in the reader's
		///	language.
		///	</summary>
		public static string VttTurnResetHint(LanguageCode lang) => T(lang, "Azione, azione bonus, reazione e movimento di questo turno tornano disponibili", "Action, bonus action, reaction and movement of this turn are available again");

		///	<summary>
		///	The text "The target is behind a wall: you cannot reach it from here.", in the reader's language.
		///	</summary>
		public static string VttAimWall(LanguageCode lang) => T(lang, "Il bersaglio è dietro un muro: non lo raggiungi da qui.", "The target is behind a wall: you cannot reach it from here.");

		///	<summary>The text "{ability} save DC {dc}", with ability and dc, in the reader's language.</summary>
		public static string VttSaveDc(string ability, int dc, LanguageCode lang) => T(lang, $"TS {ability} CD {dc}", $"{ability} save DC {dc}");

		///	<summary>
		///	The text "“{spell}” on {target}: {save}. The master rolls the save and applies the damage.", with spell,
		///	target and save, in the reader's language.
		///	</summary>
		public static string VttSpellSave(string spell, string target, string save, LanguageCode lang) => T(lang, $"«{spell}» su {target}: {save}. Il master tira il tiro salvezza e applica il danno.", $"“{spell}” on {target}: {save}. The master rolls the save and applies the damage.");

		///	<summary>
		///	The text "Out of reach: move closer or pick another target.", in the reader's language.
		///	</summary>
		public static string VttAimOut(LanguageCode lang) => T(lang, "Fuori portata: avvicinati o scegli un altro bersaglio.", "Out of reach: move closer or pick another target.");

		///	<summary>The text "AC {armor}", with armor, in the reader's language.</summary>
		public static string VttAimArmor(int armor, LanguageCode lang) => T(lang, $"CA {armor}", $"AC {armor}");

		///	<summary>The text of each value of mode, in the reader's language.</summary>
		public static string VttAimMode(int mode, LanguageCode lang) => mode switch
		{
			> 0 => T(lang, "Vantaggio", "Advantage"),
			< 0 => T(lang, "Svantaggio", "Disadvantage"),
			_ => T(lang, "Normale", "Normal")
		};

		///	<summary>The text "Condition imposed on a hit", in the reader's language.</summary>
		public static string VttAimCondition(LanguageCode lang) => T(lang, "Condizione inflitta se colpisce", "Condition imposed on a hit");

		///	<summary>The text "No condition", in the reader's language.</summary>
		public static string VttAimNoCondition(LanguageCode lang) => T(lang, "Nessuna condizione", "No condition");

		///	<summary>The text "Cast", in the reader's language.</summary>
		public static string VttCast(LanguageCode lang) => T(lang, "Lancia", "Cast");

		///	<summary>The text "Open the spell", in the reader's language.</summary>
		public static string VttCastDetails(LanguageCode lang) => T(lang, "Apri l'incantesimo", "Open the spell");

		///	<summary>The text "No slot left for this spell.", in the reader's language.</summary>
		public static string VttCastNoSlot(LanguageCode lang) => T(lang, "Nessuno slot disponibile per questo incantesimo.", "No slot left for this spell.");

		///	<summary>
		///	The text "Cast “{spell}”." when how is null, else "Cast “{spell}” ({how}).", with spell and how, in the
		///	reader's language.
		///	</summary>
		public static string VttCastDone(string spell, string? how, LanguageCode lang) => how is null
			? T(lang, $"Lanciato «{spell}».", $"Cast “{spell}”.")
			: T(lang, $"Lanciato «{spell}» ({how}).", $"Cast “{spell}” ({how}).");

		///	<summary>
		///	The text "Cast “{spell}”: the master locked the areas, ask them to place it.", with spell, in the
		///	reader's language.
		///	</summary>
		public static string VttCastLocked(string spell, LanguageCode lang) => T(lang, $"Lanciato «{spell}»: il master ha bloccato le aree, chiedigli di piazzarla.", $"Cast “{spell}”: the master locked the areas, ask them to place it.");

		///	<summary>
		///	The text "It starts from you: point it and click. Esc to cancel.", in the reader's language.
		///	</summary>
		public static string VttCastFromCaster(LanguageCode lang) => T(lang, "Parte da te: muovi il puntatore per orientarla e clicca. Esc per annullare.", "It starts from you: point it and click. Esc to cancel.");

		///	<summary>The text "Click where to centre it. Esc to cancel.", in the reader's language.</summary>
		public static string VttCastAnywhere(LanguageCode lang) => T(lang, "Clicca dove centrarla. Esc per annullare.", "Click where to centre it. Esc to cancel.");

		///	<summary>
		///	The text "Click a point within {range} (red: too far). Esc to cancel.", with range, in the reader's
		///	language.
		///	</summary>
		public static string VttCastWithin(string range, LanguageCode lang) => T(lang, $"Clicca un punto entro {range} (rosso: troppo lontano). Esc per annullare.", $"Click a point within {range} (red: too far). Esc to cancel.");

		///	<summary>
		///	The text "“{spell}”: in the area {names}.", with spell and names, in the reader's language.
		///	</summary>
		public static string VttCastInside(string spell, string names, LanguageCode lang) => T(lang, $"«{spell}»: nell'area {names}.", $"“{spell}”: in the area {names}.");

		///	<summary>The text "“{spell}”: nobody in the area.", with spell, in the reader's language.</summary>
		public static string VttCastNobody(string spell, LanguageCode lang) => T(lang, $"«{spell}»: nessuno nell'area.", $"“{spell}”: nobody in the area.");

		///	<summary>The text "Disarm", in the reader's language.</summary>
		public static string ToolDrop(LanguageCode lang) => T(lang, "Disarma", "Disarm");

		///	<summary>The hint "The weapon falls next to the token:", in the reader's language.</summary>
		public static string VttDropHint(LanguageCode lang) => T(lang, "L'arma cade a terra accanto al segnalino:", "The weapon falls next to the token:");

		///	<summary>The text "No weapon to drop.", in the reader's language.</summary>
		public static string VttDropNone(LanguageCode lang) => T(lang, "Nessuna arma da far cadere.", "No weapon to drop.");

		///	<summary>The text "“{weapon}” is on the ground.", with weapon, in the reader's language.</summary>
		public static string VttDropped(string weapon, LanguageCode lang) => T(lang, $"«{weapon}» è a terra.", $"“{weapon}” is on the ground.");

		///	<summary>
		///	The text "Disarmed: {weapons} (on the ground)", with weapons, in the reader's language.
		///	</summary>
		public static string VttDisarmed(string weapons, LanguageCode lang) => T(lang, $"Disarmato: {weapons} (a terra)", $"Disarmed: {weapons} (on the ground)");

		///	<summary>The text "Loot", in the reader's language.</summary>
		public static string VttLoot(LanguageCode lang) => T(lang, "Bottino", "Loot");

		///	<summary>
		///	The hint "What it carries: the players see it and take it once it is down.", in the reader's language.
		///	</summary>
		public static string VttLootHint(LanguageCode lang) => T(lang, "Quello che porta con sé: i giocatori lo vedono e lo prendono quando è a terra.", "What it carries: the players see it and take it once it is down.");

		///	<summary>The text "Item (e.g. Shortsword, Potion of healing)", in the reader's language.</summary>
		public static string VttLootItem(LanguageCode lang) => T(lang, "Oggetto (es. Spada corta, Pozione di guarigione)", "Item (e.g. Shortsword, Potion of healing)");

		///	<summary>The text "Gold pieces", in the reader's language.</summary>
		public static string VttLootCoins(LanguageCode lang) => T(lang, "Monete d'oro", "Gold pieces");

		///	<summary>The text "{coins} gp", with coins, in the reader's language.</summary>
		public static string VttLootCoinsValue(int coins, LanguageCode lang) => T(lang, $"{coins} mo", $"{coins} gp");

		///	<summary>The text "Loot saved.", in the reader's language.</summary>
		public static string VttLootSaved(LanguageCode lang) => T(lang, "Bottino salvato.", "Loot saved.");

		///	<summary>The text of an empty list "There is nothing to take.", in the reader's language.</summary>
		public static string VttLootEmpty(LanguageCode lang) => T(lang, "Non c'è niente da prendere.", "There is nothing to take.");

		///	<summary>The text "Take", in the reader's language.</summary>
		public static string VttTake(LanguageCode lang) => T(lang, "Prendi", "Take");

		///	<summary>The text "{who} takes it", with who, in the reader's language.</summary>
		public static string VttTakeBy(string who, LanguageCode lang) => T(lang, $"Lo prende {who}", $"{who} takes it");

		///	<summary>The text "Bring one of your tokens next to it to take it.", in the reader's language.</summary>
		public static string VttTakeNear(LanguageCode lang) => T(lang, "Porta accanto un tuo segnalino per prenderlo.", "Bring one of your tokens next to it to take it.");

		///	<summary>The text "In a fight it costs the action of the turn.", in the reader's language.</summary>
		public static string VttTakeCost(LanguageCode lang) => T(lang, "In combattimento costa l'azione del turno.", "In a fight it costs the action of the turn.");

		///	<summary>
		///	The text "Taken by {who}: it is in their inventory.", with who, in the reader's language.
		///	</summary>
		public static string VttTaken(string who, LanguageCode lang) => T(lang, $"Preso da {who}: è nel suo inventario.", $"Taken by {who}: it is in their inventory.");
	}
}
