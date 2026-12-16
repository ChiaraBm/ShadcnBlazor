namespace ShadcnBlazor.Dropdowns;

/// <summary>
/// Implemented by dropdown menu items so the enclosing menu can track focus between items.
/// </summary>
public interface IDropdownMenuItem
{
    /// <summary>
    /// Called when focus moves from this item to another item in the menu.
    /// </summary>
    public Task OnUnfocusAsync();
}