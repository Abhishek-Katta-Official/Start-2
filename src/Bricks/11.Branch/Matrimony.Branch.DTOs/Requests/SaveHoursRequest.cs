namespace Matrimony.Branch.DTOs.Requests;

public sealed record SaveHoursRequest(IReadOnlyList<OpeningPeriodRequest>? Periods, IReadOnlyList<ClosedDateRequest>? ClosedDates, int? ExpectedRevision);
