using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using OnixLabs.Security.Cryptography;
using OnixLabs.Security.Cryptography.Jose;

namespace OnixLabs.PowerTools.Tools.Jwk;

/// <summary>
/// Represents the inspection of public JSON Web Keys with the ONIXLabs <see cref="JsonWebKey"/>: their members, RFC 7638 thumbprint and PEM.
/// </summary>
internal static class JwkInspector
{
    /// <summary>
    /// The members that hold a key's private part, for every key type, which are removed before a key is read.
    /// </summary>
    private static readonly HashSet<string> PrivateMembers = ["d", "p", "q", "dp", "dq", "qi", "oth", "k"];

    /// <summary>
    /// What each well-known member is, and whether its value is base64url-encoded bytes, whose length is worth showing.
    /// </summary>
    private static readonly Dictionary<string, (string Meaning, bool IsBinary)> Meanings = new()
    {
        ["kty"] = ("Key type: OKP (Ed25519, X25519), EC or RSA.", false),
        ["crv"] = ("The curve the key is on.", false),
        ["x"] = ("The public key; for an EC key, its x coordinate.", true),
        ["y"] = ("The y coordinate of an EC public key.", true),
        ["n"] = ("The RSA modulus.", true),
        ["e"] = ("The RSA public exponent.", true),
        ["kid"] = ("The key's ID, chosen by whoever made it.", false),
        ["use"] = ("What the key is for: sig (signing) or enc (encryption).", false),
        ["alg"] = ("The algorithm the key is meant for.", false),
        ["key_ops"] = ("The operations the key may be used for.", false),
        ["x5c"] = ("The key's X.509 certificate chain.", false),
        ["x5t"] = ("The SHA-1 thumbprint of its X.509 certificate.", true),
        ["x5t#S256"] = ("The SHA-256 thumbprint of its X.509 certificate.", true),
        ["x5u"] = ("Where its X.509 certificate can be fetched.", false)
    };

    /// <summary>
    /// Gets an example key: the Ed25519 public key from RFC 8037, appendix A.2.
    /// </summary>
    /// <value>The key as JSON.</value>
    public static string Example { get; } = "{\n  \"kty\": \"OKP\",\n  \"crv\": \"Ed25519\",\n  \"x\": \"11qYAYKxCrfVS_7TyWQHOg7hcvPapiMlrwIaaPcHURo\"\n}";

    /// <summary>
    /// Inspects a public key, given as a JSON Web Key, the first key of a JSON Web Key Set, or a PEM public key.
    /// </summary>
    /// <param name="input">The key, as pasted.</param>
    /// <param name="inspection">When this method returns, contains what was found, or <see langword="null"/> if the key couldn't be read.</param>
    /// <param name="error">When this method returns, contains why the key couldn't be read, or <see langword="null"/> if it was.</param>
    /// <returns>Returns <see langword="true"/> if the key was read; otherwise, <see langword="false"/>.</returns>
    public static bool TryInspect(string input, out JwkInspection? inspection, out string? error)
    {
        inspection = null;
        error = null;
        string text = input.Trim();

        try
        {
            if (text.Length is 0)
                error = "Paste a JSON Web Key, or a public key in PEM.";
            else if (text.StartsWith("-----BEGIN", StringComparison.Ordinal))
                inspection = InspectPem(text, out error);
            else
                inspection = InspectJson(text, out error);
        }
        catch (JsonException exception)
        {
            error = $"This isn't valid JSON: {exception.Message}";
        }
        catch (Exception exception) when (exception is CryptographicException or ArgumentException or FormatException or InvalidOperationException
                                              or KeyNotFoundException or NotSupportedException)
        {
            error = $"This isn't a JSON Web Key the library can read: {exception.Message}";
        }

        return inspection is not null;
    }

    /// <summary>
    /// Inspects a JSON Web Key, or the first key of a set, after removing any private members.
    /// </summary>
    /// <param name="text">The JSON.</param>
    /// <param name="error">When this method returns, contains why the key couldn't be read, or <see langword="null"/> if it was.</param>
    /// <returns>Returns what was found, or <see langword="null"/> if the key couldn't be read.</returns>
    private static JwkInspection? InspectJson(string text, out string? error)
    {
        using JsonDocument document = JsonDocument.Parse(text);
        JsonElement root = document.RootElement;
        string? note = null;
        error = null;

        if (root.ValueKind is JsonValueKind.Object && root.TryGetProperty("keys", out JsonElement keys) && keys.ValueKind is JsonValueKind.Array)
        {
            int count = keys.GetArrayLength();

            if (count is 0)
            {
                error = "This key set has no keys.";
                return null;
            }

            root = keys[0];
            note = count is 1 ? null : $"This is a key set of {count.ToString(CultureInfo.InvariantCulture)} keys; the first is shown.";
        }

        if (root.ValueKind is not JsonValueKind.Object)
        {
            error = "A JSON Web Key is a JSON object, such as { \"kty\": \"OKP\", … }.";
            return null;
        }

        bool hadPrivateMembers = root.EnumerateObject().Any(member => PrivateMembers.Contains(member.Name));
        string publicJson = WritePublicMembers(root);

        using JsonWebKey key = JsonWebKey.Parse(publicJson);
        return Describe(key, publicJson, hadPrivateMembers, note);
    }

    /// <summary>
    /// Inspects a PEM public key, by converting it to a JSON Web Key.
    /// </summary>
    /// <param name="text">The PEM.</param>
    /// <param name="error">When this method returns, contains why the key couldn't be read, or <see langword="null"/> if it was.</param>
    /// <returns>Returns what was found, or <see langword="null"/> if the key couldn't be read.</returns>
    private static JwkInspection? InspectPem(string text, out string? error)
    {
        error = null;

        if (text.Contains("PRIVATE KEY", StringComparison.Ordinal))
        {
            error = "That's a private key. Never paste a private key into a website; paste its public key instead.";
            return null;
        }

        using JsonWebKey? key = TryImport(() => JsonWebKey.Create(EddsaPublicKey.ImportPem(text)))
            ?? TryImport(() => JsonWebKey.Create(XdhPublicKey.ImportPem(text)))
            ?? TryImport(() => JsonWebKey.Create(EcdsaPublicKey.ImportPem(text)));

        if (key is null)
        {
            error = "This PEM isn't an Ed25519, X25519 or secp256k1 public key, which are the kinds this browser can read.";
            return null;
        }

        string publicJson = key.ToJson();
        return Describe(key, publicJson, hadPrivateMembers: false, note: "Converted from PEM.");
    }

    /// <summary>
    /// Describes a parsed key: its members, thumbprint, JSON and PEM.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <param name="publicJson">The key's public members as JSON, in the order they were written.</param>
    /// <param name="hadPrivateMembers">A value indicating whether private members were removed.</param>
    /// <param name="note">A note about the input, or <see langword="null"/>.</param>
    /// <returns>Returns what was found.</returns>
    private static JwkInspection Describe(JsonWebKey key, string publicJson, bool hadPrivateMembers, string? note)
    {
        byte[] thumbprint = key.ComputeThumbprint();
        (string? pem, string? pemNote) = ToPem(key);
        using JsonDocument members = JsonDocument.Parse(publicJson);

        return new JwkInspection
        {
            Description = key.Curve is null ? key.KeyType : $"{key.KeyType} · {key.Curve}",
            Members = [.. members.RootElement.EnumerateObject().Select(Explain)],
            ThumbprintBase64Url = ToBase64Url(thumbprint),
            ThumbprintHex = Convert.ToHexStringLower(thumbprint),
            PublicJson = Indent(key.ToJson()),
            Pem = pem,
            PemNote = pemNote,
            HadPrivateMembers = hadPrivateMembers,
            Note = note
        };
    }

    /// <summary>
    /// Converts a key to a PEM SubjectPublicKeyInfo, where the library can and the browser allows.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <returns>Returns the PEM, or why it couldn't be made.</returns>
    private static (string? Pem, string? Note) ToPem(JsonWebKey key)
    {
        try
        {
            return (key.KeyType, key.Curve) switch
            {
                (JsonWebKey.OctetKeyPair, "Ed25519") => (key.ToEddsaPublicKey().ExportPem(), null),
                (JsonWebKey.OctetKeyPair, "X25519") => (key.ToXdhPublicKey().ExportPem(), null),
                (JsonWebKey.EllipticCurve, _) => (key.ToEcdsaPublicKey().ExportPem(), null),
                _ => (null, "The library doesn't convert this kind of key to PEM.")
            };
        }
        catch (PlatformNotSupportedException)
        {
            return (null, $"Converting {key.Curve ?? key.KeyType} keys to PEM needs cryptography this browser doesn't provide.");
        }
        catch (CryptographicException exception)
        {
            return (null, $"This key couldn't be converted to PEM: {exception.Message}");
        }
    }

    /// <summary>
    /// Writes a key's members as JSON, leaving out its private part.
    /// </summary>
    /// <param name="key">The key, as a JSON object.</param>
    /// <returns>Returns the key's public members as JSON.</returns>
    private static string WritePublicMembers(JsonElement key)
    {
        using MemoryStream buffer = new();

        using (Utf8JsonWriter writer = new(buffer))
        {
            writer.WriteStartObject();

            foreach (JsonProperty member in key.EnumerateObject().Where(member => !PrivateMembers.Contains(member.Name)))
                member.WriteTo(writer);

            writer.WriteEndObject();
        }

        return System.Text.Encoding.UTF8.GetString(buffer.ToArray());
    }

    /// <summary>
    /// Explains a member of a key.
    /// </summary>
    /// <param name="member">The member.</param>
    /// <returns>Returns the member, its value and what it means.</returns>
    private static JwkMember Explain(JsonProperty member)
    {
        string value = member.Value.ValueKind is JsonValueKind.String ? member.Value.GetString() ?? string.Empty : member.Value.GetRawText();

        if (!Meanings.TryGetValue(member.Name, out (string Meaning, bool IsBinary) known))
            return new JwkMember(member.Name, value, "A member this inspector doesn't know.");

        string meaning = known.IsBinary && TryDecodeBase64Url(value, out int length)
            ? $"{known.Meaning} {length.ToString(CultureInfo.InvariantCulture)} bytes."
            : known.Meaning;

        return new JwkMember(member.Name, value, meaning);
    }

    /// <summary>
    /// Imports a key, returning nothing rather than throwing if it isn't of the kind tried.
    /// </summary>
    /// <param name="import">The import to try.</param>
    /// <returns>Returns the key, or <see langword="null"/> if it couldn't be imported this way.</returns>
    private static JsonWebKey? TryImport(Func<JsonWebKey> import)
    {
        try
        {
            return import();
        }
        catch (Exception exception) when (exception is CryptographicException or ArgumentException or FormatException or PlatformNotSupportedException)
        {
            return null;
        }
    }

    /// <summary>
    /// Finds the length of base64url-encoded bytes.
    /// </summary>
    /// <param name="value">The base64url text.</param>
    /// <param name="length">When this method returns, contains the number of bytes, or zero if the text isn't base64url.</param>
    /// <returns>Returns <see langword="true"/> if the text is base64url; otherwise, <see langword="false"/>.</returns>
    private static bool TryDecodeBase64Url(string value, out int length)
    {
        string base64 = value.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight(base64.Length + ((4 - (base64.Length % 4)) % 4), '=');
        Span<byte> bytes = new byte[base64.Length];
        bool isValid = Convert.TryFromBase64String(base64, bytes, out length);
        return isValid;
    }

    /// <summary>
    /// Encodes bytes in base64url, without padding, as JOSE writes them.
    /// </summary>
    /// <param name="bytes">The bytes.</param>
    /// <returns>Returns the base64url text.</returns>
    private static string ToBase64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    /// <summary>
    /// Indents JSON for reading.
    /// </summary>
    /// <param name="json">The JSON.</param>
    /// <returns>Returns the JSON, indented by two spaces.</returns>
    private static string Indent(string json)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        using MemoryStream buffer = new();

        using (Utf8JsonWriter writer = new(buffer, new JsonWriterOptions { Indented = true }))
            document.RootElement.WriteTo(writer);

        return System.Text.Encoding.UTF8.GetString(buffer.ToArray());
    }
}
