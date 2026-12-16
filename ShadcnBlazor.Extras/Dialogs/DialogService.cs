namespace ShadcnBlazor.Extras.Dialogs;

/// <summary>
/// Launches dialogs programmatically. Inject this service, place a single <c>DialogLauncher</c> in a
/// component that stays alive for the whole session (e.g. a layout), and call <see cref="LaunchAsync"/>
/// with a component type inheriting from <c>DialogBase</c>; the launch is proxied to the registered
/// launcher. Registered as scoped by <c>AddShadcnBlazorExtras</c>.
/// </summary>
public class DialogService
{
    private DialogLauncher Launcher;

    /// <summary>
    /// Launches a dialog of the given component type through the registered launcher and returns the
    /// model describing it, so the caller can adjust or close it later.
    /// </summary>
    /// <typeparam name="T">The dialog component to launch, a type inheriting from <c>DialogBase</c>.</typeparam>
    /// <param name="callback">
    /// Optional callback invoked with the attribute dictionary used to configure the component, keyed
    /// by parameter name (use <c>nameof</c>).
    /// </param>
    /// <param name="onConfigure">
    /// Optional callback invoked with the model before the dialog is rendered, to adjust the content
    /// size (<c>ClassName</c>), the close button (<c>ShowCloseButton</c>) and backdrop-click
    /// dismissal (<c>CloseOnBackdropClick</c>).
    /// </param>
    /// <returns>
    /// The created <c>DialogModel</c>, which can be handed to <c>DialogLauncher.CloseAsync</c> to
    /// close the dialog from code.
    /// </returns>
    public Task<DialogModel> LaunchAsync<T>(
        Action<Dictionary<string, object?>>? callback = null,
        Action<DialogModel>? onConfigure = null
    ) where T : DialogBase
        => Launcher.LaunchAsync<T>(callback, onConfigure);

    internal void SetLauncher(DialogLauncher launcher) => Launcher = launcher;
}