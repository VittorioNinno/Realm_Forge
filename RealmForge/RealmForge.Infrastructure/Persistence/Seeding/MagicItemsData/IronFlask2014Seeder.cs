using RealmForge.Domain.Entities;
using RealmForge.Shared.Characters;
using RealmForge.Shared.Enums;
using static RealmForge.Infrastructure.Persistence.Seeding.MagicItemSeeder;

namespace RealmForge.Infrastructure.Persistence.Seeding.MagicItemsData;

///	<summary>
///	Iron Flask (2014 ruleset). SRD 5.1 text (CC BY 4.0) in English and in the official Italian SRD 5.1 (CC BY 4.0).
///	</summary>
public static class IronFlask2014Seeder
{
	///	<summary>
	///	The magic item of this file as Base content: inserted at startup when missing, brought back to this version
	///	when changed.
	///	</summary>
	public static IEnumerable<MagicItem> Build()
	{
		yield return Item("iron-flask", null, 0, MagicItemType.WondrousItem, ItemRarity.Legendary, false, ContentSource.Srd51,
			null,
			("Ampolla di ferro", "Oggetto meraviglioso, leggendario",
			"Questa bottiglia di ferro è chiusa da un tappo d'ottone. Il personaggio può usare un'azione per pronunciarne la parola d'ordine puntandola verso una creatura che è in grado di vedere e che è situata entro 18 metri da lui. Se il bersaglio è originario di un piano di esistenza diverso da quello in cui si trova ora, deve superare un tiro salvezza su Saggezza con CD 17, altrimenti viene intrappolato all'interno dell'ampolla. Se il bersaglio è stato intrappolato nell'ampolla in precedenza, dispone di vantaggio al tiro salvezza. Una volta intrappolata, la creatura rimane nell'ampolla finché non viene liberata. L'ampolla può contenere una sola creatura alla volta. Una creatura intrappolata nell'ampolla non ha bisogno di respirare, mangiare o bere e non invecchia.\n\nIl personaggio può usare un'azione per rimuovere il tappo dell'ampolla e liberare la creatura prigioniera al suo interno. La creatura è amichevole nei confronti del personaggio e dei suoi compagni per 1 ora, durante la quale ubbidisce ai suoi comandi. Se non riceve alcun comando o riceve un comando che potrebbe portarla alla morte, si limita a difendersi senza eseguire alcuna azione. Alla fine dell'ora, la creatura torna a comportarsi come previsto dalla sua natura e dal suo allineamento.\n\nUn incantesimo *identificare* rivela se l'ampolla contiene una creatura, ma l'unico modo per determinare di che tipo di creatura si tratta è aprirla. Quando viene trovata, l'ampolla può contenere già una creatura, scelta o determinata a caso dal GM.\n\n| d100 | Contenuto |\n|---|---|\n| 1–50 | Vuota |\n| 51–53 | Cacciatore invisibile |\n| 54–57 | Demone (tipo 1) |\n| 58–61 | Demone (tipo 2) |\n| 62–65 | Demone (tipo 3) |\n| 66–67 | Demone (tipo 4) |\n| 68 | Demone (tipo 5) |\n| 69 | Demone (tipo 6) |\n| 70 | Deva |\n| 71–72 | Diavolo (maggiore) |\n| 73–76 | Diavolo (minore) |\n| 77–78 | Djinni |\n| 79–80 | Efreeti |\n| 81–86 | Elementale (qualsiasi) |\n| 87–90 | Megera notturna |\n| 91 | Planetar |\n| 92–95 | Salamandra |\n| 96 | Solar |\n| 97–99 | Succube/incubo |\n| 100 | Xorn |", null),
			("Iron Flask", "Wondrous item, legendary",
			"This iron bottle has a brass stopper. You can use an action to speak the flask's command word, targeting a creature that you can see within 60 feet of you. If the target is native to a plane of existence other than the one you're on, the target must succeed on a DC 17 Wisdom saving throw or be trapped in the flask. If the target has been trapped by the flask before, it has advantage on the saving throw. Once trapped, a creature remains in the flask until released. The flask can hold only one creature at a time. A creature trapped in the flask doesn't need to breathe, eat, or drink and doesn't age.\n\nYou can use an action to remove the flask's stopper and release the creature the flask contains. The creature is friendly to you and your companions for 1 hour and obeys your commands for that duration. If you give no commands or give it a command that is likely to result in its death, it defends itself but otherwise takes no actions. At the end of the duration, the creature acts in accordance with its normal disposition and alignment.\n\nAn identify spell reveals that a creature is inside the flask, but the only way to determine the type of creature is to open the flask. A newly discovered bottle might already contain a creature chosen by the GM or determined randomly.\n\n| d100 | Contents |\n|---|---|\n| 1-50 | Empty |\n| 51-54 | Demon (type 1) |\n| 55-58 | Demon (type 2) |\n| 59-62 | Demon (type 3) |\n| 63-64 | Demon (type 4) |\n| 65 | Demon (type 5) |\n| 66 | Demon (type 6) |\n| 67 | Deva |\n| 68-69 | Devil (greater) |\n| 70-73 | Devil (lesser) |\n| 74-75 | Djinni |\n| 76-77 | Efreeti |\n| 78-83 | Elemental (any) |\n| 84-86 | Invisible stalker |\n| 87-90 | Night hag |\n| 91 | Planetar |\n| 92-95 | Salamander |\n| 96 | Solar |\n| 97-99 | Succubus/incubus |\n| 100 | Xorn |", null));
	}
}
