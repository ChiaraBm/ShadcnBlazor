using System.Text.Json.Serialization;

namespace ShadcnBlazor.Interop;

/// <summary>
/// The untransformed border box size of an element. Unlike <see cref="DomRect"/> this ignores
/// any CSS transform, so it stays correct while an element is playing an animation.
/// </summary>
public class DomSize
{
    [JsonPropertyName("width")] public double Width { get; set; }
    [JsonPropertyName("height")] public double Height { get; set; }
}