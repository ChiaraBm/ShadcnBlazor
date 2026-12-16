using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace ShadcnBlazor.DataGrids.Abstractions;

public abstract partial class ColumnBase<TGridItem>
{
    /// <summary>
    /// The <see cref="DataGrid{TGridItem}"/> this column belongs to, supplied through cascading. The
    /// column registers itself with the grid when it initializes.
    /// </summary>
    [CascadingParameter] public DataGrid<TGridItem> Grid { get; set; }
    
    /// <summary>
    /// Sort order of the column; columns are sorted by this value before rendering.
    /// </summary>
    [Parameter] public int Order { get; set; }

    /// <summary>
    /// The key this column's filter value is stored under in the <c>Filters</c> dictionary of the
    /// <see cref="DataGridRequest{TGridItem}"/> passed to the loader.
    /// </summary>
    [Parameter] public string Identifier { get; set; }

    /// <summary>
    /// The initial visibility of the column. The user can later toggle this from the grid's
    /// <c>Columns</c> dropdown, which updates <see cref="IsVisible"/>.
    /// </summary>
    [Parameter] public bool DefaultVisible { get; set; } = true;

    /// <summary>
    /// Whether the column is currently visible. Initialized from <see cref="DefaultVisible"/> and toggled
    /// by the user through the grid's column-visibility dropdown; only visible columns are rendered.
    /// </summary>
    public bool IsVisible { get; set; }
    
    /// <summary>
    /// When <c>true</c>, the column contributes an input to the toolbar's filter popover.
    /// </summary>
    [Parameter] public bool IsFilterable { get; set; }

    /// <summary>
    /// The initial filter value for a filterable column, applied to <see cref="Filter"/> when the column
    /// initializes.
    /// </summary>
    [Parameter] public string? DefaultFilter { get; set; }

    /// <summary>
    /// The current filter value for a filterable column. Initialized from <see cref="DefaultFilter"/> and
    /// edited through the grid's filter popover; applied to the next data load.
    /// </summary>
    public string? Filter { get; set; }

    protected override void OnInitialized()
    {
        IsVisible = DefaultVisible;
        Filter = DefaultFilter;
        
        Grid.RegisterColumn(this);
    }
    
    /// <summary>
    /// Renders the column's data cell for a single row. Implemented by each derived column.
    /// </summary>
    /// <param name="__builder">The render tree builder receiving the cell.</param>
    /// <param name="item">The record rendered by the cell.</param>
    public abstract void RenderCell(RenderTreeBuilder __builder, TGridItem item);

    /// <summary>
    /// Resets the column's per-page state. Invoked by the grid's refresh after each load; the default
    /// implementation does nothing.
    /// </summary>
    /// <returns>A task that completes once the column has been reset.</returns>
    public virtual Task ResetAsync() => Task.CompletedTask;
}