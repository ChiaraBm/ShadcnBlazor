namespace ShadcnBlazor.Toggles;

/// <summary>
/// The height and minimum width options for the <c>Toggle</c> button.
/// </summary>
public enum ToggleSize
{
    /// <summary>
    /// The default size. Renders <c>h-9</c> with a minimum width of <c>min-w-9</c>.
    /// </summary>
    Default = 0,
    /// <summary>
    /// A small size. Renders <c>h-8</c> with a minimum width of <c>min-w-8</c>.
    /// </summary>
    Sm = 1,
    /// <summary>
    /// A large size. Renders <c>h-10</c> with a minimum width of <c>min-w-10</c>.
    /// </summary>
    Lg = 2
}