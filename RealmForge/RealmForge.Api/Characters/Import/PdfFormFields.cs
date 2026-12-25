using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace RealmForge.Api.Characters.Import
{
	///	<summary>
	///	The filled-in form fields of a PDF (name → value), read from its widget annotations: the PDFs of the character
	///	sheets keep each field as a widget with its name (/T) and value (/V), with or without an AcroForm. Objects
	///	packed in compressed object streams are read too. Enough for exported sheets; not a general PDF reader.
	///	</summary>
	public static partial class PdfFormFields
	{
		///	<summary>The form fields of a PDF file, by name; empty when it has none.</summary>
		public static Dictionary<string, string> Read(byte[] pdf)
		{
			var objects = Objects(pdf);
			var fields = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (var body in objects.Values)
			{
				if (!body.Contains("/Widget", StringComparison.Ordinal) && !body.Contains("/FT", StringComparison.Ordinal))
				{
					continue;
				}
				var name = ValueOf(body, "/T", objects);
				var value = ValueOf(body, "/V", objects);
				if (name is null || value is null)
				{
					continue;
				}
				fields.TryAdd(name.Trim(), value);
			}
			return fields;
		}

		//	Every object of the file by number, as Latin-1 text; the ones in object streams unpacked
		private static Dictionary<int, string> Objects(byte[] pdf)
		{
			var text = Encoding.Latin1.GetString(pdf);
			var objects = new Dictionary<int, string>();
			foreach (Match m in ObjectRegex().Matches(text))
			{
				objects[int.Parse(m.Groups[1].Value)] = m.Groups[2].Value;
			}
			foreach (var (number, body) in objects.ToList())
			{
				if (!body.Contains("/ObjStm", StringComparison.Ordinal) || Stream(body) is not { } data)
				{
					continue;
				}
				var count = IntAfter(body, "/N");
				var first = IntAfter(body, "/First");
				if (count is null || first is null || first > data.Length)
				{
					continue;
				}
				var header = data[..first.Value].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
				for (var i = 0; i + 1 < header.Length && i / 2 < count; i += 2)
				{
					if (!int.TryParse(header[i], out var id) || !int.TryParse(header[i + 1], out var offset))
					{
						continue;
					}
					var start = first.Value + offset;
					var end = i + 3 < header.Length && int.TryParse(header[i + 3], out var nextOffset) ? first.Value + nextOffset : data.Length;
					if (start >= 0 && end <= data.Length && start < end)
					{
						objects.TryAdd(id, data[start..end]);
					}
				}
			}
			return objects;
		}

		//	The stream of an object, inflated when FlateDecode
		private static string? Stream(string body)
		{
			var at = body.IndexOf("stream", StringComparison.Ordinal);
			var end = body.LastIndexOf("endstream", StringComparison.Ordinal);
			if (at < 0 || end <= at)
			{
				return null;
			}
			var start = at + 6;
			if (start < body.Length && body[start] == '\r')
			{
				start++;
			}
			if (start < body.Length && body[start] == '\n')
			{
				start++;
			}
			var bytes = Encoding.Latin1.GetBytes(body[start..end]);
			if (!body[..at].Contains("/FlateDecode", StringComparison.Ordinal))
			{
				return Encoding.Latin1.GetString(bytes);
			}
			try
			{
				using var input = new MemoryStream(bytes);
				using var zlib = new ZLibStream(input, CompressionMode.Decompress);
				using var output = new MemoryStream();
				zlib.CopyTo(output);
				return Encoding.Latin1.GetString(output.ToArray());
			}
			catch (InvalidDataException)
			{
				return null;
			}
		}

		private static int? IntAfter(string body, string key)
		{
			var m = Regex.Match(body, Regex.Escape(key) + @"\s+(\d+)");
			return m.Success ? int.Parse(m.Groups[1].Value) : null;
		}

		//	The string value of a key in a dictionary: a literal, a hex string or a reference to one
		private static string? ValueOf(string body, string key, Dictionary<int, string> objects, int depth = 0)
		{
			var at = 0;
			while ((at = body.IndexOf(key, at, StringComparison.Ordinal)) >= 0)
			{
				var after = at + key.Length;
				//	"/T" must not be the start of "/Type" or "/TU"
				if (after < body.Length && (char.IsLetterOrDigit(body[after]) || body[after] == '_'))
				{
					at = after;
					continue;
				}
				var i = after;
				while (i < body.Length && char.IsWhiteSpace(body[i]))
				{
					i++;
				}
				if (i >= body.Length)
				{
					return null;
				}
				if (body[i] == '(')
				{
					return Decode(Literal(body, i));
				}
				if (body[i] == '<' && (i + 1 >= body.Length || body[i + 1] != '<'))
				{
					return Decode(Hex(body, i));
				}
				var reference = ReferenceRegex().Match(body, i);
				if (reference.Success && reference.Index == i && depth < 2 && objects.TryGetValue(int.Parse(reference.Groups[1].Value), out var target))
				{
					var t = target.TrimStart();
					return t.StartsWith('(') ? Decode(Literal(t, 0)) : t.StartsWith('<') && !t.StartsWith("<<") ? Decode(Hex(t, 0)) : null;
				}
				return null;
			}
			return null;
		}

		private static byte[] Literal(string s, int open)
		{
			var bytes = new List<byte>();
			var depth = 0;
			for (var i = open; i < s.Length; i++)
			{
				var c = s[i];
				if (c == '\\' && i + 1 < s.Length)
				{
					var n = s[++i];
					switch (n)
					{
						case 'n': bytes.Add((byte)'\n'); break;
						case 'r': bytes.Add((byte)'\r'); break;
						case 't': bytes.Add((byte)'\t'); break;
						case 'b': bytes.Add(8); break;
						case 'f': bytes.Add(12); break;
						case '\r':
							if (i + 1 < s.Length && s[i + 1] == '\n')
							{
								i++;
							}
							break;
						case '\n': break;
						default:
							if (n is >= '0' and <= '7')
							{
								var octal = n - '0';
								for (var k = 0; k < 2 && i + 1 < s.Length && s[i + 1] is >= '0' and <= '7'; k++)
								{
									octal = octal * 8 + (s[++i] - '0');
								}
								bytes.Add((byte)octal);
							}
							else
							{
								bytes.Add((byte)n);
							}
							break;
					}
					continue;
				}
				if (c == '(')
				{
					if (depth++ == 0)
					{
						continue;
					}
				}
				else if (c == ')' && --depth == 0)
				{
					break;
				}
				bytes.Add((byte)c);
			}
			return bytes.ToArray();
		}

		private static byte[] Hex(string s, int open)
		{
			var close = s.IndexOf('>', open);
			var digits = new string(s[(open + 1)..(close < 0 ? s.Length : close)].Where(Uri.IsHexDigit).ToArray());
			if (digits.Length % 2 == 1)
			{
				digits += "0";
			}
			return Convert.FromHexString(digits);
		}

		//	UTF-16 with its byte order mark, UTF-8 with its mark, else PDFDocEncoding (Latin-1 is close enough)
		private static string Decode(byte[] bytes)
		{
			if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
			{
				return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
			}
			if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
			{
				return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
			}
			return Encoding.Latin1.GetString(bytes);
		}

		[GeneratedRegex(@"(?<!\d)(\d+)\s+\d+\s+obj\b(.*?)\bendobj", RegexOptions.Singleline)]
		private static partial Regex ObjectRegex();

		[GeneratedRegex(@"(\d+)\s+\d+\s+R\b")]
		private static partial Regex ReferenceRegex();
	}
}
