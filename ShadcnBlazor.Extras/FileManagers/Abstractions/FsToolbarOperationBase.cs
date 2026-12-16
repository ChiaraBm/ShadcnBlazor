using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Buttons;
using ShadcnBlazor.Dropdowns;

namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// Base class for operations rendered as toolbar buttons, registered through
/// <c>FileManagerOptions.AddToolbarOperation&lt;T&gt;()</c>. Toolbar operations are shown while
/// no entry is selected; operations beyond the first few move into a dropdown menu.
/// </summary>
public abstract class FsToolbarOperationBase : IFsOperation
{
    /// <summary>
    /// The content (icon and label) rendered in the toolbar button and the overflow dropdown item.
    /// </summary>
    public abstract RenderFragment Content { get; }

    /// <summary>
    /// The sort order of the operation among the other toolbar operations.
    /// </summary>
    public abstract int Order { get; }
    
    /// <summary>
    /// Extra CSS classes applied to the operation's toolbar button. Set from the operation's
    /// constructor or an object initializer.
    /// </summary>
    public string? ToolbarClassName { get; protected set; }

    /// <summary>
    /// Extra CSS classes applied to the operation's overflow dropdown item. Set from the
    /// operation's constructor or an object initializer.
    /// </summary>
    public string? DropdownClassName { get; protected set; }

    /// <summary>
    /// The variant of the operation's toolbar button. Defaults to <c>Outline</c>.
    /// </summary>
    public ButtonVariant ToolbarButtonVariant { get; protected set; } = ButtonVariant.Outline;

    /// <summary>
    /// The size of the operation's toolbar button. Defaults to <c>Default</c>.
    /// </summary>
    public ButtonSize ToolbarButtonSize { get; protected set; } = ButtonSize.Default;

    /// <summary>
    /// The variant of the operation's overflow dropdown item. Defaults to <c>Default</c>.
    /// </summary>
    public DropdownMenuItemVariant DropdownItemVariant { get; protected set; } = DropdownMenuItemVariant.Default;

    /// <summary>
    /// Executes the operation on the folder currently displayed by the file manager.
    /// </summary>
    /// <param name="workingDirectory">The folder currently displayed by the file manager.</param>
    /// <param name="fsAccess">The storage backend to operate on.</param>
    /// <param name="fileManager">
    /// The owning file manager, used to refresh the listing after the operation.
    /// </param>
    /// <returns>The task that completes once the operation has finished.</returns>
    public abstract Task ExecuteAsync(string workingDirectory, IFsAccess fsAccess, IFileManager fileManager);

    /// <summary>
    /// Checks whether the operation can run against the given storage backend. Incompatible
    /// operations are filtered out when the file manager initializes.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public abstract bool CheckCompatability(IFsAccess fsAccess);
}