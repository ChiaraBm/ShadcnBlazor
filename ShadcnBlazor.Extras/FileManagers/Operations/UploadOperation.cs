using LucideBlazor;
using Microsoft.AspNetCore.Components;
using ShadcnBlazor.Buttons;
using ShadcnBlazor.Extras.Dialogs;
using ShadcnBlazor.Extras.FileManagers.Abstractions;
using ShadcnBlazor.Extras.FileManagers.Dialogs;

namespace ShadcnBlazor.Extras.FileManagers.Operations;

/// <summary>
/// Toolbar operation that uploads files into the current folder through the <c>UploadDialog</c>.
/// Also triggered when files are dropped onto the file grid. Uploads over the write limit are
/// split into chunks and reassembled when the backend implements <c>ICombineAccess</c>.
/// </summary>
public sealed class UploadOperation : FsToolbarOperationBase
{
    /// <summary>
    /// The upload icon and label rendered in the toolbar button.
    /// </summary>
    public override RenderFragment Content { get; } = builder =>
    {
        builder.OpenComponent<UploadIcon>(0);
        builder.CloseComponent();
        builder.AddContent(1, Translations.FileManagers_UploadOperation_Label);
    };

    /// <summary>
    /// The sort order of the operation among the other toolbar operations.
    /// </summary>
    public override int Order => -100;

    private readonly DialogService DialogService;

    /// <summary>
    /// Initializes the operation with the dialog service used to launch the upload dialog, and
    /// gives the toolbar button the default (filled) variant.
    /// </summary>
    /// <param name="dialogService">The service used to launch the <c>UploadDialog</c>.</param>
    public UploadOperation(DialogService dialogService)
    {
        DialogService = dialogService;

        ToolbarButtonVariant = ButtonVariant.Default;
    }

    /// <summary>
    /// Opens the <c>UploadDialog</c> for the current folder.
    /// </summary>
    /// <param name="workingDirectory">The folder files are uploaded into.</param>
    /// <param name="fsAccess">The storage backend receiving the uploads.</param>
    /// <param name="fileManager">
    /// The owning file manager, refreshed after the upload; its options enforce the write and
    /// upload limits.
    /// </param>
    /// <returns>The task that completes once the dialog has been handled.</returns>
    public override async Task ExecuteAsync(string workingDirectory, IFsAccess fsAccess, IFileManager fileManager)
    {
        await DialogService.LaunchAsync<UploadDialog>(
            parameters =>
            {
                parameters[nameof(UploadDialog.FsAccess)] = fsAccess;
                parameters[nameof(UploadDialog.FileManager)] = fileManager;
                parameters[nameof(UploadDialog.WorkingDirectory)] = workingDirectory;
            },
            onConfigure: model => { model.ClassName = "sm:max-w-2xl!"; }
        );
    }

    /// <summary>
    /// Always returns <c>true</c>; any storage backend can receive uploads.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public override bool CheckCompatability(IFsAccess fsAccess) => true;
}