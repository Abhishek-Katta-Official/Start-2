namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestHistoryResponse(string? PreviousStatus, string NewStatus, string ChangedBy, string? Reason, DateTimeOffset ChangedOn);
