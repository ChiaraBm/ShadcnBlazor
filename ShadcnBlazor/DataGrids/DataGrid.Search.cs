using Microsoft.AspNetCore.Components;

namespace ShadcnBlazor.DataGrids;

public partial class DataGrid<TGridItem>
{
    /// <summary>
    /// When <c>true</c>, adds a search box to the toolbar. The term entered by the user is passed to
    /// <see cref="Loader"/> as the <c>SearchTerm</c> of every <see cref="DataGridRequest{TGridItem}"/>.
    /// </summary>
    [Parameter] public bool EnableSearch { get; set; }

    /// <summary>
    /// Only meaningful when <see cref="EnableSearch"/> is <c>true</c>. When <c>true</c>, the search term
    /// is applied with a 500 ms debounce on every input; when <c>false</c>, it is applied on submit.
    /// </summary>
    [Parameter] public bool EnableLiveSearch { get; set; } = true;

    private readonly Debouncer SearchDebouncer = new(500);
    
    private string? SearchTerm;
    
    private async Task OnSearchChangedAsync()
    {
        if (EnableLiveSearch)
            SearchDebouncer.Debounce(() => RefreshAsync());
        else
            await RefreshAsync();
    }
}