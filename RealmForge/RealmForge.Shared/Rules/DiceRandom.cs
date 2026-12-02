using System.Security.Cryptography;

namespace RealmForge.Shared.Rules;

///	<summary>
///	The one source of every die of the app, on the server and in the browser: the operating system's cryptographic
///	generator (in the browser, crypto.getRandomValues), uniform with no bias, never seeded and never predictable. The
///	3D dice only show the faces decided here.
///	</summary>
public static class DiceRandom
{
	///	<summary>
	///	A die with the given faces: 1 to sides, each with the same chance.
	///	</summary>
	public static int Roll(int sides) => sides < 2 ? 1 : RandomNumberGenerator.GetInt32(1, sides + 1);

	///	<summary>
	///	A d20.
	///	</summary>
	public static int D20() => Roll(20);
}
