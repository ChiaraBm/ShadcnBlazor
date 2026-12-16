using Microsoft.Extensions.DependencyInjection;
using ShadcnBlazor.Extras.FileManagers.Abstractions;

namespace ShadcnBlazor.Extras.FileManagers;

/// <summary>
/// Configuration of a <c>FileManager</c> instance, handed to the <c>OnConfigure</c> callback on
/// initialization. Register operations through the <c>Add*Operation&lt;T&gt;()</c> methods and
/// configure the write and upload size limits.
/// </summary>
public class FileManagerOptions
{
    private readonly IServiceProvider ServiceProvider;

    /// <summary>
    /// The registered open-window operations, in registration order. Sorted by <c>Order</c> and
    /// filtered by <c>CheckCompatability</c> when the file manager initializes.
    /// </summary>
    public List<FsOpenOperationBase> OpenOperations { get; } = [];

    /// <summary>
    /// The registered single-entry operations, offered in the per-row dropdown menu and the
    /// right-click context menu. Sorted by <c>Order</c> and filtered by <c>CheckCompatability</c>
    /// when the file manager initializes.
    /// </summary>
    public List<FsSingleOperationBase> SingleOperations { get; } = [];

    /// <summary>
    /// The registered multi-entry operations, offered in the toolbar while entries are selected
    /// and in the per-row dropdown and context menus. Sorted by <c>Order</c> and filtered by
    /// <c>CheckCompatability</c> when the file manager initializes.
    /// </summary>
    public List<FsMultiOperationBase> MultiOperations { get; } = [];

    /// <summary>
    /// The registered toolbar operations, rendered as toolbar buttons while no entry is selected.
    /// Sorted by <c>Order</c> and filtered by <c>CheckCompatability</c> when the file manager
    /// initializes.
    /// </summary>
    public List<FsToolbarOperationBase> ToolbarOperations { get; } = [];

    /// <summary>
    /// Maximum size in bytes of a single write or upload chunk, enforced by the upload dialog
    /// through the owning file manager's options. Uploads over the limit are split into chunks
    /// and reassembled when the backend implements <c>ICombineAccess</c>. <c>-1</c> means
    /// unlimited.
    /// </summary>
    public long WriteLimit { get; set; } = -1;

    /// <summary>
    /// Maximum size in bytes of a single uploaded file, enforced by the upload dialog; larger
    /// files are rejected with an error toast. <c>-1</c> means unlimited.
    /// </summary>
    public long UploadLimit { get; set; } = -1;

    internal FileManagerOptions(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
    }

    /// <summary>
    /// Resolves <typeparamref name="T"/> from the service provider and registers it as an
    /// open-window operation.
    /// </summary>
    /// <typeparam name="T">The operation type, a subclass of <c>FsOpenOperationBase</c>.</typeparam>
    public void AddOpenOperation<T>() where T : FsOpenOperationBase
        => OpenOperations.Add(ServiceProvider.GetRequiredService<T>());
    
    /// <summary>
    /// Resolves <typeparamref name="T"/> from the service provider and registers it as a
    /// single-entry operation.
    /// </summary>
    /// <typeparam name="T">The operation type, a subclass of <c>FsSingleOperationBase</c>.</typeparam>
    public void AddSingleOperation<T>() where T : FsSingleOperationBase
        => SingleOperations.Add(ServiceProvider.GetRequiredService<T>());
    
    /// <summary>
    /// Resolves <typeparamref name="T"/> from the service provider and registers it as a
    /// multi-entry operation.
    /// </summary>
    /// <typeparam name="T">The operation type, a subclass of <c>FsMultiOperationBase</c>.</typeparam>
    public void AddMultiOperation<T>() where T : FsMultiOperationBase
        => MultiOperations.Add(ServiceProvider.GetRequiredService<T>());
    
    /// <summary>
    /// Resolves <typeparamref name="T"/> from the service provider and registers it as a toolbar
    /// operation.
    /// </summary>
    /// <typeparam name="T">The operation type, a subclass of <c>FsToolbarOperationBase</c>.</typeparam>
    public void AddToolbarOperation<T>() where T : FsToolbarOperationBase
        => ToolbarOperations.Add(ServiceProvider.GetRequiredService<T>());
}