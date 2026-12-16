namespace ShadcnBlazor.Extras.Alerts;

/// <summary>
/// The alert model carrying <see cref="ComponentType"/> and <see cref="Attributes"/> for a launched
/// alert. Every launch method returns the model it created, which can later be closed through
/// <c>AlertService.CloseAsync</c>.
/// </summary>
public class AlertModel
{
    /// <summary>
    /// The type of the alert design component rendered for this alert, either one of the built-in
    /// designs (<c>InfoAlert</c>, <c>SuccessAlert</c>, <c>WarningAlert</c>, <c>ErrorAlert</c>) or a
    /// custom design inheriting from <c>AlertBase</c>.
    /// </summary>
    public Type ComponentType { get; set; }

    /// <summary>
    /// The parameters applied to the design component when <c>AlertLauncher</c> renders it. Contains
    /// the <c>Model</c> entry used by the dismiss button, plus any entries set through the launch callback.
    /// </summary>
    public Dictionary<string, object?> Attributes { get; set; }
}