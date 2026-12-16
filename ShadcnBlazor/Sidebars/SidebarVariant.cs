namespace ShadcnBlazor.Sidebars;

/// <summary>
/// The look of the sidebar. Used by the <c>Variant</c> parameter of <see cref="Sidebar"/>.
/// </summary>
public enum SidebarVariant
{
    /// <summary>
    /// A flush sidebar docked to the edge of the viewport. This is the default.
    /// </summary>
    Sidebar = 0,
    /// <summary>
    /// Adds padding, rounded corners and a shadow to the sidebar.
    /// </summary>
    Floating = 1,
    /// <summary>
    /// A flush sidebar with a border.
    /// </summary>
    Inset = 2
}