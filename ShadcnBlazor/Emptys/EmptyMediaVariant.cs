namespace ShadcnBlazor.Emptys;

/// <summary>
/// The visual variants of the media element rendered by <see cref="EmptyMedia"/>.
/// </summary>
public enum EmptyMediaVariant
{
    /// <summary>
    /// Renders a transparent, size-agnostic container. This is the default variant.
    /// </summary>
    Default = 0,

    /// <summary>
    /// Renders a muted rounded <c>size-10</c> square that sizes any nested <c>svg</c> element to
    /// <c>size-6</c>.
    /// </summary>
    Icon = 1
}