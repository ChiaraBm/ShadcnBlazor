using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ShadcnBlazor.ScrollArea;

/// <summary>
/// Bridges the scroll area components and the <c>shadcnBlazor.scrollBar.*</c> JavaScript interop
/// functions that drive the custom scrollbars.
/// </summary>
public class InteropService
{
    private readonly IJSRuntime JsRuntime;

    public InteropService(IJSRuntime jsRuntime)
    {
        JsRuntime = jsRuntime;
    }

    internal async Task<bool> IsContentOverflowingAsync(ElementReference area, ScrollBarOrientation orientation)
    {
        return await JsRuntime.InvokeAsync<bool>(
            "shadcnBlazor.scrollBar.isContentOverflowing",
            area, orientation.ToString().ToLower()
        );
    }

    internal async Task<ScrollBarThumbSize> GetScrollBarThumbSizeAsync(ElementReference track)
    {
        return await JsRuntime.InvokeAsync<ScrollBarThumbSize>(
            "shadcnBlazor.scrollBar.getScrollBarThumbSize",
            track
        );
    }

    internal async Task<ScrollBarScrollLength> GetScrollBarScrollLengthAsync(ElementReference area,
        ScrollBarOrientation orientation)
    {
        return await JsRuntime.InvokeAsync<ScrollBarScrollLength>(
            "shadcnBlazor.scrollBar.getScrollBarScrollLength",
            area, orientation.ToString().ToLower()
        );
    }

    internal async Task AttachAsync(
        ElementReference area,
        ElementReference track,
        ElementReference thumb,
        ScrollBarOrientation orientation
    )
    {
        await JsRuntime.InvokeVoidAsync(
            "shadcnBlazor.scrollBar.attachScrollBar",
            area, track, thumb,
            orientation.ToString().ToLowerInvariant()
        );
    }

    /// <summary>
    /// Can be used to manually Detach all Events from the Scrollbar Component.
    /// </summary>
    /// <param name="thumb">The Scrollbar Thumb</param>
    public async Task DetachAsync(ElementReference thumb)
    {
        await JsRuntime.InvokeVoidAsync("shadcnBlazor.scrollBar.detachScrollBar", thumb);
    }
}