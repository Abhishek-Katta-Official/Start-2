namespace Matrimony.Branch.Domain.Values;

public sealed record OpeningCalendar(IReadOnlyList<OpeningPeriod> Periods, IReadOnlyList<ClosedDate> ClosedDates);
