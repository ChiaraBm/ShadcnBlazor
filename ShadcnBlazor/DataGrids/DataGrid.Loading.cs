using Microsoft.AspNetCore.Components;

namespace ShadcnBlazor.DataGrids;

public partial class DataGrid<TGridItem>
{
    /// <summary>
    /// The async data-access function the grid invokes on initialization and on every page change, search
    /// or filter. It receives a <see cref="DataGridRequest{TGridItem}"/> (start index, page length, filters
    /// and search term) and must return a <see cref="DataGridResponse{TGridItem}"/> (the page of records
    /// plus the total record count).
    /// </summary>
    [Parameter] public Func<DataGridRequest<TGridItem>, Task<DataGridResponse<TGridItem>>> Loader { get; set; }

    /// <summary>
    /// The number of rows requested per page. Defaults to <c>25</c>.
    /// </summary>
    [Parameter] public int PageSize { get; set; } = 25;

    /// <summary>
    /// The zero-based index of the page currently displayed. Moved by <see cref="NavigateAsync"/>,
    /// <see cref="NavigateToStartAsync"/> and <see cref="NavigateToEndAsync"/>, and clamped between
    /// <c>0</c> and <see cref="MaximumPage"/>.
    /// </summary>
    public int CurrentPage { get; private set; }

    /// <summary>
    /// The zero-based index of the last available page, computed from <see cref="TotalItems"/> and
    /// <see cref="PageSize"/>. <c>0</c> when there are no records.
    /// </summary>
    public int MaximumPage { get; private set; }

    /// <summary>
    /// The zero-based index of the first record on the current page, computed as <see cref="CurrentPage"/>
    /// multiplied by <see cref="PageSize"/>.
    /// </summary>
    public int StartIndex { get; private set; }

    /// <summary>
    /// The total number of records across all pages, taken from the <c>TotalLength</c> of the most recent
    /// <see cref="DataGridResponse{TGridItem}"/> returned by <see cref="Loader"/>.
    /// </summary>
    public int TotalItems { get; private set; }

    /// <summary>
    /// <c>true</c> while <see cref="RefreshAsync"/> is awaiting the <see cref="Loader"/> function; the
    /// grid shows a spinner and disables the pagination buttons while it is set.
    /// </summary>
    public bool IsLoading { get; private set; }

    /// <summary>
    /// The records on the current page, taken from the <c>Data</c> array of the most recent
    /// <see cref="DataGridResponse{TGridItem}"/> returned by <see cref="Loader"/>.
    /// </summary>
    public TGridItem[] Items { get; private set; } = [];

    /// <summary>
    /// Loads the current page by invoking <see cref="Loader"/> with the current page index,
    /// <see cref="PageSize"/>, the active column filters and the search term, then updates
    /// <see cref="Items"/>, <see cref="TotalItems"/> and <see cref="MaximumPage"/>. Registered columns and
    /// rows are reset as part of the refresh.
    /// </summary>
    /// <param name="isSilent">When <c>true</c>, the loading state is skipped so no spinner is shown while the request is in flight.</param>
    /// <returns>A task that completes once the new page has been loaded.</returns>
    public async Task RefreshAsync(bool isSilent = false)
    {
        if (!isSilent)
        {
            IsLoading = true;
            await InvokeAsync(StateHasChanged);
        }

        var filters = Columns
            .Where(x => x.IsFilterable && !string.IsNullOrWhiteSpace(x.Filter))
            .ToDictionary(x => x.Identifier, x => x.Filter!);

        StartIndex = CurrentPage * PageSize;

        var response = await Loader.Invoke(
            new DataGridRequest<TGridItem>(CurrentPage * PageSize, PageSize, filters, SearchTerm)
        );

        Items = response.Data;
        TotalItems = response.TotalLength;

        MaximumPage = TotalItems == 0 ? 0 : (int)Math.Ceiling((double)TotalItems / PageSize) - 1;

        foreach (var column in Columns)
            await column.ResetAsync();

        foreach (var row in Rows)
            await row.ResetAsync();

        IsLoading = false;
        await InvokeAsync(StateHasChanged);
    }

    /// <summary>
    /// Moves the current page by the given difference and refreshes the grid. The resulting page is
    /// clamped between <c>0</c> and <see cref="MaximumPage"/>.
    /// </summary>
    /// <param name="diff">The number of pages to move; positive to go forward, negative to go backward.</param>
    /// <returns>A task that completes once the new page has been loaded.</returns>
    public async Task NavigateAsync(int diff)
    {
        CurrentPage += diff;

        if (CurrentPage < 0)
            CurrentPage = 0;
        else if (CurrentPage > MaximumPage)
            CurrentPage = MaximumPage;

        await RefreshAsync();
    }

    /// <summary>
    /// Navigates to the first page and refreshes the grid.
    /// </summary>
    /// <returns>A task that completes once the first page has been loaded.</returns>
    public async Task NavigateToStartAsync()
    {
        CurrentPage = 0;
        await RefreshAsync();
    }

    /// <summary>
    /// Navigates to the last page (<see cref="MaximumPage"/>) and refreshes the grid.
    /// </summary>
    /// <returns>A task that completes once the last page has been loaded.</returns>
    public async Task NavigateToEndAsync()
    {
        CurrentPage = MaximumPage;
        await RefreshAsync();
    }
}