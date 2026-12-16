namespace ShadcnBlazor.Accordions;

/// <summary>
/// Selects the selection behavior of an <see cref="Accordion"/>.
/// </summary>
public enum AccordionType
{
    /// <summary>
    /// Opens at most one item at a time. Opening an item closes all the others.
    /// </summary>
    Single = 0,

    /// <summary>
    /// Lets any number of items stay open at once.
    /// </summary>
    Multiple = 1
}