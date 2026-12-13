namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a node of a parsed calculator expression. The node types form a closed family, kept together in this file.
/// </summary>
/// <param name="Position">The zero-based position in the expression that the node starts at, for error messages.</param>
internal abstract record ExpressionNode(int Position);

/// <summary>
/// Represents a number literal, kept as text so that each number type can parse it at its own precision.
/// </summary>
/// <param name="Text">The literal as written, such as <c>0.1</c> or <c>6.02e23</c>.</param>
/// <param name="Position">The zero-based position of the literal in the expression.</param>
internal sealed record NumberNode(string Text, int Position) : ExpressionNode(Position);

/// <summary>
/// Represents a reference to a named value: a constant such as <c>pi</c>, or the previous answer, <c>ans</c>.
/// </summary>
/// <param name="Name">The name as written.</param>
/// <param name="Position">The zero-based position of the name in the expression.</param>
internal sealed record NameNode(string Name, int Position) : ExpressionNode(Position);

/// <summary>
/// Represents the negation of a value.
/// </summary>
/// <param name="Operand">The value to negate.</param>
/// <param name="Position">The zero-based position of the minus sign in the expression.</param>
internal sealed record NegationNode(ExpressionNode Operand, int Position) : ExpressionNode(Position);

/// <summary>
/// Represents the factorial of a value.
/// </summary>
/// <param name="Operand">The value whose factorial is taken.</param>
/// <param name="Position">The zero-based position of the exclamation mark in the expression.</param>
internal sealed record FactorialNode(ExpressionNode Operand, int Position) : ExpressionNode(Position);

/// <summary>
/// Represents an arithmetic operation on two values.
/// </summary>
/// <param name="Operator">The operation to apply.</param>
/// <param name="Left">The left operand.</param>
/// <param name="Right">The right operand.</param>
/// <param name="Position">The zero-based position of the operator in the expression.</param>
internal sealed record BinaryNode(BinaryOperator Operator, ExpressionNode Left, ExpressionNode Right, int Position) : ExpressionNode(Position);

/// <summary>
/// Represents a call to a named function, such as <c>sqrt(2)</c> or <c>round(x, 2)</c>.
/// </summary>
/// <param name="Name">The function's name as written.</param>
/// <param name="Arguments">The function's arguments, in order.</param>
/// <param name="Position">The zero-based position of the function's name in the expression.</param>
internal sealed record FunctionNode(string Name, IReadOnlyList<ExpressionNode> Arguments, int Position) : ExpressionNode(Position);
