namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberStatusHistoryResponse(Guid Id, string? PreviousStatus, string NewStatus, string ReasonCode, string? Remarks, Guid? ChangedByUserId, DateTimeOffset ChangedOn, Guid? CorrelationId);
