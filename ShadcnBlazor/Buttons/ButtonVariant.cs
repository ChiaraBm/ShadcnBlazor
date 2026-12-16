namespace ShadcnBlazor.Buttons;

/// <summary>
/// Visual style of a <see cref="Button"/>.
/// </summary>
public enum ButtonVariant
{
    /// <summary>
    /// Filled with the primary color and primary foreground text.
    /// </summary>
    Default = 0,
    /// <summary>
    /// Outlined with a border and the background color, with an accent hover style.
    /// </summary>
    Outline = 1,
    /// <summary>
    /// Filled with the destructive color, typically used for dangerous actions.
    /// </summary>
    Destructive = 2,
    /// <summary>
    /// Filled with the secondary color and secondary foreground text.
    /// </summary>
    Secondary = 3,
    /// <summary>
    /// No background fill until hovered, where it gains an accent background.
    /// </summary>
    Ghost = 4,
    /// <summary>
    /// Styled as a link with primary-colored text, underlined on hover.
    /// </summary>
    Link = 5
}