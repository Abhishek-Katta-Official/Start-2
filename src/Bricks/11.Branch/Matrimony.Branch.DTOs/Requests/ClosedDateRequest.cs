namespace Matrimony.Branch.DTOs.Requests;

public sealed record ClosedDateRequest(DateOnly Date, string? Reason);
