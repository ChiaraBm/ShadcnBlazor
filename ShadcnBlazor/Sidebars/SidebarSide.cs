namespace ShadcnBlazor.Sidebars;

/// <summary>
/// Which edge of the viewport the sidebar is docked to. Used by the <c>Side</c> parameter of <see cref="Sidebar"/>.
/// </summary>
public enum SidebarSide
{
    /// <summary>
    /// Docks the sidebar to the left edge of the viewport. This is the default.
    /// </summary>
    Left = 0,
    /// <summary>
    /// Docks the sidebar to the right edge of the viewport.
    /// </summary>
    Right = 1
}