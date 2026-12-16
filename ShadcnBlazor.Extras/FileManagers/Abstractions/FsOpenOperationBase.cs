using Microsoft.AspNetCore.Components;

namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// Base class for operations that open an entry in a window rendered instead of the file table,
/// registered through <c>FileManagerOptions.AddOpenOperation&lt;T&gt;()</c>. When a file is
/// clicked, the first compatible open operation whose <c>Filter</c> accepts the entry is used.
/// </summary>
public abstract class FsOpenOperationBase
{
    /// <summary>
    /// Optional predicate limiting the operation to the entries it can open. When <c>null</c>,
    /// the operation is considered for any file.
    /// </summary>
    public abstract Func<FsEntry, bool>? Filter { get; }

    /// <summary>
    /// The sort order of the operation among the other open operations.
    /// </summary>
    public abstract int Order { get; }
    
    /// <summary>
    /// Checks whether the operation can run against the given storage backend. Incompatible
    /// operations are filtered out when the file manager initializes.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public abstract bool CheckCompatability(IFsAccess fsAccess);

    /// <summary>
    /// Builds the content of the open window for the given entry.
    /// </summary>
    /// <param name="workingDirectory">The folder currently displayed by the file manager.</param>
    /// <param name="fsEntry">The entry to open.</param>
    /// <param name="fsAccess">The storage backend to operate on.</param>
    /// <param name="fileManager">
    /// The owning file manager; the window calls <c>CloseOpenWindowAsync()</c> on it to return
    /// to the file table.
    /// </param>
    /// <returns>The task that completes with the render fragment displayed instead of the file table.</returns>
    public abstract Task<RenderFragment> OpenAsync(
        string workingDirectory,
        FsEntry fsEntry,
        IFsAccess fsAccess,
        IFileManager fileManager
    );
}