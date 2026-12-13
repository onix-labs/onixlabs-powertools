namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents one token of a calculator expression.
/// </summary>
/// <param name="Kind">The kind of token.</param>
/// <param name="Text">The text of the token, as written in the expression.</param>
/// <param name="Position">The zero-based position of the token's first character in the expression.</param>
internal readonly record struct Token(TokenKind Kind, string Text, int Position);
