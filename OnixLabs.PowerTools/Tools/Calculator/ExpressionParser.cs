namespace OnixLabs.PowerTools.Tools.Calculator;

/// <summary>
/// Represents a recursive-descent parser that turns the tokens of a calculator expression into a tree of nodes.
/// </summary>
/// <remarks>
/// The grammar, from the loosest binding to the tightest:
/// <code>
/// expression := term (("+" | "-") term)*
/// term       := unary (("*" | "/" | "%") unary | implied-product)*
/// unary      := ("-" | "+") unary | power
/// power      := postfix ("^" unary)?
/// postfix    := primary "!"*
/// primary    := number | name | name "(" arguments ")" | "(" expression ")"
/// </code>
/// A name or an opening parenthesis straight after a value multiplies it, so <c>2pi</c> and <c>3(4 + 5)</c> read as products. Powers bind
/// tighter than negation and associate to the right, so <c>-2^2</c> is -4 and <c>2^3^2</c> is 512, as in mathematics.
/// </remarks>
internal sealed class ExpressionParser
{
    /// <summary>
    /// The tokens of the expression being parsed.
    /// </summary>
    private readonly IReadOnlyList<Token> tokens;

    /// <summary>
    /// The index of the token being looked at.
    /// </summary>
    private int index;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionParser"/> class.
    /// </summary>
    /// <param name="tokens">The tokens of the expression to parse, ending with a <see cref="TokenKind.End"/> token.</param>
    private ExpressionParser(IReadOnlyList<Token> tokens)
    {
        this.tokens = tokens;
    }

    /// <summary>
    /// Gets the token being looked at.
    /// </summary>
    /// <value>The current token.</value>
    private Token Current => this.tokens[this.index];

    /// <summary>
    /// Parses the specified expression.
    /// </summary>
    /// <param name="expression">The expression to parse.</param>
    /// <returns>Returns the root node of the parsed expression.</returns>
    /// <exception cref="ExpressionException">Thrown when the expression is empty or isn't well formed.</exception>
    public static ExpressionNode Parse(string expression)
    {
        ExpressionParser parser = new(ExpressionTokenizer.Tokenize(expression));

        if (parser.Current.Kind is TokenKind.End)
            throw new ExpressionException("Enter an expression to calculate.");

        ExpressionNode root = parser.ParseExpression();
        parser.Expect(TokenKind.End);
        return root;
    }

    /// <summary>
    /// Parses a sum or difference of terms.
    /// </summary>
    /// <returns>Returns the parsed node.</returns>
    private ExpressionNode ParseExpression()
    {
        ExpressionNode left = this.ParseTerm();

        while (this.Current.Kind is TokenKind.Plus or TokenKind.Minus)
        {
            Token operation = this.Advance();
            BinaryOperator binaryOperator = operation.Kind is TokenKind.Plus ? BinaryOperator.Add : BinaryOperator.Subtract;
            left = new BinaryNode(binaryOperator, left, this.ParseTerm(), operation.Position);
        }

        return left;
    }

    /// <summary>
    /// Parses a product, quotient or remainder of factors, including products implied by writing a name or parenthesis after a value.
    /// </summary>
    /// <returns>Returns the parsed node.</returns>
    private ExpressionNode ParseTerm()
    {
        ExpressionNode left = this.ParseUnary();

        while (true)
        {
            Token token = this.Current;

            BinaryOperator? binaryOperator = token.Kind switch
            {
                TokenKind.Star => BinaryOperator.Multiply,
                TokenKind.Slash => BinaryOperator.Divide,
                TokenKind.Percent => BinaryOperator.Remainder,
                TokenKind.Identifier or TokenKind.LeftParenthesis => BinaryOperator.Multiply,
                _ => null
            };

            if (binaryOperator is null)
                return left;

            if (token.Kind is not (TokenKind.Identifier or TokenKind.LeftParenthesis))
                this.Advance();

            left = new BinaryNode(binaryOperator.Value, left, this.ParseUnary(), token.Position);
        }
    }

    /// <summary>
    /// Parses a value with any leading signs.
    /// </summary>
    /// <returns>Returns the parsed node.</returns>
    private ExpressionNode ParseUnary()
    {
        if (this.Current.Kind is TokenKind.Minus)
        {
            Token minus = this.Advance();
            return new NegationNode(this.ParseUnary(), minus.Position);
        }

        if (this.Current.Kind is TokenKind.Plus)
        {
            this.Advance();
            return this.ParseUnary();
        }

        return this.ParsePower();
    }

    /// <summary>
    /// Parses a value raised to a power, associating to the right.
    /// </summary>
    /// <returns>Returns the parsed node.</returns>
    private ExpressionNode ParsePower()
    {
        ExpressionNode @base = this.ParsePostfix();

        if (this.Current.Kind is not TokenKind.Caret)
            return @base;

        Token caret = this.Advance();
        return new BinaryNode(BinaryOperator.Power, @base, this.ParseUnary(), caret.Position);
    }

    /// <summary>
    /// Parses a value followed by any number of factorial operators.
    /// </summary>
    /// <returns>Returns the parsed node.</returns>
    private ExpressionNode ParsePostfix()
    {
        ExpressionNode operand = this.ParsePrimary();

        while (this.Current.Kind is TokenKind.Exclamation)
            operand = new FactorialNode(operand, this.Advance().Position);

        return operand;
    }

    /// <summary>
    /// Parses a number, a name, a function call or an expression in parentheses.
    /// </summary>
    /// <returns>Returns the parsed node.</returns>
    /// <exception cref="ExpressionException">Thrown when the current token can't start a value.</exception>
    private ExpressionNode ParsePrimary()
    {
        Token token = this.Current;

        switch (token.Kind)
        {
            case TokenKind.Number:
                this.Advance();
                return new NumberNode(token.Text, token.Position);

            case TokenKind.Identifier:
                this.Advance();
                return this.Current.Kind is TokenKind.LeftParenthesis ? this.ParseFunction(token) : new NameNode(token.Text, token.Position);

            case TokenKind.LeftParenthesis:
                this.Advance();
                ExpressionNode inner = this.ParseExpression();
                this.Expect(TokenKind.RightParenthesis);
                return inner;

            case TokenKind.End:
                throw new ExpressionException("The expression ends too soon. Is a number or a closing parenthesis missing?", token.Position);

            default:
                throw new ExpressionException($"Expected a number here, not '{token.Text}'.", token.Position);
        }
    }

    /// <summary>
    /// Parses the parenthesised, comma-separated arguments of a function call.
    /// </summary>
    /// <param name="name">The token naming the function.</param>
    /// <returns>Returns the parsed function call.</returns>
    private FunctionNode ParseFunction(Token name)
    {
        this.Expect(TokenKind.LeftParenthesis);
        List<ExpressionNode> arguments = [];

        if (this.Current.Kind is not TokenKind.RightParenthesis)
        {
            arguments.Add(this.ParseExpression());

            while (this.Current.Kind is TokenKind.Comma)
            {
                this.Advance();
                arguments.Add(this.ParseExpression());
            }
        }

        this.Expect(TokenKind.RightParenthesis);
        return new FunctionNode(name.Text, arguments, name.Position);
    }

    /// <summary>
    /// Moves past the current token.
    /// </summary>
    /// <returns>Returns the token moved past.</returns>
    private Token Advance() => this.tokens[this.index++];

    /// <summary>
    /// Moves past the current token, which must be of the specified kind.
    /// </summary>
    /// <param name="kind">The kind of token expected.</param>
    /// <exception cref="ExpressionException">Thrown when the current token is of another kind.</exception>
    private void Expect(TokenKind kind)
    {
        Token token = this.Current;

        if (token.Kind == kind)
        {
            this.Advance();
            return;
        }

        string expected = kind switch
        {
            TokenKind.RightParenthesis => "a closing parenthesis",
            TokenKind.LeftParenthesis => "an opening parenthesis",
            _ => "the end of the expression"
        };

        string found = token.Kind is TokenKind.End ? "the end of the expression" : $"'{token.Text}'";
        throw new ExpressionException($"Expected {expected}, but found {found}.", token.Position);
    }
}
