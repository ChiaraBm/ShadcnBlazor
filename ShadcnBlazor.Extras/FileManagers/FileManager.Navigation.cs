using Microsoft.AspNetCore.Components;

namespace ShadcnBlazor.Extras.FileManagers;

public partial class FileManager
{
    /// <summary>
    /// The initial folder to open. When empty or <c>null</c>, the file manager starts at <c>/</c>.
    /// </summary>
    [Parameter] public string DefaultPath { get; set; }
    
    /// <summary>
    /// The folder currently displayed, initialized to <see cref="DefaultPath"/> or <c>/</c>.
    /// Changed when the user navigates through the breadcrumbs, a folder row, or the go-up link.
    /// </summary>
    public string CurrentPath { get; private set; } = "/";
    
    private FsEntry[] CurrentEntries = [];
    private bool HasLoaded;

    private async Task LoadAsync(bool silent = false)
    {
        if (!silent)
        {
            HasLoaded = false;
            await InvokeAsync(StateHasChanged);
        }

        var loadedEntries = await FsAccess.ListAsync(CurrentPath);
        
        CurrentEntries = loadedEntries
            .OrderByDescending(x => x.Type)
            .ThenBy(x => x.Name)
            .ToArray();
        
        SelectedEntries.Clear();

        HasLoaded = true;
        await InvokeAsync(StateHasChanged);
    }

    private async Task OnFileClick(FsEntry entry)
    {
        if (entry.Type == FsEntryType.File)
        {
            await OpenFileAsync(entry);
        }
        else if (entry.Type == FsEntryType.Folder)
        {
            CurrentPath = UnixPath.GetFullPath(UnixPath.Combine(CurrentPath, entry.Name));
            await LoadAsync();
        }
    }

    private async Task NavigateToAsync(string path)
    {
        CurrentPath = path;
        await LoadAsync();
    }

    private async Task GoUpAsync()
    {
        CurrentPath = UnixPath.GetFullPath(UnixPath.Combine(CurrentPath, ".."));
        await LoadAsync();
    }

    /// <summary>
    /// Reloads the entries of the folder in <see cref="CurrentPath"/> and clears the selection.
    /// </summary>
    /// <param name="silent">
    /// When <c>true</c>, the current entries remain visible (no loading state) until replaced.
    /// </param>
    /// <returns>The task that completes once the folder has been reloaded.</returns>
    public async Task RefreshAsync(bool silent = false) => await LoadAsync(silent);
}