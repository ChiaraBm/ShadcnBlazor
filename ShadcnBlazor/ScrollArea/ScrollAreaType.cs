namespace ShadcnBlazor.ScrollArea;

/// <summary>
/// Selects when the scrollbar of a <see cref="ScrollArea"/> is shown.
/// </summary>
public enum ScrollAreaType
{
    /// <summary>
    /// The scrollbar is only shown when the content overflows the scroll area.
    /// </summary>
    Auto = 0,
    /// <summary>
    /// The scrollbar is always visible.
    /// </summary>
    Always = 1,
    /// <summary>
    /// The scrollbar is visible while the pointer is over the scroll area.
    /// </summary>
    Hover = 2,
    /// <summary>
    /// The scrollbar is visible only while scrolling, then hidden after
    /// <see cref="ScrollArea.ScrollHideDelay"/> milliseconds.
    /// </summary>
    Scroll = 3
}