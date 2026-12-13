namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a key on the calculator's keypad.
/// </summary>
internal sealed record CalculatorKey
{
    /// <summary>
    /// Gets what's printed on the key.
    /// </summary>
    /// <value>The key's legend, such as <c>7</c>, <c>sin</c> or <c>xʸ</c>.</value>
    public required string Legend { get; init; }

    /// <summary>
    /// Gets what the key does.
    /// </summary>
    /// <value>The key's kind, which also sets its colour.</value>
    public required CalculatorKeyKind Kind { get; init; }

    /// <summary>
    /// Gets the text the key types into the expression.
    /// </summary>
    /// <value>The text, such as <c>sin(</c> or <c>^2</c>; empty for keys that don't type, such as AC.</value>
    public string Text { get; init; } = string.Empty;

    /// <summary>
    /// Gets the name of the function the key needs, so it can be disabled in a number type that doesn't have it.
    /// </summary>
    /// <value>The function's name, such as <c>sin</c>, or <see langword="null"/> for a key every number type supports.</value>
    public string? Function { get; init; }

    /// <summary>
    /// Gets what the key does, for assistive technology, where the legend alone isn't clear.
    /// </summary>
    /// <value>A short description, such as <c>Square root</c>, or <see langword="null"/> to use the legend.</value>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the scientific keys, five to a row, as they sit above the main keypad.
    /// </summary>
    /// <value>The trigonometric and logarithmic functions, roots and powers, constants, brackets and the previous answer.</value>
    public static IReadOnlyList<CalculatorKey> Scientific { get; } =
    [
        FunctionKey("sin", "sin(", "sin", "Sine"),
        FunctionKey("cos", "cos(", "cos", "Cosine"),
        FunctionKey("tan", "tan(", "tan", "Tangent"),
        FunctionKey("ln", "ln(", "ln", "Natural logarithm"),
        FunctionKey("log", "log(", "log", "Logarithm, base 10"),
        FunctionKey("√", "sqrt(", "sqrt", "Square root"),
        Operator("x²", "^2", "Square"),
        Operator("xʸ", "^", "Power"),
        Operator("n!", "!", "Factorial"),
        FunctionKey("π", "pi", null, "Pi"),
        FunctionKey("(", "(", null, "Opening bracket"),
        FunctionKey(")", ")", null, "Closing bracket"),
        FunctionKey("e", "e", null, "Euler's number"),
        FunctionKey("ans", "ans", null, "Previous answer"),
        Operator("mod", "%", "Remainder")
    ];

    /// <summary>
    /// Gets the main keys, five to a row: digits, editing, the arithmetic operators and equals.
    /// </summary>
    /// <value>The keys, laid out as on a pocket calculator.</value>
    public static IReadOnlyList<CalculatorKey> Main { get; } =
    [
        Digit("7"), Digit("8"), Digit("9"),
        new() { Legend = "DEL", Kind = CalculatorKeyKind.Delete, Description = "Delete" },
        new() { Legend = "AC", Kind = CalculatorKeyKind.Clear, Description = "All clear" },
        Digit("4"), Digit("5"), Digit("6"),
        Operator("×", "×", "Multiply"),
        Operator("÷", "÷", "Divide"),
        Digit("1"), Digit("2"), Digit("3"),
        Operator("+", "+", "Add"),
        Operator("−", "−", "Subtract"),
        Digit("0"),
        Digit(".", "Decimal point"),
        Digit("EXP", "Times ten to the power", "e"),
        Digit("(−)", "Negative", "−"),
        new() { Legend = "=", Kind = CalculatorKeyKind.Equals, Description = "Equals" }
    ];

    /// <summary>
    /// Creates a key that types a digit, or a part of a number.
    /// </summary>
    /// <param name="legend">What's printed on the key, which is what it types unless <paramref name="text"/> says otherwise.</param>
    /// <param name="description">What the key does, where the legend isn't clear.</param>
    /// <param name="text">The text the key types, if not its legend.</param>
    /// <returns>Returns the key.</returns>
    private static CalculatorKey Digit(string legend, string? description = null, string? text = null) =>
        new() { Legend = legend, Kind = CalculatorKeyKind.Digit, Text = text ?? legend, Description = description };

    /// <summary>
    /// Creates a key that applies an operator to what's already there, so after equals it carries on from the answer.
    /// </summary>
    /// <param name="legend">What's printed on the key.</param>
    /// <param name="text">The text the key types.</param>
    /// <param name="description">What the key does.</param>
    /// <returns>Returns the key.</returns>
    private static CalculatorKey Operator(string legend, string text, string description) =>
        new() { Legend = legend, Kind = CalculatorKeyKind.Operator, Text = text, Description = description };

    /// <summary>
    /// Creates a scientific key that types a function, a constant or a bracket.
    /// </summary>
    /// <param name="legend">What's printed on the key.</param>
    /// <param name="text">The text the key types.</param>
    /// <param name="function">The name of the function the key needs, or <see langword="null"/> if every number type supports it.</param>
    /// <param name="description">What the key does.</param>
    /// <returns>Returns the key.</returns>
    private static CalculatorKey FunctionKey(string legend, string text, string? function, string description) =>
        new() { Legend = legend, Kind = CalculatorKeyKind.Function, Text = text, Function = function, Description = description };
}
