namespace ShadcnBlazor.Drawers;

/// <summary>
/// The screen edge a drawer slides in from.
/// </summary>
public enum DrawerDirection
{
    /// <summary>
    /// The drawer slides in from the top edge of the screen.
    /// </summary>
    Top = 0,
    /// <summary>
    /// The drawer slides in from the bottom edge of the screen. This is the default, matching the
    /// mobile sheet pattern.
    /// </summary>
    Bottom = 1,
    /// <summary>
    /// The drawer slides in from the left edge of the screen.
    /// </summary>
    Left = 2,
    /// <summary>
    /// The drawer slides in from the right edge of the screen.
    /// </summary>
    Right = 3
}