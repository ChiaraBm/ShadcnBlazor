using ShadcnBlazor.Dialogs;

namespace ShadcnBlazor.Extras.Dialogs;

/// <summary>
/// The model of a programmatically launched dialog, created by <c>DialogLauncher.LaunchAsync</c> and
/// returned to the caller. It carries <see cref="ComponentType"/> and <see cref="Attributes"/> used
/// to render the dialog component (a type inheriting from <c>DialogBase</c>), the rendered core
/// <c>Dialog</c>, and the dialog settings adjusted through the launch <c>onConfigure</c> callback.
/// </summary>
public class DialogModel
{
    /// <summary>
    /// The type of the dialog component rendered for this dialog, a type inheriting from
    /// <c>DialogBase</c>.
    /// </summary>
    public Type ComponentType { get; set; }

    /// <summary>
    /// The parameters applied to the dialog component when <c>DialogLauncher</c> renders it through a
    /// dynamic component. Contains the <c>Model</c> entry used by <c>DialogBase</c>, plus any entries
    /// set through the launch <c>parameters</c> callback.
    /// </summary>
    public Dictionary<string, object?> Attributes { get; set; }

    /// <summary>
    /// The core <c>Dialog</c> rendered by <c>DialogLauncher</c> for this dialog. Set once the dialog
    /// is rendered; closing it closes the dialog.
    /// </summary>
    public Dialog Dialog { get; set; }

    /// <summary>
    /// Extra classes applied to the dialog content, used to size it (e.g. <c>sm:max-w-lg</c>).
    /// </summary>
    public string ClassName { get; set; }

    /// <summary>
    /// Whether clicking the backdrop dismisses the dialog. Defaults to <c>false</c>.
    /// </summary>
    public bool CloseOnBackdropClick { get; set; }

    /// <summary>
    /// Whether the close (<c>X</c>) button is shown in the dialog. Defaults to <c>true</c>.
    /// </summary>
    public bool ShowCloseButton { get; set; } = true;
}