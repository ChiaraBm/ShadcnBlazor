namespace ShadcnBlazor.DataGrids;

/// <summary>
/// A request for a single page of data, passed to the loader function of a
/// <see cref="DataGrid{TGridItem}"/>. It carries the position and size of the requested page, the active
/// column filters and the current search term.
/// </summary>
/// <param name="StartIndex">The zero-based index of the first record of the requested page.</param>
/// <param name="Length">The maximum number of records requested for the page.</param>
/// <param name="Filters">The active column filters, keyed by each filterable column's <c>Identifier</c>.</param>
/// <param name="SearchTerm">The current search term, or <c>null</c> when the search box is empty or disabled.</param>
public record DataGridRequest<TGridItem>(
    int StartIndex,
    int Length,
    Dictionary<string, string> Filters,
    string? SearchTerm
);

/// <summary>
/// The result returned by the loader function of a <see cref="DataGrid{TGridItem}"/>: a page of records
/// together with the total number of records across all pages.
/// </summary>
/// <param name="Data">The records contained in the requested page.</param>
/// <param name="TotalLength">The total number of records across all pages, used by the grid to compute the available pages.</param>
public record DataGridResponse<TGridItem>(TGridItem[] Data, int TotalLength);