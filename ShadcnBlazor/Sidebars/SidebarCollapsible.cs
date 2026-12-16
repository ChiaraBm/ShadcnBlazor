namespace ShadcnBlazor.Sidebars;

/// <summary>
/// How the sidebar collapses when toggled. Used by the <c>Collapsible</c> parameter of <see cref="Sidebar"/>.
/// </summary>
public enum SidebarCollapsible
{
    /// <summary>
    /// Slides off the edge of the viewport. On mobile the sidebar becomes a <c>Sheet</c>-based drawer.
    /// This is the default.
    /// </summary>
    OffCanvas = 0,
    /// <summary>
    /// Shrinks the sidebar to a narrow rail showing icons only.
    /// </summary>
    Icon = 1,
    /// <summary>
    /// A fixed, always-open bar that ignores the trigger and rail toggles.
    /// </summary>
    None = 2
}