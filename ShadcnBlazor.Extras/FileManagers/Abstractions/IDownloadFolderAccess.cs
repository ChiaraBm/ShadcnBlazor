namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// Optional capability of a storage backend that can provide download URLs for folders. Required
/// by <c>DownloadOperation</c> to download folder entries.
/// </summary>
public interface IDownloadFolderAccess
{
    /// <summary>
    /// Builds the URL the browser navigates to in order to download the folder.
    /// </summary>
    /// <param name="path">The full path of the folder.</param>
    /// <returns>The task that completes with the download URL.</returns>
    public Task<string> GetFolderDownloadUrlAsync(string path);
}