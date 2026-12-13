namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a reader that splits a calculator expression into tokens.
/// </summary>
internal static class ExpressionTokenizer
{
    /// <summary>
    /// Splits the specified expression into tokens.
    /// </summary>
    /// <param name="expression">The expression to split.</param>
    /// <returns>Returns the tokens of the expression, ending with a <see cref="TokenKind.End"/> token.</returns>
    /// <exception cref="ExpressionException">Thrown when the expression contains a character that isn't part of any token.</exception>
    public static IReadOnlyList<Token> Tokenize(string expression)
    {
        List<Token> tokens = [];
        int position = 0;

        while (position < expression.Length)
        {
            char character = expression[position];

            if (char.IsWhiteSpace(character))
                position++;
            else if (char.IsAsciiDigit(character) || character is '.')
                tokens.Add(ReadNumber(expression, ref position));
            else if (char.IsLetter(character))
                tokens.Add(ReadIdentifier(expression, ref position));
            else
                tokens.Add(new Token(ReadSymbol(character, position), character.ToString(), position++));
        }

        tokens.Add(new Token(TokenKind.End, string.Empty, expression.Length));
        return tokens;
    }

    /// <summary>
    /// Reads a number literal: digits with an optional decimal point and an optional exponent, such as <c>6.02e23</c>.
    /// </summary>
    /// <param name="expression">The expression being read.</param>
    /// <param name="position">The position of the literal's first character; on return, the position after its last.</param>
    /// <returns>Returns the number token.</returns>
    /// <exception cref="ExpressionException">Thrown when the literal is a lone decimal point or has more than one.</exception>
    private static Token ReadNumber(string expression, ref int position)
    {
        int start = position;
        int decimalPoints = 0;

        while (position < expression.Length && (char.IsAsciiDigit(expression[position]) || expression[position] is '.'))
            decimalPoints += expression[position++] is '.' ? 1 : 0;

        string mantissa = expression[start..position];

        if (decimalPoints > 1 || mantissa is ".")
            throw new ExpressionException($"'{mantissa}' isn't a number.", start);

        if (HasExponentAt(expression, position))
        {
            position += expression[position + 1] is '+' or '-' ? 2 : 1;

            while (position < expression.Length && char.IsAsciiDigit(expression[position]))
                position++;
        }

        return new Token(TokenKind.Number, expression[start..position], start);
    }

    /// <summary>
    /// Determines whether an exponent, such as <c>e23</c> or <c>E-5</c>, starts at the specified position.
    /// </summary>
    /// <param name="expression">The expression being read.</param>
    /// <param name="position">The position to look at.</param>
    /// <returns>Returns <see langword="true"/> if an exponent starts there; otherwise, <see langword="false"/>, so that <c>2e</c> reads as two times e.</returns>
    private static bool HasExponentAt(string expression, int position)
    {
        if (position >= expression.Length || expression[position] is not ('e' or 'E'))
            return false;

        int digit = position + 1 < expression.Length && expression[position + 1] is '+' or '-' ? position + 2 : position + 1;
        return digit < expression.Length && char.IsAsciiDigit(expression[digit]);
    }

    /// <summary>
    /// Reads a name made of letters and digits, such as <c>pi</c> or <c>log2</c>.
    /// </summary>
    /// <param name="expression">The expression being read.</param>
    /// <param name="position">The position of the name's first character; on return, the position after its last.</param>
    /// <returns>Returns the identifier token.</returns>
    private static Token ReadIdentifier(string expression, ref int position)
    {
        int start = position;

        while (position < expression.Length && char.IsLetterOrDigit(expression[position]))
            position++;

        return new Token(TokenKind.Identifier, expression[start..position], start);
    }

    /// <summary>
    /// Identifies a one-character operator or punctuation mark, accepting the typographic forms of the arithmetic operators.
    /// </summary>
    /// <param name="character">The character to identify.</param>
    /// <param name="position">The character's position, for the error message.</param>
    /// <returns>Returns the kind of token the character represents.</returns>
    /// <exception cref="ExpressionException">Thrown when the character isn't an operator or punctuation mark.</exception>
    private static TokenKind ReadSymbol(char character, int position) => character switch
    {
        '+' => TokenKind.Plus,
        '-' or '−' => TokenKind.Minus,
        '*' or '×' or '·' => TokenKind.Star,
        '/' or '÷' => TokenKind.Slash,
        '%' => TokenKind.Percent,
        '^' => TokenKind.Caret,
        '!' => TokenKind.Exclamation,
        '(' => TokenKind.LeftParenthesis,
        ')' => TokenKind.RightParenthesis,
        ',' => TokenKind.Comma,
        _ => throw new ExpressionException($"The character '{character}' can't be used here.", position)
    };
}
