using RealmForge.Shared.Enums;
using RealmForge.Shared.Text;

namespace RealmForge.Infrastructure.Persistence.Seeding;

///	<summary>
///	Name-based UUIDv5 (RFC 9562) for seed data: the same readable key always yields the same id,
///	so new modules never need hand-numbered GUIDs. Example keys: "srd2024:spell:fireball",
///	"srd2024:spell:fireball:en". Existing seeders keep their historical ids (changing them would
///	orphan rows in existing databases); use this helper for every new module.
///	</summary>
public static class DeterministicGuid
{
	//	RealmForge namespace, shared with the rules that name an entry by its key
	public static readonly Guid Namespace = SrdIds.Namespace;

	///	<summary>The id of a key in the RealmForge namespace.</summary>
	public static Guid Create(string name) => Create(Namespace, name);

	///	<summary>The UUIDv5 of a name in a namespace.</summary>
	public static Guid Create(Guid namespaceId, string name) => SrdIds.Create(namespaceId, name);

	///	<summary>
	///	Builds the conventional SRD key, e.g. ForSrd(Dnd5e_2024, "feat", "lucky", "en") → "srd2024:feat:lucky:en".
	///	</summary>
	public static Guid ForSrd(RulesetVersion ruleset, string kind, string slug, string? suffix = null) => SrdIds.Of(ruleset, kind, slug, suffix);
}
