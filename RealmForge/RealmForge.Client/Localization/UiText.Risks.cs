using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;

namespace RealmForge.Client.Localization
{
	///	<summary>Texts of the risks of the magic items, of the coin that tells them, and of the notices of the table.</summary>
	public static partial class UiText
	{
		///	<summary>The title "Risks", in the reader's language.</summary>
		public static string RiskTitle(LanguageCode lang) => T(lang, "Rischi", "Risks");

		///	<summary>The word "Risk", in the reader's language.</summary>
		public static string RiskWord(LanguageCode lang) => T(lang, "Rischio", "Risk");

		///	<summary>What the risks of an item are, in the reader's language.</summary>
		public static string RiskHint(LanguageCode lang) => T(lang,
			"Quello che può andare storto usando l'oggetto: la scheda tira da sola e una moneta mostra l'esito. Prima di toccare l'oggetto chiede conferma.",
			"What can go wrong using the item: the sheet rolls by itself and a coin shows the outcome. It asks before changing the item.");

		///	<summary>The label of the button that adds a risk, in the reader's language.</summary>
		public static string RiskAdd(LanguageCode lang) => T(lang, "Aggiungi un rischio", "Add a risk");

		///	<summary>The label of the moment of a risk, in the reader's language.</summary>
		public static string RiskWhen(LanguageCode lang) => T(lang, "Quando", "When");

		///	<summary>When a risk is rolled, in the reader's language.</summary>
		public static string RiskMoment(ItemRiskMoment moment, LanguageCode lang) => moment switch
		{
			ItemRiskMoment.LastCharge => T(lang, "con l'ultima carica", "with the last charge"),
			ItemRiskMoment.Recharge => T(lang, "quando si ricarica", "when it recharges"),
			ItemRiskMoment.Dawn => T(lang, "a ogni alba", "each dawn"),
			_ => T(lang, "a ogni uso", "at each use")
		};

		///	<summary>The label of the die of a risk, in the reader's language.</summary>
		public static string RiskDie(LanguageCode lang) => T(lang, "Dado", "Die");

		///	<summary>The name of the die of a risk, in the reader's language.</summary>
		public static string RiskDieName(int die, LanguageCode lang) => die == 20 ? "d20" : T(lang, "Percentuale (d100)", "Percentage (d100)");

		///	<summary>The label of the results that make a risk true, in the reader's language.</summary>
		public static string RiskChance(int die, LanguageCode lang) => die == 20 ? T(lang, "Succede con 1 fino a", "Happens on 1 up to") : T(lang, "Probabilità %", "Chance %");

		///	<summary>The label of what each use adds to a risk, in the reader's language.</summary>
		public static string RiskStep(LanguageCode lang) => T(lang, "In più a ogni riutilizzo", "Added at each reuse");

		///	<summary>The label of the uses that are never forgotten, in the reader's language.</summary>
		public static string RiskLasting(LanguageCode lang) => T(lang, "Non si azzera all'alba", "Not reset at dawn");

		///	<summary>The label of what happens to the item, in the reader's language.</summary>
		public static string RiskEffect(LanguageCode lang) => T(lang, "L'oggetto", "The item");

		///	<summary>What happens to the item, in the reader's language.</summary>
		public static string RiskEffectName(ItemRiskEffect effect, LanguageCode lang) => effect switch
		{
			ItemRiskEffect.Destroyed => T(lang, "si distrugge", "is destroyed"),
			ItemRiskEffect.Mundane => T(lang, "non è più magico", "is no longer magical"),
			ItemRiskEffect.Weakened => T(lang, "conserva solo il bonus d'attacco", "keeps only its attack bonus"),
			_ => T(lang, "resta com'è", "stays as it is")
		};

		///	<summary>The label of the sentence that tells what happens, in the reader's language.</summary>
		public static string RiskText(LanguageCode lang) => T(lang, "Cosa succede", "What happens");

		///	<summary>An example of what happens, in the reader's language.</summary>
		public static string RiskTextHint(LanguageCode lang) => T(lang, "Il corno esplode…", "The horn explodes…");

		///	<summary>The label of the charges of the lucky result, in the reader's language.</summary>
		public static string RiskBoon(LanguageCode lang) => T(lang, "Cariche recuperate col massimo", "Charges back on the highest");

		///	<summary>A risk in a few words ("Risk: 20% at each use"), in the reader's language.</summary>
		public static string RiskLine(ItemRisk risk, int chance, LanguageCode lang)
		{
			var how = chance >= risk.Die ? T(lang, "certo", "certain")
				: risk.Die == 20 ? (chance > 0 ? T(lang, $"{RiskRange(chance)} su d20", $"{RiskRange(chance)} on a d20") : "d20")
				: $"{chance}%";
			var more = risk.Step > 0 ? T(lang, $" (+{risk.Step}% a riutilizzo)", $" (+{risk.Step}% per reuse)") : string.Empty;
			return $"{RiskWord(lang)}: {how} {RiskMoment(risk.When, lang)}{more}";
		}

		//	"1" or "1–3"
		private static string RiskRange(int chance) => chance <= 1 ? "1" : $"1–{chance}";

		///	<summary>What the roll of a risk was against ("risk on 1–20"), in the reader's language.</summary>
		public static string RiskAgainst(int chance, LanguageCode lang) => chance <= 0 ? T(lang, "nessun rischio", "no risk") : T(lang, $"rischio con {RiskRange(chance)}", $"risk on {RiskRange(chance)}");

		///	<summary>Nothing happened, in the reader's language.</summary>
		public static string RiskNothing(LanguageCode lang) => T(lang, "Non accade nulla", "Nothing happens");

		///	<summary>The risk came true without a text of its own, in the reader's language.</summary>
		public static string RiskHappens(ItemRiskEffect effect, LanguageCode lang) => effect == ItemRiskEffect.None
			? T(lang, "Il rischio si avvera", "The risk comes true")
			: T(lang, $"L'oggetto {RiskEffectName(effect, lang)}", $"The item {RiskEffectName(effect, lang)}");

		///	<summary>The lucky result, in the reader's language.</summary>
		public static string RiskLucky(string dice, LanguageCode lang) => T(lang, $"Fortuna: tornano {dice} cariche", $"Lucky: {dice} charges come back");

		///	<summary>The side of the coin, in the reader's language.</summary>
		public static string CoinFaceName(CoinFace face, LanguageCode lang) => face switch
		{
			CoinFace.Chaos => T(lang, "Moneta spezzata", "Broken coin"),
			CoinFace.Boon => T(lang, "Moneta lucente", "Shining coin"),
			_ => T(lang, "Moneta quieta", "Calm coin")
		};

		///	<summary>The label of the button that accepts what happened to the item, in the reader's language.</summary>
		public static string RiskAccept(ItemRiskEffect effect, LanguageCode lang) => effect switch
		{
			ItemRiskEffect.Destroyed => T(lang, "Distruggi l'oggetto", "Destroy the item"),
			ItemRiskEffect.Mundane => T(lang, "Togli la magia", "Remove the magic"),
			_ => T(lang, "Lascia solo il bonus", "Keep only the bonus")
		};

		///	<summary>The label of the button that leaves the item as it is, in the reader's language.</summary>
		public static string RiskIgnore(LanguageCode lang) => T(lang, "Lascia com'è", "Leave it as it is");

		///	<summary>Who decides, in the reader's language.</summary>
		public static string RiskIgnoreHint(LanguageCode lang) => T(lang, "Se il master decide diversamente, lascia l'oggetto com'è.", "If the DM rules otherwise, leave the item as it is.");

		///	<summary>What is left to do on the sheet after a rest at the table, in the reader's language.</summary>
		public static string RiskOnSheet(LanguageCode lang) => T(lang, "aggiorna l'oggetto sulla scheda", "update the item on the sheet");

		///	<summary>What a spell risks and what happens instead, in the reader's language.</summary>
		public static (string Broken, string Calm) SpellRiskTold(string? key, SpellRisk risk, LanguageCode lang) => risk.Kind switch
		{
			SpellRiskKind.OtherPlane => (T(lang, "Il messaggio non arriva", "The message does not arrive"), T(lang, "Il messaggio arriva", "The message arrives")),
			SpellRiskKind.Stress => (T(lang, "Non può più lanciare Desiderio", "Can never cast Wish again"), T(lang, "Regge lo sforzo", "Withstands the stress")),
			_ => risk.Secret && key != "commune"
				? (T(lang, "Responso casuale", "Random reading"), T(lang, "Responso vero", "True reading"))
				: (T(lang, "Nessuna risposta", "No answer"), T(lang, "Il responso arriva", "The answer comes"))
		};

		///	<summary>What a spell asks before its risk is rolled, in the reader's language.</summary>
		public static string SpellRiskQuestion(SpellRiskKind kind, LanguageCode lang) => kind == SpellRiskKind.OtherPlane
			? T(lang, "Il destinatario è su un altro piano di esistenza?", "Is the target on another plane of existence?")
			: T(lang, "Desiderio ha fatto altro, oltre a duplicare un incantesimo?", "Did Wish do something other than duplicate a spell?");

		///	<summary>The answers to that question, in the reader's language.</summary>
		public static string SpellRiskYes(int chance, LanguageCode lang) => T(lang, $"Sì, rischio {chance}%", $"Yes, {chance}% risk");

		///	<summary>The answer "No", in the reader's language.</summary>
		public static string SpellRiskNo(LanguageCode lang) => T(lang, "No", "No");

		///	<summary>The master rolled out of sight, in the reader's language.</summary>
		public static string SpellRiskSecret(string spell, LanguageCode lang) => T(lang,
			$"{spell}: non è il primo lancio dal riposo lungo, il master riceve un tiro segreto sul responso.",
			$"{spell}: not the first casting since the long rest, the DM gets a secret roll about the answer.");

		///	<summary>The spell that can no longer be cast, in the reader's language.</summary>
		public static string WishLost(LanguageCode lang) => T(lang, "Lo sforzo ha tolto per sempre la capacità di lanciare Desiderio.", "The stress took away the ability to cast Wish forever.");

		///	<summary>The label of the button that marks Wish as lost, in the reader's language.</summary>
		public static string WishLose(LanguageCode lang) => T(lang, "Perde Desiderio", "Lose Wish");

		///	<summary>The label of the button that keeps Wish, or gives it back, in the reader's language.</summary>
		public static string WishKeep(LanguageCode lang) => T(lang, "Lo conserva", "Keep it");

		///	<summary>The label of the button that gives Wish back, in the reader's language.</summary>
		public static string WishRestore(LanguageCode lang) => T(lang, "Restituisci Desiderio", "Give Wish back");

		///	<summary>Who decides about a lost spell, in the reader's language.</summary>
		public static string WishHint(LanguageCode lang) => T(lang, "L'ultima parola è del master.", "The DM has the last word.");

		///	<summary>What Slow does to a spell with gestures, in the reader's language.</summary>
		public static (string Broken, string Calm) SlowTold(LanguageCode lang) => (T(lang, "L'incantesimo fallisce", "The spell fails"), T(lang, "L'incantesimo riesce", "The spell works"));

		///	<summary>What Slow (2014) does to a spell, in the reader's language.</summary>
		public static string SlowDelayed(LanguageCode lang) => T(lang, "Slitta al turno dopo", "Held back until the next turn");

		///	<summary>The results of the d20 that hold a spell back, in the reader's language.</summary>
		public static string SlowDelayRange(LanguageCode lang) => T(lang, $"rischio con {SpellRiskRules.SlowDelayFrom}–20", $"risk on {SpellRiskRules.SlowDelayFrom}–20");

		///	<summary>A spell held back, and what its caster has to do, in the reader's language.</summary>
		public static string SlowHeld(string spell, LanguageCode lang) => T(lang,
			$"{spell} slitta: si completa con l'azione del prossimo turno, altrimenti va sprecato.",
			$"{spell} is held back: the action of the next turn completes it, or it is wasted.");

		///	<summary>The spell waiting to be completed, in the reader's language.</summary>
		public static string SlowBadge(string spell, bool due, LanguageCode lang) => due
			? T(lang, $"{spell}: da completare ora, o va sprecato", $"{spell}: complete it now, or it is wasted")
			: T(lang, $"{spell}: si completa nel prossimo turno", $"{spell}: completed on the next turn");

		///	<summary>The label of the button that completes a spell held back, in the reader's language.</summary>
		public static string SlowComplete(LanguageCode lang) => T(lang, "Completa con l'azione", "Complete with the action");

		///	<summary>The label of the button that gives up a spell held back, in the reader's language.</summary>
		public static string SlowGiveUp(LanguageCode lang) => T(lang, "Rinuncia", "Give up");

		///	<summary>A spell held back and now completed, in the reader's language.</summary>
		public static string SlowCompleted(string spell, LanguageCode lang) => T(lang, $"{spell} completato.", $"{spell} completed.");

		///	<summary>A spell failed because its caster is slowed, in the reader's language.</summary>
		public static string SlowFailed(string spell, LanguageCode lang) => T(lang, $"{spell} fallisce: chi lo lancia è rallentato.", $"{spell} fails: its caster is slowed.");

		///	<summary>How long a chest has been hidden, in the reader's language.</summary>
		public static string ChestDays(int days, LanguageCode lang)
		{
			var next = SpellRiskRules.ChanceOn(days + 1);
			var time = days == 1 ? T(lang, "1 giorno", "1 day") : T(lang, $"{days} giorni", $"{days} days");
			return next > 0 ? T(lang, $"{time} · domani rischio {next}%", $"{time} · tomorrow {next}% risk") : time;
		}

		///	<summary>The name of the hidden chest, in the reader's language.</summary>
		public static string ChestName(LanguageCode lang) => T(lang, "Scrigno segreto", "Secret Chest");

		///	<summary>What happens to the chest, in the reader's language.</summary>
		public static (string Broken, string Calm) ChestTold(bool lost, LanguageCode lang) => (lost
			? T(lang, "L'incantesimo termina: se lo scrigno è nel Piano Etereo, è perduto", "The spell ends: a chest on the Ethereal Plane is lost")
			: T(lang, "L'incantesimo termina: se lo scrigno è nel Piano Etereo, resta lì", "The spell ends: a chest on the Ethereal Plane stays there"), T(lang, "Lo scrigno resta nascosto", "The chest stays hidden"));

		///	<summary>The label of the button that breaks a staff, in the reader's language.</summary>
		public static string StaffBreak(LanguageCode lang) => T(lang, "Spezza", "Break");

		///	<summary>The name of the retributive strike, in the reader's language.</summary>
		public static string StaffStrike(LanguageCode lang) => T(lang, "Colpo del castigo", "Retributive strike");

		///	<summary>What breaking a staff does, asked before, in the reader's language.</summary>
		public static string StaffAsk(int self, LanguageCode lang) => T(lang,
			$"Il bastone è distrutto ed esplode. Con il 50% chi lo spezza finisce su un altro piano e si salva; altrimenti subisce {self} danni da forza.",
			$"The staff is destroyed and explodes. There is a 50% chance to be taken to another plane and be safe; otherwise whoever broke it takes {self} force damage.");

		///	<summary>What happens to whoever broke the staff, in the reader's language.</summary>
		public static (string Broken, string Calm) StaffTold(int self, LanguageCode lang) => (T(lang, $"L'esplosione lo travolge: {self} danni da forza", $"Caught in the explosion: {self} force damage"),
			T(lang, "Finisce su un piano casuale e si salva", "Taken to a random plane, safe"));

		///	<summary>The damage of the explosion to the others, in the reader's language.</summary>
		public static string StaffOthers(int near, int middle, int far, LanguageCode lang) => T(lang,
			$"Gli altri: TS Destrezza CD {SpellRiskRules.BreakDc}, metà se superato. {near} danni entro 3 m, {middle} entro 6 m, {far} entro 9 m.",
			$"The others: Dexterity save DC {SpellRiskRules.BreakDc}, half on a success. {near} damage within 10 ft, {middle} within 20 ft, {far} within 30 ft.");

		///	<summary>The action with which a drow calls a demon, in the reader's language.</summary>
		public static string DemonCall(LanguageCode lang) => T(lang, "Evocare demoni", "Summon demon");

		///	<summary>Whether the demon answers, in the reader's language.</summary>
		public static (string Broken, string Calm) DemonTold(string? backlash, LanguageCode lang) => (backlash is null
			? T(lang, "Nessuno risponde", "Nobody answers") : T(lang, $"Nessuno risponde: {backlash} danni psichici", $"Nobody answers: {backlash} psychic damage"), T(lang, "Il demone risponde", "The demon answers"));

		///	<summary>The name of the list of the last rolls over the map, in the reader's language.</summary>
		public static string TableNotices(LanguageCode lang) => T(lang, "Ultimi tiri al tavolo", "Latest rolls at the table");

		///	<summary>The damage of a hit in a notice, in the reader's language.</summary>
		public static string NoticeDamage(int damage, LanguageCode lang) => T(lang, $"{damage} danni", $"{damage} damage");
	}
}
