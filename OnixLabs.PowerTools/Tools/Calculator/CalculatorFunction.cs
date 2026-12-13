namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a named function that calculator expressions can call, such as <c>sqrt(x)</c>.
/// </summary>
/// <typeparam name="T">The number type the function works in.</typeparam>
internal sealed record CalculatorFunction<T>
{
    /// <summary>
    /// Gets the name the function is called by.
    /// </summary>
    /// <value>A lower-case name, such as <c>sqrt</c>.</value>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the names of the function's parameters, as listed in the reference.
    /// </summary>
    /// <value>The parameters, separated by commas, such as <c>x, places</c>.</value>
    public required string Parameters { get; init; }

    /// <summary>
    /// Gets what the function does.
    /// </summary>
    /// <value>A short description in plain words.</value>
    public required string Description { get; init; }

    /// <summary>
    /// Gets the fewest arguments the function accepts.
    /// </summary>
    /// <value>The minimum number of arguments.</value>
    public required int MinimumArguments { get; init; }

    /// <summary>
    /// Gets the most arguments the function accepts.
    /// </summary>
    /// <value>The maximum number of arguments.</value>
    public required int MaximumArguments { get; init; }

    /// <summary>
    /// Gets the computation the function performs on its arguments.
    /// </summary>
    /// <value>A delegate that takes the evaluated arguments, already checked against the minimum and maximum, and returns the result.</value>
    public required Func<IReadOnlyList<T>, T> Invoke { get; init; }

    /// <summary>
    /// Creates a function of one argument, <c>x</c>.
    /// </summary>
    /// <param name="name">The name the function is called by.</param>
    /// <param name="description">What the function does.</param>
    /// <param name="function">The computation the function performs.</param>
    /// <returns>Returns the function.</returns>
    public static CalculatorFunction<T> OfOne(string name, string description, Func<T, T> function) => new()
    {
        Name = name,
        Parameters = "x",
        Description = description,
        MinimumArguments = 1,
        MaximumArguments = 1,
        Invoke = arguments => function(arguments[0])
    };

    /// <summary>
    /// Creates a function of two arguments.
    /// </summary>
    /// <param name="name">The name the function is called by.</param>
    /// <param name="parameters">The names of the two parameters, separated by a comma.</param>
    /// <param name="description">What the function does.</param>
    /// <param name="function">The computation the function performs.</param>
    /// <returns>Returns the function.</returns>
    public static CalculatorFunction<T> OfTwo(string name, string parameters, string description, Func<T, T, T> function) => new()
    {
        Name = name,
        Parameters = parameters,
        Description = description,
        MinimumArguments = 2,
        MaximumArguments = 2,
        Invoke = arguments => function(arguments[0], arguments[1])
    };

    /// <summary>
    /// Creates this function's entry in the calculator's reference.
    /// </summary>
    /// <returns>Returns the function's symbol.</returns>
    public CalculatorSymbol ToSymbol() => new() { Signature = $"{this.Name}({this.Parameters})", Insertion = $"{this.Name}(", Description = this.Description };
}
