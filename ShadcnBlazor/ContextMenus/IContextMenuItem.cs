namespace ShadcnBlazor.ContextMenus;

/// <summary>
/// A focusable item inside a context menu or submenu. Implemented by <see cref="ContextMenuItem"/>,
/// <see cref="ContextMenuCheckboxItem"/>, <see cref="ContextMenuRadioItem"/> and
/// <see cref="ContextMenuSub"/> so the parent can track which item holds the focus.
/// </summary>
public interface IContextMenuItem
{
    /// <summary>
    /// Called when focus moves to another item.
    /// </summary>
    /// <returns>A task that completes once the item has been unfocused.</returns>
    public Task OnUnfocusAsync();
}