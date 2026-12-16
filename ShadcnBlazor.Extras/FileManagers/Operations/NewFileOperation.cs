using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Buttons;
using ShadcnBlazor.Extras.AlertDialogs;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.Dialogs;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Toolbar operation that creates a new file in the current folder through the
/// <c>NewFileDialog</c>. Rendered as an icon-only toolbar button.
/// </summary>
public class NewFileOperation : FsToolbarOperationBase
{
    /// <summary>
    /// The file icon rendered in the toolbar button.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<FileIcon>(0);
        builder.CloseComponent();
    };

    /// <summary>
    /// The sort order of the operation among the other toolbar operations.
    /// </summary>
    public override int Order => -102;

    private readonly AlertDialogService AlertDialogService;

    /// <summary>
    /// Initializes the operation with the alert dialog service used to launch the dialog, and
    /// shrinks the toolbar button to an icon.
    /// </summary>
    /// <param name="alertDialogService">The service used to launch the <c>NewFileDialog</c>.</param>
    public NewFileOperation(AlertDialogService alertDialogService)
    {
        AlertDialogService = alertDialogService;
        
        ToolbarButtonSize = ButtonSize.Icon;
    }
    
    /// <summary>
    /// Opens the <c>NewFileDialog</c> for the current folder.
    /// </summary>
    /// <param name="workingDirectory">The folder the file is created in.</param>
    /// <param name="fsAccess">The storage backend creating the file.</param>
    /// <param name="fileManager">The owning file manager, refreshed after creation.</param>
    /// <returns>The task that completes once the dialog has been handled.</returns>
    public override async Task ExecuteAsync(string workingDirectory, IFsAccess fsAccess, IFileManager fileManager)
    {
        await AlertDialogService.LaunchCustomAsync<NewFileDialog>(parameters =>
        {
            parameters[nameof(NewFileDialog.FsAccess)] = fsAccess;
            parameters[nameof(NewFileDialog.FileManager)] = fileManager;
            parameters[nameof(NewFileDialog.WorkingDirectory)] = workingDirectory;
        });
    }

    /// <summary>
    /// Always returns <c>true</c>; any storage backend can create files.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) => true;
}