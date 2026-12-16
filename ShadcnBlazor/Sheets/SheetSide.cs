namespace ShadcnBlazor.Sheets;

/// <summary>
/// The edge of the screen a <see cref="Sheet"/> slides in from.
/// </summary>
public enum SheetSide
{
    /// <summary>
    /// The sheet slides in from the top edge, rendering as a horizontal panel with a bottom border.
    /// </summary>
    Top = 0,
    /// <summary>
    /// The sheet slides in from the right edge with a left border. This is the default side.
    /// </summary>
    Right = 1,
    /// <summary>
    /// The sheet slides in from the bottom edge, rendering as a horizontal panel with a top border.
    /// </summary>
    Bottom = 2,
    /// <summary>
    /// The sheet slides in from the left edge with a right border.
    /// </summary>
    Left = 3
}