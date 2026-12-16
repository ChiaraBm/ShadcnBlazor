using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.Toasts;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Multi operation that downloads the selected entries. Files are downloaded through
/// <c>IDownloadFileAccess</c> and folders through <c>IDownloadFolderAccess</c>; entries the
/// backend cannot provide a URL for raise an error toast.
/// </summary>
public class DownloadOperation : FsMultiOperationBase
{
    private readonly NavigationManager NavigationManager;
    private readonly ToastService ToastService;
    
    /// <summary>
    /// The download icon and label rendered in the menu items and the toolbar button.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<HardDriveDownloadIcon>(0);
        builder.CloseComponent();
        builder.AddContent(1, Translations.FileManagers_DownloadOperation_Label);
    };

    /// <summary>
    /// The sort order of the operation among the other multi operations.
    /// </summary>
    public override int Order => 0;

    /// <summary>
    /// Initializes the operation with the navigation manager used to navigate to the download
    /// URL and the toast service used to report errors.
    /// </summary>
    /// <param name="navigationManager">The navigation manager used to start the download.</param>
    /// <param name="toastService">The toast service used to report errors.</param>
    public DownloadOperation(NavigationManager navigationManager, ToastService toastService)
    {
        NavigationManager = navigationManager;
        ToastService = toastService;
    }
    
    /// <summary>
    /// Downloads each of the given entries by navigating to its download URL.
    /// </summary>
    /// <param name="workingDirectory">The folder currently displayed by the file manager.</param>
    /// <param name="fsEntries">The entries to download.</param>
    /// <param name="fsAccess">The storage backend providing the download URLs.</param>
    /// <param name="fileManager">The owning file manager; unused, kept for the operation contract.</param>
    /// <returns>The task that completes once every entry has been handled.</returns>
    public override async Task ExecuteAsync(string workingDirectory, FsEntry[] fsEntries, IFsAccess fsAccess, IFileManager fileManager)
    {
        foreach (var fsEntry in fsEntries)
            await HandleDownloadAsync(workingDirectory, fsEntry, fsAccess);
    }

    private async Task HandleDownloadAsync(string workingDirectory, FsEntry fsEntry, IFsAccess fsAccess)
    {
        if (fsEntry.Type == FsEntryType.File && fsAccess is IDownloadFileAccess downloadFileAccess)
        {
            var path = UnixPath.Combine(workingDirectory, fsEntry.Name);
            var url = await downloadFileAccess.GetFileDownloadUrlAsync(path);
            
            NavigationManager.NavigateTo(url, true);
            return;
        }

        if (fsEntry.Type == FsEntryType.Folder && fsAccess is IDownloadFolderAccess downloadFolderAccess)
        {
            var path = UnixPath.Combine(workingDirectory, fsEntry.Name);
            var url = await downloadFolderAccess.GetFolderDownloadUrlAsync(path);
            
            NavigationManager.NavigateTo(url, true);
            return;
        }

        await ToastService.ErrorAsync(
            Translations.FileManagers_DownloadOperation_ErrorTitle,
            string.Format(Translations.FileManagers_DownloadOperation_ErrorDescription, fsEntry.Name)
        );
    }

    /// <summary>
    /// Returns <c>true</c> when the storage backend implements <c>IDownloadFileAccess</c> or
    /// <c>IDownloadFolderAccess</c>.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) =>
        fsAccess is IDownloadFileAccess or IDownloadFolderAccess;
}