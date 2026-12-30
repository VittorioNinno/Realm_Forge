using System.Security.Cryptography;
using System.Text;
using RealmForge.Shared.Enums;

namespace RealmForge.Shared.Text;

///	<summary>
///	The ids of the Base content: name-based UUIDv5 (RFC 9562), the same in every database and worked out from the
///	readable key ("srd2014:monster:wolf"), so that a rule can name an entry of the compendium without reading it.
///	</summary>
public static class SrdIds
{
	//	RealmForge namespace. Never change it: every generated id depends on it.
	public static readonly Guid Namespace = Guid.Parse("7f3c2a1e-5b4d-4e8f-9a6b-1c2d3e4f5a6b");

	///	<summary>The UUIDv5 of a name in a namespace.</summary>
	public static Guid Create(Guid namespaceId, string name)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);

		Span<byte> namespaceBytes = stackalloc byte[16];
		namespaceId.TryWriteBytes(namespaceBytes, bigEndian: true, out _);

		var nameBytes = Encoding.UTF8.GetBytes(name);
		var buffer = new byte[16 + nameBytes.Length];
		namespaceBytes.CopyTo(buffer);
		nameBytes.CopyTo(buffer, 16);

		var hash = SHA1.HashData(buffer);
		hash[6] = (byte)((hash[6] & 0x0F) | 0x50);	//	version 5
		hash[8] = (byte)((hash[8] & 0x3F) | 0x80);	//	RFC 4122 variant

		return new Guid(hash.AsSpan(0, 16), bigEndian: true);
	}

	///	<summary>
	///	The id of an entry: Of(Dnd5e_2024, "feat", "lucky", "en") is the one of "srd2024:feat:lucky:en".
	///	</summary>
	public static Guid Of(RulesetVersion ruleset, string kind, string slug, string? suffix = null)
	{
		var year = ruleset == RulesetVersion.Dnd5e_2014 ? "2014" : "2024";
		var key = $"srd{year}:{kind}:{slug}".ToLowerInvariant();
		return Create(Namespace, suffix is null ? key : $"{key}:{suffix.ToLowerInvariant()}");
	}
}
