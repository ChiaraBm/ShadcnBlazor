namespace ShadcnBlazor.Fields;

/// <summary>
/// Layout orientation of a <see cref="Field"/> and its children.
/// </summary>
public enum FieldOrientation
{
    /// <summary>
    /// Stacks the label, input and description vertically. This is the default orientation.
    /// </summary>
    Vertical = 0,

    /// <summary>
    /// Places the control next to the label.
    /// </summary>
    Horizontal = 1,

    /// <summary>
    /// Vertical on small screens and horizontal on <c>md</c> screens and above.
    /// </summary>
    Responsive = 2
}