namespace ShadcnBlazor.Menubars;

/// <summary>
/// Implemented by components that own a menubar dropdown, such as <see cref="MenubarMenu"/> and
/// <see cref="MenubarSub"/>, letting the items inside coordinate focus and closing.
/// </summary>
public interface IMenubarParent
{
    /// <summary>
    /// Whether the dropdown owned by this parent is open.
    /// </summary>
    public bool IsOpen { get; }

    /// <summary>
    /// Moves focus to the given item, unfocusing the previously focused item.
    /// </summary>
    /// <param name="item">The item that receives focus.</param>
    /// <returns>A task that completes when focus has moved.</returns>
    public Task ChangeFocusAsync(IMenubarItem item);

    /// <summary>
    /// Closes the dropdown and any enclosing menu.
    /// </summary>
    /// <returns>A task that completes when the menu has been closed.</returns>
    public Task CloseMenuAsync();
}