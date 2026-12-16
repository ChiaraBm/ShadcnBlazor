using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Extras.AlertDialogs;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.Dialogs;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Multi operation that archives the selected entries into a new archive file. Opens the
/// <c>ArchiveDialog</c>, where the user picks the format and the archive name. Requires a storage
/// backend implementing <c>IArchiveAccess</c>.
/// </summary>
public sealed class ArchiveOperation : FsMultiOperationBase
{
    /// <summary>
    /// The archive icon and label rendered in the menu item.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<ArchiveIcon>(0);
        builder.CloseComponent();
        builder.AddContent(1, Translations.FileManagers_ArchiveOperation_Label);
    };

    /// <summary>
    /// The sort order of the operation among the other multi operations.
    /// </summary>
    public override int Order => 0;

    private readonly AlertDialogService AlertDialogService;
    
    /// <summary>
    /// Initializes the operation with the alert dialog service used to launch the archive dialog.
    /// </summary>
    /// <param name="alertDialogService">The service used to launch the <c>ArchiveDialog</c>.</param>
    public ArchiveOperation(AlertDialogService alertDialogService)
    {
        AlertDialogService = alertDialogService;
    }
    
    /// <summary>
    /// Opens the <c>ArchiveDialog</c> for the selected entries. Does nothing when the storage
    /// backend does not implement <c>IArchiveAccess</c>.
    /// </summary>
    /// <param name="workingDirectory">The folder the archive is created in.</param>
    /// <param name="fsEntries">The entries to archive.</param>
    /// <param name="fsAccess">The storage backend to operate on.</param>
    /// <param name="fileManager">
    /// The owning file manager, refreshed after a successful archive.
    /// </param>
    /// <returns>The task that completes once the dialog has been handled.</returns>
    public override async Task ExecuteAsync(string workingDirectory, FsEntry[] fsEntries, IFsAccess fsAccess, IFileManager fileManager)
    {
        if(fsAccess is not IArchiveAccess archiveAccess)
            return;
        
        await AlertDialogService.LaunchCustomAsync<ArchiveDialog>(parameters =>
        {
            parameters[nameof(ArchiveDialog.FsAccess)] = archiveAccess;
            parameters[nameof(ArchiveDialog.FileManager)] = fileManager;
            parameters[nameof(ArchiveDialog.WorkingDirectory)] = workingDirectory;
            parameters[nameof(ArchiveDialog.FsEntries)] = fsEntries;
        });
    }

    /// <summary>
    /// Returns <c>true</c> only when the storage backend implements <c>IArchiveAccess</c>.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) => fsAccess is IArchiveAccess;
}