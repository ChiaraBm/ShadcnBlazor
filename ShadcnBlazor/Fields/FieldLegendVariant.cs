namespace ShadcnBlazor.Fields;

/// <summary>
/// Legend variant of a <see cref="FieldLegend"/>.
/// </summary>
public enum FieldLegendVariant
{
    /// <summary>
    /// Legend rendered with the base legend styling (larger <c>text-base</c> text). This is the
    /// default.
    /// </summary>
    Legend = 0,

    /// <summary>
    /// Legend rendered with the smaller label styling (<c>text-sm</c> text).
    /// </summary>
    Label = 1
}