using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.OpenWindows;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Open-window operation that opens files whose extension is supported by the built-in
/// CodeMirror editor in the <c>EditorWindow</c>, rendered instead of the file table until closed.
/// </summary>
public sealed class EditorOpenOperation : FsOpenOperationBase
{
    /// <summary>
    /// Limits the operation to files whose extension is supported by the editor.
    /// </summary>
    public override Func<FsEntry, bool>? Filter { get; } =
        entry => FmHelper.CheckExtension(FmHelper.GetExtension(entry.Name));

    /// <summary>
    /// The sort order of the operation among the other open operations.
    /// </summary>
    public override int Order => 0;

    /// <summary>
    /// Always returns <c>true</c>; any storage backend can serve the file content.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) => true;

    /// <summary>
    /// Builds the <c>EditorWindow</c> render fragment for the file.
    /// </summary>
    /// <param name="workingDirectory">The folder the file lives in.</param>
    /// <param name="fsEntry">The file to open.</param>
    /// <param name="fsAccess">The storage backend reading and saving the file.</param>
    /// <param name="fileManager">
    /// The owning file manager; the window calls <c>CloseOpenWindowAsync()</c> on it to return
    /// to the file table.
    /// </param>
    /// <returns>The task that completes with the render fragment displayed instead of the file table.</returns>
    public override Task<RenderFragment> OpenAsync(
        string workingDirectory,
        FsEntry fsEntry,
        IFsAccess fsAccess,
        IFileManager fileManager
    )
    {
        return Task.FromResult<RenderFragment>(builder =>
        {
            builder.OpenComponent<EditorWindow>(0);
            builder.AddComponentParameter(1, nameof(EditorWindow.FsAccess), fsAccess);
            builder.AddComponentParameter(2, nameof(EditorWindow.FileManager), fileManager);
            builder.AddComponentParameter(3, nameof(EditorWindow.WorkingDirectory), workingDirectory);
            builder.AddComponentParameter(3, nameof(EditorWindow.FsEntry), fsEntry);
            builder.CloseComponent();
        });
    }
}