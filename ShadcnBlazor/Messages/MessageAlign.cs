namespace ShadcnBlazor.Messages;

/// <summary>
/// Alignment of a message row within its container.
/// </summary>
public enum MessageAlign
{
    /// <summary>
    /// The row is laid out normally, with the avatar on the left. This is the default alignment.
    /// </summary>
    Start = 0,
    /// <summary>
    /// The whole row is flipped, moving the avatar to the right side.
    /// </summary>
    End = 1
}
