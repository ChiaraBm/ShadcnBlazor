namespace ShadcnBlazor.Items;

/// <summary>
/// Media style, applied through the <c>data-variant</c> attribute.
/// </summary>
public enum ItemMediaVariant
{
    /// <summary>
    /// Transparent background (<c>bg-transparent</c>).
    /// </summary>
    Default = 0,
    /// <summary>
    /// Icon style (<c>size-8 border rounded-sm bg-muted</c>).
    /// </summary>
    Icon = 1,
    /// <summary>
    /// Image style (<c>size-10 rounded-sm overflow-hidden</c>).
    /// </summary>
    Image = 2
}