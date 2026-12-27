namespace UndimOLED;

/// <summary>What Windows says about the window in front. Holds no window title.</summary>
internal readonly record struct FrontWindow(string ClassName, bool CoversScreen, bool HasCaption, bool IsMaximized);
