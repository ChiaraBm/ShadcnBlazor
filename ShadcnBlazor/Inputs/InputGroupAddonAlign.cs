namespace ShadcnBlazor.Inputs;

/// <summary>
/// Position of an <see cref="InputGroupAddon"/> relative to the group input.
/// </summary>
public enum InputGroupAddonAlign
{
    /// <summary>
    /// Places the addon at the inline start of the group, before the input.
    /// </summary>
    InlineStart = 0,

    /// <summary>
    /// Places the addon at the inline end of the group, after the input.
    /// </summary>
    InlineEnd = 1,

    /// <summary>
    /// Places the addon as a full-width row at the block start, above the input.
    /// </summary>
    BlockStart = 2,

    /// <summary>
    /// Places the addon as a full-width row at the block end, below the input.
    /// </summary>
    BlockEnd = 3
}