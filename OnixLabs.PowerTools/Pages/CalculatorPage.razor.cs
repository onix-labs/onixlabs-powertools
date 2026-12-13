using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using OnixLabs.PowerTools.Tools.Calculator;

namespace OnixLabs.PowerTools.Pages;

/// <summary>
/// Represents the calculator: a pocket scientific calculator whose expression is evaluated as it's typed or keyed in, in the number type of
/// the person's choice.
/// </summary>
public sealed partial class CalculatorPage : ComponentBase
{
    /// <summary>
    /// The most results the tape keeps.
    /// </summary>
    private const int HistoryLength = 50;

    /// <summary>
    /// The results kept so far, newest first.
    /// </summary>
    private readonly List<CalculationRecord> history = [];

    /// <summary>
    /// The calculators on offer, one for each number type.
    /// </summary>
    private IReadOnlyList<ICalculatorEngine> engines = CalculatorEngines.Create(CalculatorEngines.DefaultDecimalPlaces);

    /// <summary>
    /// The name of the selected number type.
    /// </summary>
    private string engineName = "BigDecimal";

    /// <summary>
    /// The result of the expression as it stands, or <see langword="null"/> if there isn't one.
    /// </summary>
    private CalculationResult? result;

    /// <summary>
    /// What's wrong with the expression as it stands, or <see langword="null"/> if nothing is.
    /// </summary>
    private string? error;

    /// <summary>
    /// A value indicating whether equals has just been pressed, so the next key starts afresh, or carries on from the answer if it's an operator.
    /// </summary>
    private bool isFresh;

    /// <summary>
    /// The expression field, which the keys type into.
    /// </summary>
    private ElementReference expressionInput;

    /// <summary>
    /// Gets or sets the expression being typed.
    /// </summary>
    /// <value>The expression, as typed or keyed in.</value>
    private string Expression { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of decimal places that BigDecimal carries division and roots to.
    /// </summary>
    /// <value>A whole number from 0 to <see cref="DecimalNumberSystem.MaximumDecimalPlaces"/>; values outside that are brought within it.</value>
    private int DecimalPlaces
    {
        get;
        set
        {
            field = int.Clamp(value, 0, DecimalNumberSystem.MaximumDecimalPlaces);
            this.engines = CalculatorEngines.Create(field);
        }
    } = CalculatorEngines.DefaultDecimalPlaces;

    /// <summary>
    /// Gets the selected calculator.
    /// </summary>
    /// <value>The calculator for the selected number type.</value>
    private ICalculatorEngine Engine => this.engines.First(engine => engine.Name == this.engineName);

    /// <summary>
    /// Gets the previous result, which expressions can use as <c>ans</c>.
    /// </summary>
    /// <value>The newest result on the tape, or <see langword="null"/> if the tape is empty.</value>
    private string? Answer => this.history.Count > 0 ? this.history[0].Value : null;

    /// <summary>
    /// Gets the mode shown in the corner of the display, as a pocket calculator shows DEG or FIX.
    /// </summary>
    /// <value>The number type, abbreviated, with BigDecimal's decimal places, such as <c>DEC 50</c>.</value>
    private string ModeIndicator => this.Engine is DecimalNumberSystem ? $"DEC {this.DecimalPlaces}" : this.Engine.Name.ToUpperInvariant().Replace("FLOAT", "F", StringComparison.Ordinal);

    /// <summary>
    /// Gets the class that sizes the result on the display, so a long one steps down, as a calculator's digits can't grow.
    /// </summary>
    /// <value><c>is-long</c> past 18 characters, <c>is-very-long</c> past 120, or an empty string for a result that fits at full size.</value>
    private string ValueSizeClass => this.result?.Value.Length switch
    {
        > 120 => "is-very-long",
        > 18 => "is-long",
        _ => string.Empty
    };

    /// <summary>
    /// Determines whether a key can be pressed in the selected number type.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <returns>Returns <see langword="true"/> unless the key needs a function the number type doesn't have, or is equals with nothing to keep.</returns>
    private bool Supports(CalculatorKey key) => key.Kind is CalculatorKeyKind.Equals
        ? this.result is not null
        : key.Function is null || this.Engine.Symbols.Any(symbol => symbol.Insertion == $"{key.Function}(");

    /// <summary>
    /// Selects a number type, and recalculates the expression in it.
    /// </summary>
    /// <param name="name">The name of the number type.</param>
    private void SelectEngine(string name)
    {
        this.engineName = name;
        this.Recalculate();
    }

    /// <summary>
    /// Responds to a key on the keypad.
    /// </summary>
    /// <param name="key">The key pressed.</param>
    /// <returns>Returns a task that completes once the key has taken effect.</returns>
    private async Task PressAsync(CalculatorKey key)
    {
        switch (key.Kind)
        {
            case CalculatorKeyKind.Clear:
                this.isFresh = false;
                this.Expression = string.Empty;
                this.Recalculate();
                break;

            case CalculatorKeyKind.Delete:
                this.isFresh = false;
                await this.CallFieldAsync("onixlabs.deleteBackward");
                break;

            case CalculatorKeyKind.Equals:
                this.Commit();
                break;

            default:
                await this.TypeAsync(key.Text, key.Kind);
                break;
        }
    }

    /// <summary>
    /// Types text into the expression at its cursor; straight after equals, an operator carries on from the answer and anything else starts afresh.
    /// </summary>
    /// <param name="text">The text to type.</param>
    /// <param name="kind">The kind of key typing it.</param>
    /// <returns>Returns a task that completes once the text has been typed.</returns>
    private async Task TypeAsync(string text, CalculatorKeyKind kind)
    {
        if (!this.isFresh)
        {
            await this.CallFieldAsync("onixlabs.insertText", text);
            return;
        }

        this.isFresh = false;
        this.Expression = kind is CalculatorKeyKind.Operator ? $"{NumberSystem<OnixLabs.Numerics.BigDecimal>.AnswerName}{text}" : text;
        this.Recalculate();
    }

    /// <summary>
    /// Calls a script that edits the expression field, which then reports the change as typing would.
    /// </summary>
    /// <param name="identifier">The script to call.</param>
    /// <param name="arguments">The arguments after the field.</param>
    /// <returns>Returns a task that completes once the script has run.</returns>
    private async Task CallFieldAsync(string identifier, params object[] arguments)
    {
        try
        {
            await this.JavaScript.InvokeVoidAsync(identifier, [this.expressionInput, .. arguments]);
        }
        catch (JSException)
        {
            // Why: site.js failed to load; the keys can't type, but the field still takes typing from the keyboard.
        }
    }

    /// <summary>
    /// Recalculates after the expression is typed in, which ends any fresh start after equals.
    /// </summary>
    private void OnExpressionEdited()
    {
        this.isFresh = false;
        this.Recalculate();
    }

    /// <summary>
    /// Clears the expression when Escape is pressed, as AC does.
    /// </summary>
    /// <param name="key">The key event.</param>
    private void OnExpressionKeyDown(KeyboardEventArgs key)
    {
        if (key.Key is not "Escape")
            return;

        this.isFresh = false;
        this.Expression = string.Empty;
        this.Recalculate();
    }

    /// <summary>
    /// Evaluates the expression as it stands.
    /// </summary>
    private void Recalculate()
    {
        this.result = null;
        this.error = null;

        if (string.IsNullOrWhiteSpace(this.Expression))
            return;

        try
        {
            this.result = this.Engine.Evaluate(this.Expression, this.Answer);
        }
        catch (ExpressionException exception)
        {
            this.error = exception.Position is int position ? $"{exception.Message} (at character {position + 1})" : exception.Message;
        }
    }

    /// <summary>
    /// Keeps the current result on the tape, where it becomes <c>ans</c>, and readies the next key to start afresh.
    /// </summary>
    private void Commit()
    {
        if (this.result is null)
            return;

        this.history.Insert(0, new CalculationRecord(this.Expression, this.result.Value, this.Engine.Name));

        if (this.history.Count > HistoryLength)
            this.history.RemoveAt(this.history.Count - 1);

        this.isFresh = true;
    }

    /// <summary>
    /// Puts an expression from the tape back on the display.
    /// </summary>
    /// <param name="expression">The expression to use again.</param>
    /// <returns>Returns a task that completes once the field has focus.</returns>
    private async Task ReuseAsync(string expression)
    {
        this.isFresh = false;
        this.Expression = expression;
        this.Recalculate();
        await this.expressionInput.FocusAsync();
    }

    /// <summary>
    /// Empties the tape, which also forgets <c>ans</c>.
    /// </summary>
    private void ClearHistory()
    {
        this.history.Clear();
        this.Recalculate();
    }

    /// <summary>
    /// Represents a result kept on the tape.
    /// </summary>
    /// <param name="Expression">The expression that was evaluated.</param>
    /// <param name="Value">The result.</param>
    /// <param name="EngineName">The name of the number type it was evaluated in.</param>
    private sealed record CalculationRecord(string Expression, string Value, string EngineName);
}
