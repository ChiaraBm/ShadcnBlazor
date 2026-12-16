namespace ShadcnBlazor.ScrollArea;

/// <summary>
/// Layout direction of a <see cref="ScrollArea"/>, used to place its scrollbars.
/// </summary>
public enum ScrollAreaDirection
{
    /// <summary>
    /// Left-to-right layout. Scrollbars are placed on the default edge.
    /// </summary>
    Ltr = 0,
    /// <summary>
    /// Right-to-left layout. Scrollbar placement is flipped for right-to-left content.
    /// </summary>
    Rtl = 1,
}