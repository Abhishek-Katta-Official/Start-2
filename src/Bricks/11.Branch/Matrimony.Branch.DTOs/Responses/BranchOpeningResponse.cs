namespace Matrimony.Branch.DTOs.Responses;

public sealed record BranchOpeningResponse(bool IsOpen, DateTimeOffset? ChangesOn, IReadOnlyList<OpeningPeriodResponse> Periods, IReadOnlyList<ClosedDateResponse> ClosedDates);
