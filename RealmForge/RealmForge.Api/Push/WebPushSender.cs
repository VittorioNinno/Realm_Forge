using System.Buffers.Binary;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace RealmForge.Api.Push
{
	///	<summary>
	///	Sends a Web Push message to a device: the payload encrypted for it (RFC 8291, aes128gcm) and signed by the site
	///	(VAPID, RFC 8292), with no library. Gone tells that the device is no longer subscribed.
	///	</summary>
	public class WebPushSender
	{
		///	<summary>How a message went: sent, the device is gone (its subscription is to be removed), or it failed.</summary>
		public enum Outcome
		{
			Sent,
			Gone,
			Failed
		}

		//	The push services of the browsers (Chrome, Edge, Firefox, Safari): nothing else is called
		private static readonly string[] Services = ["fcm.googleapis.com", "jmt17.google.com", "push.services.mozilla.com", "notify.windows.com", "push.apple.com"];

		private readonly HttpClient _http;
		private readonly PushOptions _options;
		private readonly ILogger<WebPushSender> _logger;

		///	<summary>A sender on its own HTTP client, with the keys of the site.</summary>
		public WebPushSender(HttpClient http, IOptions<PushOptions> options, ILogger<WebPushSender> logger)
		{
			_http = http;
			_options = options.Value;
			_logger = logger;
		}

		///	<summary>Whether an address is one of a push service of the browsers, on its own port.</summary>
		public static bool IsPushService(string? endpoint) =>
			Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort && uri.UserInfo.Length == 0
			&& Services.Any(s => uri.IdnHost.Equals(s, StringComparison.OrdinalIgnoreCase) || uri.IdnHost.EndsWith("." + s, StringComparison.OrdinalIgnoreCase));

		///	<summary>Sends a payload (JSON) to a device; the message waits up to a day for a device that is offline.</summary>
		public async Task<Outcome> SendAsync(string endpoint, string p256dh, string auth, string payload, CancellationToken cancel = default)
		{
			if (!_options.Ready || !IsPushService(endpoint) || !Uri.TryCreate(endpoint, UriKind.Absolute, out var uri))
			{
				return Outcome.Failed;
			}
			try
			{
				var body = Encrypt(FromBase64Url(p256dh), FromBase64Url(auth), Encoding.UTF8.GetBytes(payload));
				using var request = new HttpRequestMessage(HttpMethod.Post, uri) { Content = new ByteArrayContent(body) };
				request.Content.Headers.ContentType = new("application/octet-stream");
				request.Content.Headers.ContentEncoding.Add("aes128gcm");
				request.Headers.TryAddWithoutValidation("TTL", "86400");
				request.Headers.TryAddWithoutValidation("Urgency", "high");
				request.Headers.TryAddWithoutValidation("Authorization", $"vapid t={Token(uri)}, k={_options.PublicKey}");
				using var response = await _http.SendAsync(request, cancel);
				if (response.IsSuccessStatusCode)
				{
					return Outcome.Sent;
				}
				if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone)
				{
					return Outcome.Gone;
				}
				_logger.LogWarning("A push message was refused: {Status}", (int)response.StatusCode);
				return Outcome.Failed;
			}
			catch (Exception ex) when (ex is HttpRequestException or CryptographicException or FormatException or TaskCanceledException)
			{
				_logger.LogWarning(ex, "A push message could not be sent");
				return Outcome.Failed;
			}
		}

		///	<summary>A new pair of keys for the site (public, private), in base64url.</summary>
		public static (string PublicKey, string PrivateKey) NewKeys()
		{
			using var key = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
			var parameters = key.ExportParameters(true);
			return (ToBase64Url(PublicBytes(parameters)), ToBase64Url(parameters.D!));
		}

		//	The VAPID token: who sends (the site's contact), to which push service, until when; signed with ES256
		private string Token(Uri endpoint)
		{
			var header = ToBase64Url(Encoding.UTF8.GetBytes("{\"typ\":\"JWT\",\"alg\":\"ES256\"}"));
			var claims = ToBase64Url(JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, object>
			{
				["aud"] = endpoint.GetLeftPart(UriPartial.Authority),
				["exp"] = DateTimeOffset.UtcNow.AddHours(12).ToUnixTimeSeconds(),
				["sub"] = _options.Subject!
			}));
			var unsigned = $"{header}.{claims}";
			var publicKey = FromBase64Url(_options.PublicKey!);
			using var signer = ECDsa.Create(new ECParameters
			{
				Curve = ECCurve.NamedCurves.nistP256,
				D = FromBase64Url(_options.PrivateKey!),
				Q = new ECPoint { X = publicKey[1..33], Y = publicKey[33..65] }
			});
			var signature = signer.SignData(Encoding.ASCII.GetBytes(unsigned), HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
			return $"{unsigned}.{ToBase64Url(signature)}";
		}

		//	The payload encrypted for the device (RFC 8291): a key agreed with a one-time key of the server, the secret of the
		//	device and a random salt; one record, its header carrying the salt and the one-time public key
		private static byte[] Encrypt(byte[] devicePublic, byte[] authSecret, byte[] payload)
		{
			using var server = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
			var serverPublic = PublicBytes(server.ExportParameters(false));
			using var device = ECDiffieHellman.Create(new ECParameters
			{
				Curve = ECCurve.NamedCurves.nistP256,
				Q = new ECPoint { X = devicePublic[1..33], Y = devicePublic[33..65] }
			});
			var shared = server.DeriveRawSecretAgreement(device.PublicKey);
			var keyInfo = Encoding.ASCII.GetBytes("WebPush: info\0").Concat(devicePublic).Concat(serverPublic).ToArray();
			var ikm = HKDF.Expand(HashAlgorithmName.SHA256, HKDF.Extract(HashAlgorithmName.SHA256, shared, authSecret), 32, keyInfo);
			var salt = RandomNumberGenerator.GetBytes(16);
			var prk = HKDF.Extract(HashAlgorithmName.SHA256, ikm, salt);
			var cek = HKDF.Expand(HashAlgorithmName.SHA256, prk, 16, Encoding.ASCII.GetBytes("Content-Encoding: aes128gcm\0"));
			var nonce = HKDF.Expand(HashAlgorithmName.SHA256, prk, 12, Encoding.ASCII.GetBytes("Content-Encoding: nonce\0"));

			//	The last (and only) record ends with the delimiter 2
			var plain = new byte[payload.Length + 1];
			payload.CopyTo(plain, 0);
			plain[^1] = 2;
			var cipher = new byte[plain.Length];
			var tag = new byte[16];
			using (var aes = new AesGcm(cek, 16))
			{
				aes.Encrypt(nonce, plain, cipher, tag);
			}

			var body = new byte[16 + 4 + 1 + serverPublic.Length + cipher.Length + tag.Length];
			salt.CopyTo(body, 0);
			BinaryPrimitives.WriteUInt32BigEndian(body.AsSpan(16, 4), 4096);
			body[20] = (byte)serverPublic.Length;
			serverPublic.CopyTo(body, 21);
			cipher.CopyTo(body, 21 + serverPublic.Length);
			tag.CopyTo(body, 21 + serverPublic.Length + cipher.Length);
			return body;
		}

		private static byte[] PublicBytes(ECParameters parameters) => new byte[] { 4 }.Concat(parameters.Q.X!).Concat(parameters.Q.Y!).ToArray();

		///	<summary>Bytes as base64url, without padding.</summary>
		public static string ToBase64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

		///	<summary>Base64url (with or without padding) back to bytes.</summary>
		public static byte[] FromBase64Url(string text)
		{
			var s = text.Trim().Replace('-', '+').Replace('_', '/');
			return Convert.FromBase64String(s.PadRight(s.Length + (4 - s.Length % 4) % 4, '='));
		}
	}
}
