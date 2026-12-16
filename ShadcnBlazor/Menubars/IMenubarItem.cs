namespace ShadcnBlazor.Menubars;

/// <summary>
/// Implemented by focusable items inside a menubar dropdown, such as <see cref="MenubarItem"/>, so the
/// enclosing menu can track which item currently has focus.
/// </summary>
public interface IMenubarItem
{
    /// <summary>
    /// Called when focus moves away from the item to another one.
    /// </summary>
    /// <returns>A task that completes when the item has been unfocused.</returns>
    public Task OnUnfocusAsync();
}