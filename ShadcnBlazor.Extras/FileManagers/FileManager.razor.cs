using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.Operations;

namespace ShadcnBlazor.Extras.FileManagers;

public partial class FileManager
{
    /// <summary>
    /// The storage backend used for all file operations (<c>ListAsync</c>, <c>ReadAsync</c>,
    /// <c>WriteAsync</c>, <c>MoveAsync</c>, <c>DeleteAsync</c>, <c>CreateFileAsync</c>,
    /// <c>CreateDirectoryAsync</c>). Operations that are incompatible with the given access are
    /// filtered out automatically via <c>CheckCompatability</c>.
    /// </summary>
    [Parameter] public IFsAccess FsAccess { get; set; }

    /// <summary>
    /// Callback invoked on initialization with the freshly created <see cref="FileManagerOptions"/>.
    /// Use it to register operations (<c>AddOpenOperation&lt;T&gt;()</c>,
    /// <c>AddSingleOperation&lt;T&gt;()</c>, <c>AddMultiOperation&lt;T&gt;()</c>,
    /// <c>AddToolbarOperation&lt;T&gt;()</c>) and to set <c>WriteLimit</c> / <c>UploadLimit</c>
    /// (both default to <c>-1</c>, i.e. unlimited).
    /// </summary>
    [Parameter] public Action<FileManagerOptions>? OnConfigure { get; set; }

    /// <summary>
    /// The configured <see cref="FileManagerOptions"/>, created on initialization and populated
    /// through <see cref="OnConfigure"/>. Also exposed via <c>IFileManager.Options</c>.
    /// </summary>
    public FileManagerOptions Options { get; private set; }

    private FsOpenOperationBase[] OpenOperations;
    private FsMultiOperationBase[] MultiOperations;
    private FsSingleOperationBase[] SingleOperations;
    private FsToolbarOperationBase[] ToolbarOperations;

    protected override void OnInitialized()
    {
        if (!string.IsNullOrEmpty(DefaultPath))
            CurrentPath = DefaultPath;

        Options = new FileManagerOptions(ServiceProvider);
        OnConfigure?.Invoke(Options);

        OpenOperations = Options
            .OpenOperations
            .OrderBy(x => x.Order)
            .Where(x => x.CheckCompatability(FsAccess))
            .ToArray();
        
        MultiOperations = Options
            .MultiOperations
            .OrderBy(x => x.Order)
            .Where(x => x.CheckCompatability(FsAccess))
            .ToArray();
        
        SingleOperations = Options
            .SingleOperations
            .OrderBy(x => x.Order)
            .Where(x => x.CheckCompatability(FsAccess))
            .ToArray();
        
        ToolbarOperations = Options
            .ToolbarOperations
            .OrderBy(x => x.Order)
            .Where(x => x.CheckCompatability(FsAccess))
            .ToArray();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if(!firstRender)
            return;

        await LoadAsync();
    }

    private async Task OnDragEnterAsync()
    {
        var uploadOperation = ToolbarOperations
            .OfType<UploadOperation>()
            .FirstOrDefault();
        
        if(uploadOperation == null)
            return;

        var workingDir = new string(CurrentPath);
        await uploadOperation.ExecuteAsync(workingDir, FsAccess, this);
    }
}