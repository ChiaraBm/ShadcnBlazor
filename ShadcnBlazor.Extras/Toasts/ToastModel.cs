namespace ShadcnBlazor.Extras.Toasts;

/// <summary>
/// Represents a launched toast: the design component to render, the parameters passed to it, and
/// whether it is currently open. Created by <c>ToastLauncher</c> and returned by every
/// <c>ToastService</c> launch method.
/// </summary>
public class ToastModel
{
    /// <summary>
    /// The toast design component rendered inside the <c>Sonner</c> element.
    /// </summary>
    public Type ComponentType { get; set; }

    /// <summary>
    /// The component parameters passed to the design, keyed by parameter name. Includes the
    /// <c>Model</c> entry that carries this instance back to the design.
    /// </summary>
    public Dictionary<string, object?> Attributes { get; set; }

    /// <summary>
    /// Whether the toast is currently displayed; set to <c>false</c> when closing so the
    /// <c>Sonner</c> element can play its exit animation before the toast is removed.
    /// </summary>
    public bool IsOpen { get; set; }
}