using ShadcnBlazor.Extras.Alerts.Designs;

namespace ShadcnBlazor.Extras.Alerts;

/// <summary>
/// Service used to launch and close transient alerts. Registered as scoped by
/// <c>AddShadcnBlazorExtras()</c>; inject it and call <c>InfoAsync</c>, <c>SuccessAsync</c>,
/// <c>WarningAsync</c> or <c>ErrorAsync</c> to stack alerts above the single <c>AlertLauncher</c>
/// rendered in the page or layout. Alerts stay until dismissed unless a <c>hideDelay</c> is given.
/// </summary>
public class AlertService
{
    private AlertLauncher Launcher;

    internal void SetLauncher(AlertLauncher launcher) => Launcher = launcher;

    /// <summary>
    /// Launches an informational alert (<c>InfoAlert</c>) with the given title and description.
    /// </summary>
    /// <param name="title">The alert title text.</param>
    /// <param name="description">The alert body text.</param>
    /// <param name="hideDelay">
    /// Milliseconds before the alert closes itself, or <c>-1</c> to keep it open until dismissed.
    /// </param>
    /// <returns>The model representing the launched alert; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertModel> InfoAsync(string title, string description, int hideDelay = -1)
    {
        return await Launcher.LaunchAsync<InfoAlert>(attributes =>
        {
            attributes[nameof(InfoAlert.Title)] = title;
            attributes[nameof(InfoAlert.Description)] = description;
        }, hideDelay);
    }
    
    /// <summary>
    /// Launches a success alert (<c>SuccessAlert</c>) with the given title and description.
    /// </summary>
    /// <param name="title">The alert title text.</param>
    /// <param name="description">The alert body text.</param>
    /// <param name="hideDelay">
    /// Milliseconds before the alert closes itself, or <c>-1</c> to keep it open until dismissed.
    /// </param>
    /// <returns>The model representing the launched alert; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertModel> SuccessAsync(string title, string description, int hideDelay = -1)
    {
        return await Launcher.LaunchAsync<SuccessAlert>(attributes =>
        {
            attributes[nameof(SuccessAlert.Title)] = title;
            attributes[nameof(SuccessAlert.Description)] = description;
        }, hideDelay);
    }
    
    /// <summary>
    /// Launches a warning alert (<c>WarningAlert</c>) with the given title and description.
    /// </summary>
    /// <param name="title">The alert title text.</param>
    /// <param name="description">The alert body text.</param>
    /// <param name="hideDelay">
    /// Milliseconds before the alert closes itself, or <c>-1</c> to keep it open until dismissed.
    /// </param>
    /// <returns>The model representing the launched alert; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertModel> WarningAsync(string title, string description, int hideDelay = -1)
    {
        return await Launcher.LaunchAsync<WarningAlert>(attributes =>
        {
            attributes[nameof(WarningAlert.Title)] = title;
            attributes[nameof(WarningAlert.Description)] = description;
        }, hideDelay);
    }
    
    /// <summary>
    /// Launches an error alert (<c>ErrorAlert</c>) with the given title and description.
    /// </summary>
    /// <param name="title">The alert title text.</param>
    /// <param name="description">The alert body text.</param>
    /// <param name="hideDelay">
    /// Milliseconds before the alert closes itself, or <c>-1</c> to keep it open until dismissed.
    /// </param>
    /// <returns>The model representing the launched alert; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<AlertModel> ErrorAsync(string title, string description, int hideDelay = -1)
    {
        return await Launcher.LaunchAsync<ErrorAlert>(attributes =>
        {
            attributes[nameof(ErrorAlert.Title)] = title;
            attributes[nameof(ErrorAlert.Description)] = description;
        }, hideDelay);
    }
    
    /// <summary>
    /// Launches a fully custom alert design. The design must inherit <c>AlertBase</c>; set its
    /// parameters by adding entries to the attribute dictionary through <paramref name="callback"/>.
    /// </summary>
    /// <typeparam name="T">The custom design type, a type inheriting from <c>AlertBase</c>.</typeparam>
    /// <param name="callback">Optional callback used to set the design's parameters.</param>
    /// <param name="hideDelay">
    /// Milliseconds before the alert closes itself, or <c>-1</c> to keep it open until dismissed.
    /// </param>
    /// <returns>The model representing the launched alert; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public Task<AlertModel> LaunchCustomAsync<T>(Action<Dictionary<string, object?>>? callback = null, int hideDelay = -1) where T : AlertBase
        => Launcher.LaunchAsync<T>(callback, hideDelay);

    /// <summary>
    /// Removes the given alert from the stack rendered above the launcher.
    /// </summary>
    /// <param name="model">The alert model returned by one of the launch methods.</param>
    /// <returns>A task that completes once the alert has been closed.</returns>
    public Task CloseAsync(AlertModel model) => Launcher.CloseAsync(model);
}