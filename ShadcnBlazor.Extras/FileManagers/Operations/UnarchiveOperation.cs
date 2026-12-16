using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Extras.Dialogs;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.Dialogs;
using ShadcnBlazor.Extras.Toasts;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Single operation that extracts an archive into a folder chosen in the
/// <c>LocationSelectDialog</c>. Offered only for entries whose extension matches one of the
/// archive formats reported by the backend's <c>IArchiveAccess</c> implementation.
/// </summary>
public sealed class UnarchiveOperation : FsSingleOperationBase
{
    /// <summary>
    /// Limits the operation to entries whose name ends with one of the supported archive
    /// extensions.
    /// </summary>
    public override Func<FsEntry, bool>? Filter
    {
        get
        {
            return entry => ArchiveFormats.Any(x =>
                x.Extensions.Any(extension => entry.Name.EndsWith(extension, StringComparison.OrdinalIgnoreCase)));
        }
    }

    /// <summary>
    /// The archive-restore icon and label rendered in the dropdown and context menu items.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<ArchiveArrowDownIcon>(0);
        builder.CloseComponent();
        builder.AddContent(1, Translations.FileManagers_UnarchiveOperation_Label);
    };

    /// <summary>
    /// The sort order of the operation among the other single operations.
    /// </summary>
    public override int Order => 0;

    private ArchiveFormat[] ArchiveFormats = [];

    private readonly DialogService DialogService;
    private readonly ToastService ToastService;

    /// <summary>
    /// Initializes the operation with the dialog service used to launch the location dialog and
    /// the toast service used to report progress and errors.
    /// </summary>
    /// <param name="dialogService">The service used to launch the <c>LocationSelectDialog</c>.</param>
    /// <param name="toastService">The toast service used to report progress and errors.</param>
    public UnarchiveOperation(DialogService dialogService, ToastService toastService)
    {
        DialogService = dialogService;
        ToastService = toastService;
    }

    /// <summary>
    /// Extracts the selected archive into the folder chosen in the <c>LocationSelectDialog</c>
    /// and refreshes the file manager. Does nothing when the backend does not implement
    /// <c>IArchiveAccess</c>, and raises an error toast when the archive format cannot be
    /// determined.
    /// </summary>
    /// <param name="workingDirectory">The folder the archive lives in.</param>
    /// <param name="fsEntry">The archive entry to extract.</param>
    /// <param name="fsAccess">The storage backend performing the extraction.</param>
    /// <param name="fileManager">The owning file manager, refreshed after the extraction.</param>
    /// <returns>The task that completes once the dialog has been handled.</returns>
    public override async Task ExecuteAsync(
        string workingDirectory,
        FsEntry fsEntry,
        IFsAccess fsAccess,
        IFileManager fileManager
    )
    {
        if (fsAccess is not IArchiveAccess archiveAccess)
            return;

        var format = ArchiveFormats.FirstOrDefault(x =>
            x.Extensions.Any(y => fsEntry.Name.EndsWith(y, StringComparison.OrdinalIgnoreCase)));

        if (format == null) // This should never be the case, cause our filter should not even give the option to unarchive when unsupported
        {
            await ToastService.ErrorAsync(
                Translations.FileManagers_UnarchiveOperation_ErrorTitle,
                string.Format(Translations.FileManagers_UnarchiveOperation_ErrorDescription, fsEntry.Name)
            );

            return;
        }

        await DialogService.LaunchAsync<LocationSelectDialog>(parameters =>
        {
            parameters[nameof(LocationSelectDialog.DefaultPath)] = workingDirectory;
            parameters[nameof(LocationSelectDialog.FsAccess)] = fsAccess;
            parameters[nameof(LocationSelectDialog.Title)] = Translations.FileManagers_UnarchiveOperation_Title;
            parameters[nameof(LocationSelectDialog.Description)] = Translations.FileManagers_UnarchiveOperation_Description;
            parameters[nameof(LocationSelectDialog.OnSubmit)] = async (string selectedPath) =>
            {
                await ToastService.ProgressAsync(
                    Translations.FileManagers_UnarchiveOperation_ProgressTitle,
                    Translations.FileManagers_UnarchiveOperation_ProgressDescription,
                    async toast =>
                    {
                        await archiveAccess.UnarchiveAsync(
                            UnixPath.Combine(workingDirectory, fsEntry.Name),
                            format,
                            selectedPath,
                            message => toast.UpdateAsync(string.Format(Translations.FileManagers_UnarchiveOperation_ProgressUpdate, fsEntry.Name), message)
                        );

                        await fileManager.RefreshAsync();
                    }
                );
            };
        });
    }

    /// <summary>
    /// Returns <c>true</c> when the storage backend implements <c>IArchiveAccess</c>, capturing
    /// its archive formats for the filter.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess)
    {
        if (fsAccess is not IArchiveAccess archiveAccess)
            return false;

        ArchiveFormats = archiveAccess.ArchiveFormats;
        return true;
    }
}