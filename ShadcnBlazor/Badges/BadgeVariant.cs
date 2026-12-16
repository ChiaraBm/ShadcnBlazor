namespace ShadcnBlazor.Badges;

/// <summary>
/// Visual style of a <see cref="Badge"/>. Each variant has built-in hover styles when the badge
/// wraps a link.
/// </summary>
public enum BadgeVariant
{
    /// <summary>
    /// Filled with the primary color and primary foreground text.
    /// </summary>
    Primary = 0,

    /// <summary>
    /// Filled with the secondary color and secondary foreground text.
    /// </summary>
    Secondary = 1,

    /// <summary>
    /// Filled with the destructive color, typically used for errors or critical states.
    /// </summary>
    Destructive = 2,

    /// <summary>
    /// No background fill; uses foreground-colored text.
    /// </summary>
    Outline = 3
}