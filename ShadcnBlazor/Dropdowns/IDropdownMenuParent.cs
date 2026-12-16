namespace ShadcnBlazor.Dropdowns;

/// <summary>
/// Implemented by dropdown menu containers, such as <see cref="DropdownMenu"/> and
/// <see cref="DropdownMenuSub"/>, to coordinate the open state and item focus.
/// </summary>
public interface IDropdownMenuParent
{
    /// <summary>
    /// Whether the menu is currently open.
    /// </summary>
    public bool IsOpen { get; }

    /// <summary>
    /// Moves focus to the given item, unfocusing the previously focused item.
    /// </summary>
    /// <param name="item">The item that received focus.</param>
    public Task ChangeFocusAsync(IDropdownMenuItem item);

    /// <summary>
    /// Closes the menu.
    /// </summary>
    public Task CloseMenuAsync();
}