namespace ShadcnBlazor.Markers;

/// <summary>
/// Visual style variants of the <c>Marker</c> component.
/// </summary>
public enum MarkerVariant
{
    /// <summary>
    /// A plain marker row without any decoration.
    /// </summary>
    Default = 0,
    /// <summary>
    /// Adds a horizontal rule before and after the marker to group consecutive markers.
    /// </summary>
    Separator = 1,
    /// <summary>
    /// Draws a bottom border below the marker.
    /// </summary>
    Border = 2
}
