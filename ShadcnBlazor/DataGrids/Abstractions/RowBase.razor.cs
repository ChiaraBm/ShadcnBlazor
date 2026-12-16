using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace ShadcnBlazor.DataGrids.Abstractions;

public abstract partial class RowBase<TGridItem>
{
    /// <summary>
    /// The <see cref="DataGrid{TGridItem}"/> this row belongs to, supplied through cascading. The row
    /// registers itself with the grid when it initializes.
    /// </summary>
    [CascadingParameter] public DataGrid<TGridItem> Grid { get; set; }
    
    /// <summary>
    /// Renders the custom row into the table body. Implemented by derived rows.
    /// </summary>
    /// <param name="__builder">The render tree builder receiving the row.</param>
    public abstract void RenderRow(RenderTreeBuilder __builder);

    protected override void OnInitialized()
    {
        Grid.RegisterRow(this);
    }
    
    /// <summary>
    /// Resets the row's per-page state. Invoked by the grid's refresh after each load; the default
    /// implementation does nothing.
    /// </summary>
    /// <returns>A task that completes once the row has been reset.</returns>
    public virtual Task ResetAsync() => Task.CompletedTask;
}