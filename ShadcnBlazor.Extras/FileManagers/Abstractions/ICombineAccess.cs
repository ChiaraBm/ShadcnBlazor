namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// Optional capability of a storage backend that can combine multiple files into a single one.
/// The upload dialog uses it to reassemble chunked uploads that exceed the configured write
/// limit.
/// </summary>
public interface ICombineAccess
{
    /// <summary>
    /// Combines the files at the given paths into a single file.
    /// </summary>
    /// <param name="destination">The full path of the combined file.</param>
    /// <param name="paths">The full paths of the source files to combine, in order.</param>
    /// <returns>The task that completes once the files have been combined.</returns>
    public Task CombineAsync(string destination, string[] paths);
}