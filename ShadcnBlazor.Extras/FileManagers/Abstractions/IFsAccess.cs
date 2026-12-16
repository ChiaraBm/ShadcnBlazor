namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// The storage backend contract used by the file manager for every file operation. Implement it
/// to plug any storage (file system, object storage, in-memory, ...) into <c>FileManager</c>.
/// </summary>
public interface IFsAccess
{
    /// <summary>
    /// Lists the entries of the folder at the given path.
    /// </summary>
    /// <param name="path">The full path of the folder to list.</param>
    /// <returns>The task that completes with the entries contained in the folder.</returns>
    public Task<IEnumerable<FsEntry>> ListAsync(string path);

    /// <summary>
    /// Creates an empty file at the given path.
    /// </summary>
    /// <param name="path">The full path of the file to create.</param>
    /// <returns>The task that completes once the file has been created.</returns>
    public Task CreateFileAsync(string path);

    /// <summary>
    /// Creates a directory at the given path.
    /// </summary>
    /// <param name="path">The full path of the directory to create.</param>
    /// <returns>The task that completes once the directory has been created.</returns>
    public Task CreateDirectoryAsync(string path);

    /// <summary>
    /// Opens the file at the given path for reading.
    /// </summary>
    /// <param name="path">The full path of the file to read.</param>
    /// <returns>The task that completes with a stream over the file content.</returns>
    public Task<Stream> ReadAsync(string path);

    /// <summary>
    /// Writes the stream content to the file at the given path.
    /// </summary>
    /// <param name="path">The full path of the file to write.</param>
    /// <param name="dataStream">The stream with the content to write.</param>
    /// <returns>The task that completes once the file has been written.</returns>
    public Task WriteAsync(string path, Stream dataStream);

    /// <summary>
    /// Moves (renames) the entry from the old path to the new path.
    /// </summary>
    /// <param name="oldPath">The current full path of the entry.</param>
    /// <param name="newPath">The destination full path.</param>
    /// <returns>The task that completes once the entry has been moved.</returns>
    public Task MoveAsync(string oldPath, string newPath);

    /// <summary>
    /// Deletes the file or directory at the given path.
    /// </summary>
    /// <param name="path">The full path of the entry to delete.</param>
    /// <returns>The task that completes once the entry has been deleted.</returns>
    public Task DeleteAsync(string path);
}