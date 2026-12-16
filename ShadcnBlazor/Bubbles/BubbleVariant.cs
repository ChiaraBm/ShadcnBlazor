namespace ShadcnBlazor.Bubbles;

/// <summary>
/// Visual style of a bubble.
/// </summary>
public enum BubbleVariant
{
    /// <summary>
    /// The default style, with the content box filled with the primary color.
    /// </summary>
    Default = 0,

    /// <summary>
    /// The content box is filled with the secondary color.
    /// </summary>
    Secondary = 1,

    /// <summary>
    /// The content box is filled with the muted color.
    /// </summary>
    Muted = 2,

    /// <summary>
    /// The content box is filled with a desaturated tint of the primary color.
    /// </summary>
    Tinted = 3,

    /// <summary>
    /// The content box has a border and the background color.
    /// </summary>
    Outline = 4,

    /// <summary>
    /// No border, no padding and a transparent background.
    /// </summary>
    Ghost = 5,

    /// <summary>
    /// The content box uses the destructive colors.
    /// </summary>
    Destructive = 6
}
