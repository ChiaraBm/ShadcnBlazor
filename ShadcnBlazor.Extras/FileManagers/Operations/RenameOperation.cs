using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Extras.AlertDialogs;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.Dialogs;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Single operation that renames an entry through the <c>RenameDialog</c>, implemented as a move
/// within the same folder. The form is pre-filled with the current name.
/// </summary>
public sealed class RenameOperation : FsSingleOperationBase
{
    /// <summary>
    /// Accepts every entry; any entry can be renamed.
    /// </summary>
    public override Func<FsEntry, bool>? Filter { get; } = _ => true;

    /// <summary>
    /// The pencil icon and label rendered in the dropdown and context menu items.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<PencilIcon>(0);
        builder.CloseComponent();
        
        builder.AddContent(1, Translations.FileManagers_RenameOperation_Label);
    };

    /// <summary>
    /// The sort order of the operation among the other single operations.
    /// </summary>
    public override int Order => 0;

    private readonly AlertDialogService AlertDialogService;
    
    /// <summary>
    /// Initializes the operation with the alert dialog service used to launch the rename dialog.
    /// </summary>
    /// <param name="alertDialogService">The service used to launch the <c>RenameDialog</c>.</param>
    public RenameOperation(AlertDialogService alertDialogService)
    {
        AlertDialogService = alertDialogService;
    }
    
    /// <summary>
    /// Opens the <c>RenameDialog</c> for the entry.
    /// </summary>
    /// <param name="workingDirectory">The folder the entry lives in.</param>
    /// <param name="fsEntry">The entry to rename.</param>
    /// <param name="fsAccess">The storage backend performing the rename.</param>
    /// <param name="fileManager">The owning file manager, refreshed after the rename.</param>
    /// <returns>The task that completes once the dialog has been handled.</returns>
    public override async Task ExecuteAsync(string workingDirectory, FsEntry fsEntry, IFsAccess fsAccess, IFileManager fileManager)
    {
        await AlertDialogService.LaunchCustomAsync<RenameDialog>(parameters =>
        {
            parameters[nameof(RenameDialog.FsAccess)] = fsAccess;
            parameters[nameof(RenameDialog.FsEntry)] = fsEntry;
            parameters[nameof(RenameDialog.FileManager)] = fileManager;
            parameters[nameof(RenameDialog.WorkingDirectory)] = workingDirectory;
        });
    }

    /// <summary>
    /// Always returns <c>true</c>; any storage backend can rename entries.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) => true;
}