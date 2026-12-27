namespace UndimOLED;

/// <summary>What Windows says about the user (QUERY_USER_NOTIFICATION_STATE). Only the values the tool acts on have a name.</summary>
internal enum UserState
{
    Unknown = 0,

    /// <summary>The PC is locked or shows a screen saver.</summary>
    NotPresent = 1,

    // 2 (busy) has no name on purpose: Windows does not say which window it is about
    FullScreenDirect3D = 3,
    Presentation = 4,
}
