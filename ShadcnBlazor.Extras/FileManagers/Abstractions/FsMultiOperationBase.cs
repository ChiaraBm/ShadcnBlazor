using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Buttons;
using ShadcnBlazor.ContextMenus;
using ShadcnBlazor.Dropdowns;

namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// Base class for operations that apply to multiple entries at once, registered through
/// <c>FileManagerOptions.AddMultiOperation&lt;T&gt;()</c>. Multi operations are offered in the
/// toolbar while entries are selected, and in the per-row dropdown menu and the right-click
/// context menu.
/// </summary>
public abstract class FsMultiOperationBase : IFsOperation
{
    /// <summary>
    /// The content (icon and label) rendered for the operation in menus and toolbar buttons.
    /// </summary>
    public abstract RenderFragment Content { get; }

    /// <summary>
    /// The sort order of the operation among the other multi operations.
    /// </summary>
    public abstract int Order { get; }
    
    /// <summary>
    /// Extra CSS classes applied to the operation's dropdown menu item. Set from the operation's
    /// constructor or an object initializer.
    /// </summary>
    public string? DropdownClassName { get; protected set; }

    /// <summary>
    /// The variant of the operation's dropdown menu item. Defaults to <c>Default</c>.
    /// </summary>
    public DropdownMenuItemVariant DropdownItemVariant { get; protected set; } = DropdownMenuItemVariant.Default;
    
    /// <summary>
    /// Extra CSS classes applied to the operation's toolbar button. Set from the operation's
    /// constructor or an object initializer.
    /// </summary>
    public string? ToolbarClassName { get; protected set; }

    /// <summary>
    /// The variant of the operation's toolbar button. Defaults to <c>Outline</c>.
    /// </summary>
    public ButtonVariant ToolbarButtonVariant { get; protected set; } = ButtonVariant.Outline;

    /// <summary>
    /// The size of the operation's toolbar button. Defaults to <c>Default</c>.
    /// </summary>
    public ButtonSize ToolbarButtonSize { get; protected set; } = ButtonSize.Default;
    
    /// <summary>
    /// Extra CSS classes applied to the operation's context menu item. Set from the operation's
    /// constructor or an object initializer.
    /// </summary>
    public string? ContextMenuClassName { get; protected set; }

    /// <summary>
    /// The variant of the operation's context menu item. Defaults to <c>Default</c>.
    /// </summary>
    public ContextMenuItemVariant ContextMenuItemVariant { get; protected set; } = ContextMenuItemVariant.Default;

    /// <summary>
    /// Executes the operation on the given entries.
    /// </summary>
    /// <param name="workingDirectory">The folder currently displayed by the file manager.</param>
    /// <param name="fsEntries">The entries the operation applies to.</param>
    /// <param name="fsAccess">The storage backend to operate on.</param>
    /// <param name="fileManager">
    /// The owning file manager, used to refresh the listing after the operation.
    /// </param>
    /// <returns>The task that completes once the operation has finished.</returns>
    public abstract Task ExecuteAsync(
        string workingDirectory,
        FsEntry[] fsEntries,
        IFsAccess fsAccess,
        IFileManager fileManager
    );

    /// <summary>
    /// Checks whether the operation can run against the given storage backend. Incompatible
    /// operations are filtered out when the file manager initializes.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public abstract bool CheckCompatability(IFsAccess fsAccess);
}