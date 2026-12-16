using ShadcnBlazor.Extras.AlertDialogs.Designs;

namespace ShadcnBlazor.Extras.AlertDialogs;

/// <summary>
/// Service used to launch and close modal alert dialogs from C# code. Registered as scoped by
/// <c>AddShadcnBlazorExtras()</c>; inject it, place a single <c>AlertDialogLauncher</c> in a layout
/// and call <c>ConfirmAsync</c>, <c>ConfirmDangerAsync</c>, <c>InfoAsync</c>, <c>SuccessAsync</c>,
/// <c>WarningAsync</c> or <c>ErrorAsync</c> from an event handler. Every method returns the model of
/// the opened dialog, which <see cref="CloseAsync"/> can dismiss later.
/// </summary>
public class AlertDialogService
{
    private AlertDialogLauncher Launcher;

    internal void SetLauncher(AlertDialogLauncher launcher) => Launcher = launcher;

    /// <summary>
    /// Opens a confirmation dialog (<c>ConfirmAlertDialog</c>) with a neutral confirm button and a
    /// cancel button. The dialog closes once <paramref name="onConfirm"/> completes.
    /// </summary>
    /// <param name="title">The dialog title text.</param>
    /// <param name="description">The dialog description text.</param>
    /// <param name="onConfirm">
    /// Invoked when the confirm button is clicked; the dialog closes after the task completes.
    /// </param>
    /// <returns>The model representing the opened dialog; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertDialogModel> ConfirmAsync(string title, string description, Func<Task> onConfirm)
    {
        return await Launcher.LaunchAsync<ConfirmAlertDialog>(attributes =>
        {
            attributes[nameof(ConfirmAlertDialog.Title)] = title;
            attributes[nameof(ConfirmAlertDialog.Description)] = description;
            attributes[nameof(ConfirmAlertDialog.OnConfirm)] = onConfirm;
        });
    }
    
    /// <summary>
    /// Opens a destructive confirmation dialog (<c>ConfirmDangerAlertDialog</c>), the confirm variant
    /// styled with the destructive button variant and a warning icon. The dialog closes once
    /// <paramref name="onConfirm"/> completes.
    /// </summary>
    /// <param name="title">The dialog title text.</param>
    /// <param name="description">The dialog description text.</param>
    /// <param name="onConfirm">
    /// Invoked when the destructive confirm button is clicked; the dialog closes after the task completes.
    /// </param>
    /// <returns>The model representing the opened dialog; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertDialogModel> ConfirmDangerAsync(string title, string description, Func<Task> onConfirm)
    {
        return await Launcher.LaunchAsync<ConfirmDangerAlertDialog>(attributes =>
        {
            attributes[nameof(ConfirmAlertDialog.Title)] = title;
            attributes[nameof(ConfirmAlertDialog.Description)] = description;
            attributes[nameof(ConfirmAlertDialog.OnConfirm)] = onConfirm;
        });
    }

    /// <summary>
    /// Opens an informational dialog (<c>InfoAlertDialog</c>) with a single close button.
    /// </summary>
    /// <param name="title">The dialog title text.</param>
    /// <param name="description">The dialog description text.</param>
    /// <returns>The model representing the opened dialog; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertDialogModel> InfoAsync(string title, string description)
    {
        return await Launcher.LaunchAsync<InfoAlertDialog>(attributes =>
        {
            attributes[nameof(InfoAlertDialog.Title)] = title;
            attributes[nameof(InfoAlertDialog.Description)] = description;
        });
    }
    
    /// <summary>
    /// Opens a success dialog (<c>SuccessAlertDialog</c>) with a single close button.
    /// </summary>
    /// <param name="title">The dialog title text.</param>
    /// <param name="description">The dialog description text.</param>
    /// <returns>The model representing the opened dialog; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertDialogModel> SuccessAsync(string title, string description)
    {
        return await Launcher.LaunchAsync<SuccessAlertDialog>(attributes =>
        {
            attributes[nameof(SuccessAlertDialog.Title)] = title;
            attributes[nameof(SuccessAlertDialog.Description)] = description;
        });
    }
    
    /// <summary>
    /// Opens a warning dialog (<c>WarningAlertDialog</c>) with a single close button.
    /// </summary>
    /// <param name="title">The dialog title text.</param>
    /// <param name="description">The dialog description text.</param>
    /// <returns>The model representing the opened dialog; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertDialogModel> WarningAsync(string title, string description)
    {
        return await Launcher.LaunchAsync<WarningAlertDialog>(attributes =>
        {
            attributes[nameof(WarningAlertDialog.Title)] = title;
            attributes[nameof(WarningAlertDialog.Description)] = description;
        });
    }
    
    /// <summary>
    /// Opens an error dialog (<c>ErrorAlertDialog</c>) with a single close button.
    /// </summary>
    /// <param name="title">The dialog title text.</param>
    /// <param name="description">The dialog description text.</param>
    /// <returns>The model representing the opened dialog; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertDialogModel> ErrorAsync(string title, string description)
    {
        return await Launcher.LaunchAsync<ErrorAlertDialog>(attributes =>
        {
            attributes[nameof(ErrorAlertDialog.Title)] = title;
            attributes[nameof(ErrorAlertDialog.Description)] = description;
        });
    }

    /// <summary>
    /// Closes the dialog represented by the given model.
    /// </summary>
    /// <param name="dialogModel">The dialog model returned by one of the launch methods.</param>
    /// <returns>A task that completes once the dialog has been closed.</returns>
    public Task CloseAsync(AlertDialogModel dialogModel) => Launcher.CloseAsync(dialogModel);

    /// <summary>
    /// Opens a fully custom dialog design. The design must inherit <see cref="AlertDialogBase"/>; set
    /// its parameters by adding entries to the attribute dictionary through <paramref name="callback"/>,
    /// keyed by parameter name (use <c>nameof</c>).
    /// </summary>
    /// <typeparam name="T">The custom design type, a type inheriting from <see cref="AlertDialogBase"/>.</typeparam>
    /// <param name="callback">Optional callback used to set the design's parameters.</param>
    /// <returns>The model representing the opened dialog; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public Task<AlertDialogModel> LaunchCustomAsync<T>(Action<Dictionary<string, object?>>? callback = null)
        where T : AlertDialogBase
        => Launcher.LaunchAsync<T>(callback);
}