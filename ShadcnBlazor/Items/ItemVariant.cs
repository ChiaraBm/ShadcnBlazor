namespace ShadcnBlazor.Items;

/// <summary>
/// Item visual style, applied through the <c>data-variant</c> attribute.
/// </summary>
public enum ItemVariant
{
    /// <summary>
    /// Transparent background (<c>bg-transparent</c>).
    /// </summary>
    Default = 0,
    /// <summary>
    /// Bordered style (<c>border-border</c>).
    /// </summary>
    Outline = 1,
    /// <summary>
    /// Muted background (<c>bg-muted/50</c>).
    /// </summary>
    Muted = 2
}