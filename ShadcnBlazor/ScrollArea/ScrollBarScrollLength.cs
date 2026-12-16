using System.Text.Json.Serialization;

namespace ShadcnBlazor.ScrollArea;

/// <summary>
/// The position of a scrollbar's thumb within the scroll area, reported by the
/// <c>shadcnBlazor.scrollBar.getScrollBarScrollLength</c> JavaScript interop call.
/// </summary>
public class ScrollBarScrollLength
{
    /// <summary>
    /// The thumb's horizontal offset in pixels, used to position the thumb of a horizontal scrollbar.
    /// </summary>
    [JsonPropertyName("thumbLeft")] public double ThumbLeft { get; set; }

    /// <summary>
    /// The thumb's vertical offset in pixels, used to position the thumb of a vertical scrollbar.
    /// </summary>
    [JsonPropertyName("thumbTop")] public double ThumbTop { get; set; }
}