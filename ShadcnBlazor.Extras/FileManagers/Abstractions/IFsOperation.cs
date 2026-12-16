using Microsoft.AspNetCore.Components;

namespace ShadcnBlazor.Extras.FileManagers.Abstractions;

/// <summary>
/// The common contract of file manager operations, implemented by the single, multi, and toolbar
/// operation base classes. Operations are registered through <c>FileManagerOptions</c>.
/// </summary>
public interface IFsOperation
{
    /// <summary>
    /// The content (icon and label) rendered for the operation in menus and toolbar buttons.
    /// </summary>
    public RenderFragment Content { get; }

    /// <summary>
    /// The sort order of the operation among the other operations of its kind. Operations are
    /// sorted in ascending <c>Order</c> before being rendered.
    /// </summary>
    public int Order { get; }

    /// <summary>
    /// Checks whether the operation can run against the given storage backend. Operations that
    /// report incompatibility are filtered out when the file manager initializes.
    /// </summary>
    /// <param name="fsAccess">The storage backend to check.</param>
    /// <returns><c>true</c> when the operation is compatible; otherwise <c>false</c>.</returns>
    public bool CheckCompatability(IFsAccess fsAccess);
}