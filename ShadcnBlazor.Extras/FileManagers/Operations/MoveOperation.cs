using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Extras.Dialogs;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.Dialogs;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Multi operation that moves the selected entries to another folder chosen in the
/// <c>LocationSelectDialog</c>. The original location is dimmed and unclickable in the dialog.
/// </summary>
public class MoveOperation : FsMultiOperationBase
{
    /// <summary>
    /// The hand icon and label rendered in the menu items and the toolbar button.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<HandIcon>(0);
        builder.CloseComponent();
        builder.AddContent(1, Translations.FileManagers_MoveOperation_Label);
    };

    /// <summary>
    /// The sort order of the operation among the other multi operations.
    /// </summary>
    public override int Order => 2;

    private readonly DialogService DialogService;
    
    /// <summary>
    /// Initializes the operation with the dialog service used to launch the location dialog.
    /// </summary>
    /// <param name="dialogService">The service used to launch the <c>LocationSelectDialog</c>.</param>
    public MoveOperation(DialogService dialogService)
    {
        DialogService = dialogService;
    }
    
    /// <summary>
    /// Opens the location dialog and, once a folder is selected, moves each entry there through
    /// <c>MoveAsync</c> and refreshes the file manager.
    /// </summary>
    /// <param name="workingDirectory">The folder the entries currently live in.</param>
    /// <param name="fsEntries">The entries to move.</param>
    /// <param name="fsAccess">The storage backend to operate on.</param>
    /// <param name="fileManager">The owning file manager, refreshed after the move.</param>
    /// <returns>The task that completes once the dialog has been handled.</returns>
    public override async Task ExecuteAsync(string workingDirectory, FsEntry[] fsEntries, IFsAccess fsAccess, IFileManager fileManager)
    {
        await DialogService.LaunchAsync<LocationSelectDialog>(parameters =>
        {
            parameters[nameof(LocationSelectDialog.DefaultPath)] = workingDirectory;
            parameters[nameof(LocationSelectDialog.FsAccess)] = fsAccess;
            parameters[nameof(LocationSelectDialog.Title)] = string.Format(Translations.FileManagers_MoveOperation_Title, fsEntries.Length);
            parameters[nameof(LocationSelectDialog.Description)] = Translations.FileManagers_MoveOperation_Description;
            parameters[nameof(LocationSelectDialog.Filter)] = (string path, FsEntry entry) =>
            {
                return !(path == workingDirectory && fsEntries.Any(x => x.Name == entry.Name));
            };
            parameters[nameof(LocationSelectDialog.OnSubmit)] = async (string selectedPath) =>
            {
                foreach (var fsEntry in fsEntries)
                {
                    await fsAccess.MoveAsync(
                        UnixPath.Combine(workingDirectory, fsEntry.Name),
                        UnixPath.Combine(selectedPath, fsEntry.Name)
                    );
                }

                await fileManager.RefreshAsync();
            };
        });
    }

    /// <summary>
    /// Always returns <c>true</c>; any storage backend can move entries.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) => true;
}