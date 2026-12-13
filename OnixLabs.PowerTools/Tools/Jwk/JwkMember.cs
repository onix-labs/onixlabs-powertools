namespace OnixLabs.PowerTools.Tools.Jwk;

/// <summary>
/// Represents one member of a JSON Web Key, explained.
/// </summary>
/// <param name="Name">The member's name, such as <c>crv</c>.</param>
/// <param name="Value">The member's value, as written in the key.</param>
/// <param name="Meaning">What the member is, with the length of any binary value, in plain words.</param>
internal sealed record JwkMember(string Name, string Value, string Meaning);
