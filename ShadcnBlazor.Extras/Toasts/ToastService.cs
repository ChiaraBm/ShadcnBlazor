using ShadcnBlazor.Extras.Toasts.Designs;

namespace ShadcnBlazor.Extras.Toasts;

/// <summary>
/// Service used to launch and close toast notifications. Registered as scoped by
/// <c>AddShadcnBlazorExtras()</c>; inject it and call <c>InfoAsync</c>, <c>SuccessAsync</c>,
/// <c>WarningAsync</c>, <c>ErrorAsync</c> or <c>ProgressAsync</c> to stack toasts in the
/// <c>ToastLauncher</c> rendered in the layout.
/// </summary>
public class ToastService
{
    private ToastLauncher Launcher;

    /// <summary>
    /// Launches an informational toast (<c>InfoToast</c>) with the given title and description.
    /// </summary>
    /// <param name="title">The toast title text.</param>
    /// <param name="description">The toast body text.</param>
    /// <param name="hideDelay">Milliseconds before the toast auto-closes; defaults to <c>5000</c>.</param>
    /// <returns>The model representing the launched toast; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<ToastModel> InfoAsync(string title, string description, int hideDelay = 5000)
    {
        return await Launcher.LaunchAsync<InfoToast>(attributes =>
        {
            attributes[nameof(InfoToast.Title)] = title;
            attributes[nameof(InfoToast.Description)] = description;
        }, hideDelay);
    }
    
    /// <summary>
    /// Launches a success toast (<c>SuccessToast</c>) with the given title and description.
    /// </summary>
    /// <param name="title">The toast title text.</param>
    /// <param name="description">The toast body text.</param>
    /// <param name="hideDelay">Milliseconds before the toast auto-closes; defaults to <c>5000</c>.</param>
    /// <returns>The model representing the launched toast; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<ToastModel> SuccessAsync(string title, string description, int hideDelay = 5000)
    {
        return await Launcher.LaunchAsync<SuccessToast>(attributes =>
        {
            attributes[nameof(SuccessToast.Title)] = title;
            attributes[nameof(SuccessToast.Description)] = description;
        }, hideDelay);
    }
    
    /// <summary>
    /// Launches a warning toast (<c>WarningToast</c>) with the given title and description.
    /// </summary>
    /// <param name="title">The toast title text.</param>
    /// <param name="description">The toast body text.</param>
    /// <param name="hideDelay">Milliseconds before the toast auto-closes; defaults to <c>5000</c>.</param>
    /// <returns>The model representing the launched toast; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<ToastModel> WarningAsync(string title, string description, int hideDelay = 5000)
    {
        return await Launcher.LaunchAsync<WarningToast>(attributes =>
        {
            attributes[nameof(WarningToast.Title)] = title;
            attributes[nameof(WarningToast.Description)] = description;
        }, hideDelay);
    }
    
    /// <summary>
    /// Launches an error toast (<c>ErrorToast</c>) with the given title and description.
    /// </summary>
    /// <param name="title">The toast title text.</param>
    /// <param name="description">The toast body text.</param>
    /// <param name="hideDelay">Milliseconds before the toast auto-closes; defaults to <c>5000</c>.</param>
    /// <returns>The model representing the launched toast; it can be closed later via <see cref="CloseAsync"/>.</returns>
    public async Task<ToastModel> ErrorAsync(string title, string description, int hideDelay = 5000)
    {
        return await Launcher.LaunchAsync<ErrorToast>(attributes =>
        {
            attributes[nameof(ErrorToast.Title)] = title;
            attributes[nameof(ErrorToast.Description)] = description;
        }, hideDelay);
    }

    /// <summary>
    /// Launches a progress toast (<c>ProgressToast</c>) that shows a spinner while
    /// <paramref name="callback"/> runs. The callback receives the toast instance and can change its
    /// title and description via the toast's <c>UpdateAsync</c> method; the toast closes itself once
    /// the callback completes.
    /// </summary>
    /// <param name="title">The initial toast title text.</param>
    /// <param name="description">The initial toast body text.</param>
    /// <param name="callback">Invoked with the toast instance on its first render.</param>
    /// <returns>The model representing the launched toast.</returns>
    public async Task<ToastModel> ProgressAsync(string title, string description, Func<ProgressToast, Task> callback)
    {
        return await Launcher.LaunchAsync<ProgressToast>(attributes =>
        {
            attributes[nameof(ProgressToast.Title)] = title;
            attributes[nameof(ProgressToast.Description)] = description;
            attributes[nameof(ProgressToast.Callback)] = callback;
        });
    }

    /// <summary>
    /// Launches a fully custom toast design. The design must inherit <see cref="ToastBase"/>; set its
    /// parameters by adding entries to the attribute dictionary through <paramref name="callback"/>.
    /// </summary>
    /// <typeparam name="T">The custom design type.</typeparam>
    /// <param name="callback">Optional callback used to set the design's parameters.</param>
    /// <param name="hideDelay">Milliseconds before the toast auto-closes; <c>-1</c> disables auto-close.</param>
    /// <returns>The model representing the launched toast.</returns>
    public Task<ToastModel> LaunchCustomAsync<T>(
        Action<Dictionary<string, object?>>? callback = null,
        int hideDelay = -1
    ) where T : ToastBase
    {
        return Launcher.LaunchAsync<T>(callback, hideDelay);
    }

    /// <summary>
    /// Closes the specified toast, playing its exit animation before removing it from the stack.
    /// </summary>
    /// <param name="model">The toast model returned by one of the launch methods.</param>
    /// <returns>A task that completes once the toast has been closed.</returns>
    public Task CloseAsync(ToastModel model) => Launcher.CloseAsync(model);

    internal void SetLauncher(ToastLauncher launcher) => Launcher = launcher;
}