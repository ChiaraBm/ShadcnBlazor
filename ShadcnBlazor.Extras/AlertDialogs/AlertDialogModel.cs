using ShadcnBlazor.AlertDialogs;

namespace ShadcnBlazor.Extras.AlertDialogs;

/// <summary>
/// The object returned by the alert dialog launch methods. Keep a reference to it to close the
/// dialog later through <see cref="AlertDialogService.CloseAsync"/>.
/// </summary>
public class AlertDialogModel
{
    /// <summary>
    /// The parameter attributes passed to the design component.
    /// </summary>
    public Dictionary<string, object?> Attributes { get; set; }

    /// <summary>
    /// The type of the rendered design component.
    /// </summary>
    public Type ComponentType { get; set; }

    /// <summary>
    /// The underlying <c>AlertDialog</c> instance for this dialog.
    /// </summary>
    public AlertDialog Dialog { get; set; }

    /// <summary>
    /// When <c>true</c>, clicking the backdrop closes this dialog.
    /// </summary>
    public bool CloseOnBackdropClick { get; set; }
}