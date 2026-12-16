namespace ShadcnBlazor.ContextMenus;

/// <summary>
/// The menu container side of the context menu interaction: the component that owns the open state
/// and the focused item. Implemented by the root <see cref="ContextMenu"/> and by
/// <see cref="ContextMenuSub"/>.
/// </summary>
public interface IContextMenuParent
{
    /// <summary>
    /// Whether the menu is currently open.
    /// </summary>
    public bool IsOpen { get; }

    /// <summary>
    /// Moves the focus tracking to the given item.
    /// </summary>
    /// <param name="item">The item that gains focus.</param>
    /// <returns>A task that completes once the focus has moved.</returns>
    public Task ChangeFocusAsync(IContextMenuItem item);

    /// <summary>
    /// Closes the menu.
    /// </summary>
    /// <returns>A task that completes once the menu is closed.</returns>
    public Task CloseMenuAsync();
}