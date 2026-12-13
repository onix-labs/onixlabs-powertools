using System.Numerics;

namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents the evaluation of a parsed calculator expression in the number type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The number type calculations are carried out in.</typeparam>
/// <param name="system">The number system that supplies the arithmetic, constants and functions.</param>
/// <param name="variables">The values that names other than constants refer to, such as the previous answer.</param>
internal sealed class ExpressionEvaluator<T>(NumberSystem<T> system, IReadOnlyDictionary<string, T> variables) where T : INumber<T>
{
    /// <summary>
    /// Evaluates the specified expression.
    /// </summary>
    /// <param name="node">The root node of the expression.</param>
    /// <returns>Returns the value of the expression.</returns>
    /// <exception cref="ExpressionException">Thrown when part of the expression can't be evaluated.</exception>
    public T Evaluate(ExpressionNode node) => node switch
    {
        NumberNode number => system.ParseNumber(number.Text),
        NameNode name => this.Resolve(name),
        NegationNode negation => -this.Evaluate(negation.Operand),
        FactorialNode factorial => system.Factorial(this.Evaluate(factorial.Operand)),
        BinaryNode binary => this.Combine(binary.Operator, this.Evaluate(binary.Left), this.Evaluate(binary.Right)),
        FunctionNode function => this.Call(function),
        _ => throw new ExpressionException("This part of the expression can't be calculated.", node.Position)
    };

    /// <summary>
    /// Finds the value a name refers to.
    /// </summary>
    /// <param name="node">The name to resolve.</param>
    /// <returns>Returns the value of the constant or variable.</returns>
    /// <exception cref="ExpressionException">Thrown when the name is a function written without parentheses, or isn't known.</exception>
    private T Resolve(NameNode node)
    {
        if (system.Constants.TryGetValue(node.Name, out CalculatorConstant<T>? constant))
            return constant.Value;

        if (variables.TryGetValue(node.Name, out T? value))
            return value;

        if (system.Functions.ContainsKey(node.Name))
            throw new ExpressionException($"'{node.Name}' is a function; write it with parentheses, as {node.Name}(x).", node.Position);

        if (string.Equals(node.Name, NumberSystem<T>.AnswerName, StringComparison.OrdinalIgnoreCase))
            throw new ExpressionException("There's no previous answer yet. Press Enter to calculate one first.", node.Position);

        throw new ExpressionException($"'{node.Name}' isn't a constant or function this calculator knows.", node.Position);
    }

    /// <summary>
    /// Applies an arithmetic operator to two values.
    /// </summary>
    /// <param name="binaryOperator">The operation to apply.</param>
    /// <param name="left">The left operand.</param>
    /// <param name="right">The right operand.</param>
    /// <returns>Returns the result of the operation.</returns>
    /// <exception cref="ExpressionException">Thrown when dividing, or taking a remainder, by zero.</exception>
    private T Combine(BinaryOperator binaryOperator, T left, T right) => binaryOperator switch
    {
        BinaryOperator.Add => left + right,
        BinaryOperator.Subtract => left - right,
        BinaryOperator.Multiply => left * right,
        BinaryOperator.Divide => system.Divide(left, RequireNonZero(right)),
        BinaryOperator.Remainder => left % RequireNonZero(right),
        BinaryOperator.Power => system.Power(left, right),
        _ => throw new ExpressionException("This operator isn't supported.")
    };

    /// <summary>
    /// Calls a function with its evaluated arguments.
    /// </summary>
    /// <param name="node">The function call.</param>
    /// <returns>Returns the function's result.</returns>
    /// <exception cref="ExpressionException">Thrown when the function isn't known, or is given the wrong number of arguments.</exception>
    private T Call(FunctionNode node)
    {
        if (!system.Functions.TryGetValue(node.Name, out CalculatorFunction<T>? function))
            throw new ExpressionException($"'{node.Name}' isn't a function this calculator knows.", node.Position);

        int count = node.Arguments.Count;

        if (count < function.MinimumArguments || count > function.MaximumArguments)
            throw new ExpressionException($"{function.Name}({function.Parameters}) can't take {count} argument{(count is 1 ? string.Empty : "s")}.", node.Position);

        return function.Invoke([.. node.Arguments.Select(this.Evaluate)]);
    }

    /// <summary>
    /// Requires a divisor to be other than zero.
    /// </summary>
    /// <param name="divisor">The divisor to check.</param>
    /// <returns>Returns the divisor.</returns>
    /// <exception cref="DivideByZeroException">Thrown when the divisor is zero.</exception>
    private static T RequireNonZero(T divisor) => T.IsZero(divisor) ? throw new DivideByZeroException() : divisor;
}
