namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

// Extensions are without the last dot
/// <summary>
/// An archive format supported by a storage backend implementing <c>IArchiveAccess</c>. The
/// <c>Identifier</c> is the stable key used by the format <c>Select</c>, <c>Name</c> is the
/// display name, and <c>Extensions</c> are the file extensions of archives in this format.
/// </summary>
public record ArchiveFormat(string Identifier, string Name, string[] Extensions);