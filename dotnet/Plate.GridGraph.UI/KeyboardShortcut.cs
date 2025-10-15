namespace Plate.GridGraph.UI;

/// <summary>
/// Represents a keyboard shortcut with key and modifiers.
/// </summary>
public record KeyboardShortcut
{
    public Key Key { get; init; }
    public KeyModifiers Modifiers { get; init; }

    public KeyboardShortcut(Key key, KeyModifiers modifiers = KeyModifiers.None)
    {
        Key = key;
        Modifiers = modifiers;
    }

    /// <summary>
    /// Checks if this shortcut matches a key event.
    /// </summary>
    public bool Matches(Key key, KeyModifiers modifiers)
    {
        return Key == key && Modifiers == modifiers;
    }

    public override string ToString()
    {
        var parts = new List<string>();

        if (Modifiers.HasFlag(KeyModifiers.Ctrl))
            parts.Add("Ctrl");
        if (Modifiers.HasFlag(KeyModifiers.Alt))
            parts.Add("Alt");
        if (Modifiers.HasFlag(KeyModifiers.Shift))
            parts.Add("Shift");

        parts.Add(Key.ToString());

        return string.Join("+", parts);
    }

    // Common shortcuts
    public static KeyboardShortcut Undo => new(Key.Z, KeyModifiers.Ctrl);
    public static KeyboardShortcut Redo => new(Key.Y, KeyModifiers.Ctrl);
    public static KeyboardShortcut Delete => new(Key.Delete);
    public static KeyboardShortcut SelectAll => new(Key.A, KeyModifiers.Ctrl);
    public static KeyboardShortcut Copy => new(Key.C, KeyModifiers.Ctrl);
    public static KeyboardShortcut Paste => new(Key.V, KeyModifiers.Ctrl);
    public static KeyboardShortcut Cut => new(Key.X, KeyModifiers.Ctrl);
    public static KeyboardShortcut Save => new(Key.S, KeyModifiers.Ctrl);
    public static KeyboardShortcut Open => new(Key.O, KeyModifiers.Ctrl);
    public static KeyboardShortcut New => new(Key.N, KeyModifiers.Ctrl);
    public static KeyboardShortcut Find => new(Key.F, KeyModifiers.Ctrl);
    public static KeyboardShortcut Escape => new(Key.Escape);
    public static KeyboardShortcut Enter => new(Key.Enter);
}

/// <summary>
/// Keyboard key enumeration.
/// </summary>
public enum Key
{
    // Letters
    A, B, C, D, E, F, G, H, I, J, K, L, M,
    N, O, P, Q, R, S, T, U, V, W, X, Y, Z,

    // Numbers
    D0, D1, D2, D3, D4, D5, D6, D7, D8, D9,

    // Function keys
    F1, F2, F3, F4, F5, F6, F7, F8, F9, F10, F11, F12,

    // Navigation
    Left, Right, Up, Down,
    Home, End, PageUp, PageDown,

    // Editing
    Backspace, Delete, Insert,
    Enter, Escape, Tab, Space,

    // Punctuation
    Comma, Period, Slash, Backslash,
    Semicolon, Quote, Backtick,
    LeftBracket, RightBracket,
    Minus, Equals,

    // Special
    PrintScreen, ScrollLock, Pause,

    // Numpad
    NumPad0, NumPad1, NumPad2, NumPad3, NumPad4,
    NumPad5, NumPad6, NumPad7, NumPad8, NumPad9,
    NumPadDivide, NumPadMultiply, NumPadSubtract,
    NumPadAdd, NumPadDecimal, NumPadEnter
}

/// <summary>
/// Keyboard modifier flags.
/// </summary>
[Flags]
public enum KeyModifiers
{
    None = 0,
    Ctrl = 1,
    Alt = 2,
    Shift = 4,
    Meta = 8  // Windows/Command key
}
