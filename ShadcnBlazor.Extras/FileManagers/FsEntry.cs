namespace ShadcnBlazor.Extras.FileManagers;

/// <summary>
/// A file or folder entry listed by the storage backend. <c>Name</c> is the entry name (not a
/// full path), <c>Type</c> distinguishes files from folders, <c>Size</c> is the size in bytes,
/// and <c>Permissions</c>, <c>CreatedAt</c>, and <c>UpdatedAt</c> describe access rights and
/// timestamps.
/// </summary>
public record FsEntry(string Name, FsEntryType Type, long Size, FsEntryPermissions Permissions, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

/// <summary>
/// The type of an <see cref="FsEntry"/>.
/// </summary>
public enum FsEntryType
{
    /// <summary>
    /// A regular file. Files can be opened in an open window, renamed, downloaded, and deleted.
    /// </summary>
    File = 0,
    /// <summary>
    /// A directory. Folders are navigated into and can be moved, archived, and deleted.
    /// </summary>
    Folder = 1
}

/// <summary>
/// The access rights of an <see cref="FsEntry"/>, as reported by the storage backend.
/// </summary>
public enum FsEntryPermissions
{
    /// <summary>
    /// The entry carries no permissions.
    /// </summary>
    None = 0,
    /// <summary>
    /// The entry can be read.
    /// </summary>
    Read = 1,
    /// <summary>
    /// The entry can be read and written.
    /// </summary>
    ReadWrite = 2
}