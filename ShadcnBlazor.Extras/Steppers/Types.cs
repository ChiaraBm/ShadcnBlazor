namespace ShadcnBlazor.Extras.Steppers;

/// <summary>
/// State of a single step within a <c>Stepper</c>, reported through the indicator, separator,
/// and item elements.
/// </summary>
public enum StepperState
{
    /// <summary>
    /// The step is neither active nor completed.
    /// </summary>
    Inactive = 0,

    /// <summary>
    /// The step is the currently active one.
    /// </summary>
    Active = 1,

    /// <summary>
    /// The step has been completed.
    /// </summary>
    Completed = 2
}

/// <summary>
/// Layout direction of a <c>Stepper</c>.
/// </summary>
public enum StepperOrientation
{
    /// <summary>
    /// Steps are laid out in a horizontal row.
    /// </summary>
    Horizontal = 0,

    /// <summary>
    /// Steps are laid out in a vertical column.
    /// </summary>
    Vertical = 1
}

/// <summary>
/// String conversion helpers for the stepper enum types, used to build <c>data-*</c> attributes.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Converts the state to its lowercase string form for use in <c>data-state</c> attributes.
    /// </summary>
    /// <param name="state">The state to convert.</param>
    /// <returns>The lowercase string representation of the state.</returns>
    public static string ToDataString(this StepperState state)
        => state.ToString().ToLowerInvariant();

    /// <summary>
    /// Converts the orientation to its lowercase string form for use in <c>data-orientation</c>
    /// and <c>aria-orientation</c> attributes.
    /// </summary>
    /// <param name="orientation">The orientation to convert.</param>
    /// <returns>The lowercase string representation of the orientation.</returns>
    public static string ToDataString(this StepperOrientation orientation)
        => orientation.ToString().ToLowerInvariant();
}