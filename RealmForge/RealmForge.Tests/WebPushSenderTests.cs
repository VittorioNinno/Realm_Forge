using System.Security.Cryptography;
using RealmForge.Api.Push;

namespace RealmForge.Tests;

///	<summary>
///	Tests of the push sender's keys: a new pair is a P-256 point and its private number, in base64url, and base64url goes
///	back to the same bytes.
///	</summary>
public class WebPushSenderTests
{
	///	<summary>Checks that a new pair of keys has the sizes of P-256 and that the public key is an uncompressed point.</summary>
	[Fact]
	public void New_keys_are_a_p256_pair()
	{
		var (publicKey, privateKey) = WebPushSender.NewKeys();
		var pub = WebPushSender.FromBase64Url(publicKey);
		var priv = WebPushSender.FromBase64Url(privateKey);
		Assert.Equal(65, pub.Length);
		Assert.Equal(4, pub[0]);
		Assert.Equal(32, priv.Length);
		Assert.DoesNotContain('=', publicKey);
	}

	///	<summary>Checks that base64url goes back to the same bytes.</summary>
	[Fact]
	public void Base64url_round_trips()
	{
		var bytes = RandomNumberGenerator.GetBytes(33);
		Assert.Equal(bytes, WebPushSender.FromBase64Url(WebPushSender.ToBase64Url(bytes)));
	}
}
