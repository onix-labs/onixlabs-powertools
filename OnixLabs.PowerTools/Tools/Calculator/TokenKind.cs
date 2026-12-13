namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Specifies the kinds of token that make up a calculator expression.
/// </summary>
internal enum TokenKind
{
    /// <summary>
    /// A number literal, such as <c>42</c>, <c>3.14</c> or <c>6.02e23</c>.
    /// </summary>
    Number,

    /// <summary>
    /// The name of a constant, a function or the previous answer, such as <c>pi</c>, <c>sqrt</c> or <c>ans</c>.
    /// </summary>
    Identifier,

    /// <summary>
    /// The addition operator, <c>+</c>.
    /// </summary>
    Plus,

    /// <summary>
    /// The subtraction or negation operator, <c>-</c> or <c>−</c>.
    /// </summary>
    Minus,

    /// <summary>
    /// The multiplication operator, <c>*</c> or <c>×</c>.
    /// </summary>
    Star,

    /// <summary>
    /// The division operator, <c>/</c> or <c>÷</c>.
    /// </summary>
    Slash,

    /// <summary>
    /// The remainder operator, <c>%</c>.
    /// </summary>
    Percent,

    /// <summary>
    /// The exponentiation operator, <c>^</c>.
    /// </summary>
    Caret,

    /// <summary>
    /// The postfix factorial operator, <c>!</c>.
    /// </summary>
    Exclamation,

    /// <summary>
    /// An opening parenthesis, <c>(</c>.
    /// </summary>
    LeftParenthesis,

    /// <summary>
    /// A closing parenthesis, <c>)</c>.
    /// </summary>
    RightParenthesis,

    /// <summary>
    /// The separator between function arguments, <c>,</c>.
    /// </summary>
    Comma,

    /// <summary>
    /// The end of the expression.
    /// </summary>
    End
}
