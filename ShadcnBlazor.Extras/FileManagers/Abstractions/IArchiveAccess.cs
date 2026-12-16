namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// Optional capability of a storage backend that can create and extract archives. When the file
/// manager's <c>FsAccess</c> implements this interface, <c>ArchiveOperation</c> and
/// <c>UnarchiveOperation</c> become available.
/// </summary>
public interface IArchiveAccess
{
    /// <summary>
    /// The archive formats supported by the backend. Used to populate the format <c>Select</c>
    /// of the archive dialog and to decide which entries can be unarchived.
    /// </summary>
    public ArchiveFormat[] ArchiveFormats { get; }

    /// <summary>
    /// Creates an archive from the given entries.
    /// </summary>
    /// <param name="destination">The full path of the archive file to create.</param>
    /// <param name="archiveRootPath">The folder the entries are archived from.</param>
    /// <param name="archiveFormat">The format to archive with.</param>
    /// <param name="entries">The entries to include in the archive.</param>
    /// <param name="updateProgress">
    /// Callback invoked with progress messages while the archive is created.
    /// </param>
    /// <returns>The task that completes once the archive has been created.</returns>
    public Task ArchiveAsync(
        string destination,
        string archiveRootPath,
        ArchiveFormat archiveFormat,
        FsEntry[] entries,
        Func<string, Task> updateProgress
    );

    /// <summary>
    /// Extracts the archive at the given path into <c>archiveRootPath</c>.
    /// </summary>
    /// <param name="path">The full path of the archive file.</param>
    /// <param name="archiveFormat">The format of the archive.</param>
    /// <param name="archiveRootPath">The folder to extract the archive into.</param>
    /// <param name="updateProgress">
    /// Callback invoked with progress messages while the archive is extracted.
    /// </param>
    /// <returns>The task that completes once the archive has been extracted.</returns>
    public Task UnarchiveAsync(
        string path,
        ArchiveFormat archiveFormat,
        string archiveRootPath,
        Func<string, Task> updateProgress
    );
}