using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Buttons;
using ShadcnBlazor.ContextMenus;
using ShadcnBlazor.Dropdowns;
using ShadcnBlazor.Extras.AlertDialogs;
using ShadcnBlazor.Extras.FileManagers.Abstractions;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Multi operation that deletes the selected entries after a danger confirmation. The
/// confirmation lists up to three entry names, plus a count of the remaining ones.
/// </summary>
public class DeleteOperation : FsMultiOperationBase
{
    /// <summary>
    /// The trash icon and label rendered in the menu items and the toolbar button.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<TrashIcon>(0);
        builder.CloseComponent();

        builder.AddContent(1, Translations.FileManagers_DeleteOperation_Label);
    };

    /// <summary>
    /// The sort order of the operation among the other multi operations.
    /// </summary>
    public override int Order => 10;

    private readonly AlertDialogService AlertDialogService;

    /// <summary>
    /// Initializes the operation with the alert dialog service used to confirm the deletion, and
    /// styles every menu item and toolbar button as destructive.
    /// </summary>
    /// <param name="alertDialogService">The service used to confirm the deletion.</param>
    public DeleteOperation(AlertDialogService alertDialogService)
    {
        AlertDialogService = alertDialogService;

        DropdownItemVariant = DropdownMenuItemVariant.Destructive;
        ContextMenuItemVariant = ContextMenuItemVariant.Destructive;
        ToolbarButtonVariant = ButtonVariant.Destructive;
    }

    /// <summary>
    /// Asks for confirmation, then deletes each selected entry through <c>DeleteAsync</c> and
    /// refreshes the file manager.
    /// </summary>
    /// <param name="workingDirectory">The folder currently displayed by the file manager.</param>
    /// <param name="fsEntries">The entries to delete.</param>
    /// <param name="fsAccess">The storage backend to operate on.</param>
    /// <param name="fileManager">The owning file manager, refreshed after the deletion.</param>
    /// <returns>The task that completes once the dialog has been handled.</returns>
    public override async Task ExecuteAsync(
        string workingDirectory,
        FsEntry[] fsEntries,
        IFsAccess fsAccess,
        IFileManager fileManager
    )
    {
        var itemsList = fsEntries.Length > 3
            ? string.Join(", ", fsEntries.Take(3).Select(x => x.Name)) + string.Format(Translations.FileManagers_DeleteOperation_MoreSuffix, fsEntries.Length - 3)
            : string.Join(", ", fsEntries.Select(x => x.Name));

        await AlertDialogService.ConfirmDangerAsync(
            string.Format(Translations.FileManagers_DeleteOperation_ConfirmTitle, fsEntries.Length),
            string.Format(Translations.FileManagers_DeleteOperation_ConfirmDescription, itemsList),
            async () =>
            {
                foreach (var entry in fsEntries)
                    await fsAccess.DeleteAsync(UnixPath.Combine(workingDirectory, entry.Name));

                await fileManager.RefreshAsync();
            }
        );
    }

    /// <summary>
    /// Always returns <c>true</c>; any storage backend can delete entries.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) => true;
}