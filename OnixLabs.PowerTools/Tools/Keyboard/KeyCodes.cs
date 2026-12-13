namespace OnixLabs.PowerTools.Tools.Keyboard;

/// <summary>
/// Represents the <c>code</c> values of the keys on a standard keyboard, as the W3C's UI Events KeyboardEvent code Values defines them.
/// </summary>
internal static class KeyCodes
{
    /// <summary>
    /// Gets the keys, grouped as they sit on the keyboard.
    /// </summary>
    /// <value>The letters, digits, punctuation, editing and navigation keys, modifiers, function keys and the numeric keypad.</value>
    public static IReadOnlyList<KeyCode> All { get; } =
    [
        .. Enumerable.Range('A', 26).Select(letter => new KeyCode($"Key{(char)letter}", ((char)char.ToLowerInvariant((char)letter)).ToString(), $"Letter {(char)letter}")),
        .. Enumerable.Range(0, 10).Select(digit => new KeyCode($"Digit{digit}", digit.ToString(System.Globalization.CultureInfo.InvariantCulture), $"Digit {digit}, above the letters")),
        new("Minus", "-", "Minus and underscore"),
        new("Equal", "=", "Equals and plus"),
        new("BracketLeft", "[", "Left bracket and brace"),
        new("BracketRight", "]", "Right bracket and brace"),
        new("Backslash", "\\", "Backslash and vertical bar"),
        new("Semicolon", ";", "Semicolon and colon"),
        new("Quote", "'", "Apostrophe and double quote"),
        new("Backquote", "`", "Backtick and tilde"),
        new("Comma", ",", "Comma and less-than"),
        new("Period", ".", "Full stop and greater-than"),
        new("Slash", "/", "Slash and question mark"),
        new("IntlBackslash", "\\", "The extra key beside left Shift on ISO keyboards, as in the UK"),
        new("Space", " ", "Space bar"),
        new("Enter", "Enter", "Enter or Return"),
        new("Tab", "Tab", "Tab"),
        new("Backspace", "Backspace", "Backspace"),
        new("Delete", "Delete", "Delete forward"),
        new("Insert", "Insert", "Insert"),
        new("Escape", "Escape", "Escape"),
        new("ArrowUp", "ArrowUp", "Up arrow"),
        new("ArrowDown", "ArrowDown", "Down arrow"),
        new("ArrowLeft", "ArrowLeft", "Left arrow"),
        new("ArrowRight", "ArrowRight", "Right arrow"),
        new("Home", "Home", "Home"),
        new("End", "End", "End"),
        new("PageUp", "PageUp", "Page up"),
        new("PageDown", "PageDown", "Page down"),
        new("ShiftLeft", "Shift", "Left Shift"),
        new("ShiftRight", "Shift", "Right Shift"),
        new("ControlLeft", "Control", "Left Ctrl"),
        new("ControlRight", "Control", "Right Ctrl"),
        new("AltLeft", "Alt", "Left Alt, or Option on a Mac"),
        new("AltRight", "Alt", "Right Alt, or AltGr on many layouts"),
        new("MetaLeft", "Meta", "Left Windows or Command key"),
        new("MetaRight", "Meta", "Right Windows or Command key"),
        new("CapsLock", "CapsLock", "Caps Lock"),
        new("ContextMenu", "ContextMenu", "Menu key"),
        new("PrintScreen", "PrintScreen", "Print Screen"),
        new("ScrollLock", "ScrollLock", "Scroll Lock"),
        new("Pause", "Pause", "Pause and Break"),
        .. Enumerable.Range(1, 12).Select(number => new KeyCode($"F{number}", $"F{number}", $"Function key {number}")),
        .. Enumerable.Range(0, 10).Select(digit => new KeyCode($"Numpad{digit}", digit.ToString(System.Globalization.CultureInfo.InvariantCulture), $"Keypad {digit}")),
        new("NumpadDecimal", ".", "Keypad decimal point"),
        new("NumpadAdd", "+", "Keypad plus"),
        new("NumpadSubtract", "-", "Keypad minus"),
        new("NumpadMultiply", "*", "Keypad multiply"),
        new("NumpadDivide", "/", "Keypad divide"),
        new("NumpadEnter", "Enter", "Keypad Enter"),
        new("NumLock", "NumLock", "Num Lock, or Clear on a Mac")
    ];
}
