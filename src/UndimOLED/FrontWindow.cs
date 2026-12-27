namespace UndimOLED;

/// <summary>What Windows says about the window in front. Holds no title and no program name.</summary>
internal readonly record struct FrontWindow(string ClassName, bool CoversScreen, bool HasCaption, bool IsMaximized);
