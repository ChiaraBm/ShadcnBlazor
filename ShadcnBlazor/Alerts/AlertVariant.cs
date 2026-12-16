namespace ShadcnBlazor.Alerts;

/// <summary>
/// Visual style variant of an <see cref="Alert"/>.
/// </summary>
public enum AlertVariant
{
    /// <summary>
    /// Default variant, rendered with the card background and card foreground color
    /// (<c>bg-card text-card-foreground</c>).
    /// </summary>
    Default = 0,

    /// <summary>
    /// Destructive variant, rendered with the destructive text color.
    /// </summary>
    Destructive = 1
}