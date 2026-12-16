namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// Optional capability of a storage backend that can provide download URLs for files. Required
/// by <c>DownloadOperation</c> to download file entries.
/// </summary>
public interface IDownloadFileAccess
{
    /// <summary>
    /// Builds the URL the browser navigates to in order to download the file.
    /// </summary>
    /// <param name="path">The full path of the file.</param>
    /// <returns>The task that completes with the download URL.</returns>
    public Task<string> GetFileDownloadUrlAsync(string path);
}