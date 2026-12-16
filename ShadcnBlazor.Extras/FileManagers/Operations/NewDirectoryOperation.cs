using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Buttons;
using ShadcnBlazor.Extras.AlertDialogs;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.Dialogs;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Toolbar operation that creates a new directory in the current folder through the
/// <c>NewDirectoryDialog</c>. Rendered as an icon-only toolbar button.
/// </summary>
public class NewDirectoryOperation : FsToolbarOperationBase
{
    /// <summary>
    /// The folder icon rendered in the toolbar button.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<FolderIcon>(0);
        builder.CloseComponent();
    };

    /// <summary>
    /// The sort order of the operation among the other toolbar operations.
    /// </summary>
    public override int Order => -101;

    private readonly AlertDialogService AlertDialogService;

    /// <summary>
    /// Initializes the operation with the alert dialog service used to launch the dialog, and
    /// shrinks the toolbar button to an icon.
    /// </summary>
    /// <param name="alertDialogService">The service used to launch the <c>NewDirectoryDialog</c>.</param>
    public NewDirectoryOperation(AlertDialogService alertDialogService)
    {
        AlertDialogService = alertDialogService;
        
        ToolbarButtonSize = ButtonSize.Icon;
    }
    
    /// <summary>
    /// Opens the <c>NewDirectoryDialog</c> for the current folder.
    /// </summary>
    /// <param name="workingDirectory">The folder the directory is created in.</param>
    /// <param name="fsAccess">The storage backend creating the directory.</param>
    /// <param name="fileManager">The owning file manager, refreshed after creation.</param>
    /// <returns>The task that completes once the dialog has been handled.</returns>
    public override async Task ExecuteAsync(string workingDirectory, IFsAccess fsAccess, IFileManager fileManager)
    {
        await AlertDialogService.LaunchCustomAsync<NewDirectoryDialog>(parameters =>
        {
            parameters[nameof(NewDirectoryDialog.FsAccess)] = fsAccess;
            parameters[nameof(NewDirectoryDialog.FileManager)] = fileManager;
            parameters[nameof(NewDirectoryDialog.WorkingDirectory)] = workingDirectory;
        });
    }

    /// <summary>
    /// Always returns <c>true</c>; any storage backend can create directories.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) => true;
}