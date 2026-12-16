using System.Text.Json.Serialization;

namespace ShadcnBlazor.ScrollArea;

/// <summary>
/// The measured size of a scrollbar's thumb, reported by the
/// <c>shadcnBlazor.scrollBar.getScrollBarThumbSize</c> JavaScript interop call.
/// </summary>
public class ScrollBarThumbSize
{
    /// <summary>
    /// The measured width in pixels of the thumb of a horizontal scrollbar.
    /// </summary>
    [JsonPropertyName("scrollBarHorizontalSize")] public double ScrollBarHorizontalSize { get; set; }

    /// <summary>
    /// The measured height in pixels of the thumb of a vertical scrollbar.
    /// </summary>
    [JsonPropertyName("scrollBarVerticalSize")] public double ScrollBarVerticalSize { get; set; }
}