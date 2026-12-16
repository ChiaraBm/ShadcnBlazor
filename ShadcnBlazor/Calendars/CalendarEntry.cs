namespace ShadcnBlazor.Calendars;

/// <summary>
/// A date or date range highlighted in the <see cref="Calendar"/> grid. An entry with <c>IsSingle</c>
/// set to <c>true</c> highlights the single date at <c>StartDate</c>; an entry with <c>IsSingle</c> set
/// to <c>false</c> highlights every day from <c>StartDate</c> through <c>EndDate</c>, with the start,
/// middle and end cells styled differently.
/// </summary>
/// <param name="StartDate">The first day of the highlighted range, or the single highlighted date when <c>IsSingle</c> is <c>true</c>.</param>
/// <param name="EndDate">The last day of the highlighted range.</param>
/// <param name="IsSingle">Whether the entry highlights a single date instead of a range.</param>
public record CalendarEntry(DateOnly StartDate, DateOnly EndDate, bool IsSingle);