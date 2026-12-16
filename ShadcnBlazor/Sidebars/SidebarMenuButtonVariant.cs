namespace ShadcnBlazor.Sidebars;

/// <summary>
/// The visual style of a sidebar menu button. Used by the <c>Variant</c> parameter of <see cref="SidebarMenuButton"/>.
/// </summary>
public enum SidebarMenuButtonVariant
{
    /// <summary>
    /// The default style, which only changes colors on hover. This is the default.
    /// </summary>
    Default = 0,
    /// <summary>
    /// Draws a background and border shadow around the button.
    /// </summary>
    Outline = 1
}