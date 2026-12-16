namespace ShadcnBlazor.ToggleGroups;

/// <summary>
/// Selection mode of a <see cref="ToggleGroup"/>: <see cref="Single"/> behaves like a radio group
/// that allows at most one pressed value, while <see cref="Multiple"/> allows any combination of
/// pressed values.
/// </summary>
public enum ToggleGroupType
{
    /// <summary>
    /// Selects at most one value. Picking an item clears the others, and tapping a pressed item
    /// turns it off.
    /// </summary>
    Single,
    /// <summary>
    /// Allows any combination of pressed values; every item toggles independently.
    /// </summary>
    Multiple
}