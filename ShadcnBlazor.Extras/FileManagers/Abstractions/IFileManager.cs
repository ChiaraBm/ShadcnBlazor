namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// The contract a running <c>FileManager</c> exposes to operations and dialogs, allowing them to
/// read the configuration, refresh the file listing, or close an open window.
/// </summary>
public interface IFileManager
{
    /// <summary>
    /// The configured <c>FileManagerOptions</c> of the file manager.
    /// </summary>
    public FileManagerOptions Options { get; }

    /// <summary>
    /// Reloads the entries of the folder currently displayed.
    /// </summary>
    /// <param name="silent">
    /// When <c>true</c>, the current entries remain visible (no loading state) until replaced.
    /// </param>
    /// <returns>The task that completes once the folder has been reloaded.</returns>
    public Task RefreshAsync(bool silent = false);

    /// <summary>
    /// Closes the open window (if any) and returns to the file table.
    /// </summary>
    /// <returns>The task that completes once the open window has been closed.</returns>
    public Task CloseOpenWindowAsync();
}