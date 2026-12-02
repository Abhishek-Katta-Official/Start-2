namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberDeletionRequestResponse(Guid Id, Guid MemberId, Guid RequestedByUserId, string RequestType, string ReasonCode, string? Remarks, string Status, DateTimeOffset RequestedOn, DateTimeOffset? ReviewedOn, Guid? ReviewedByUserId, string? ReviewRemarks, DateTimeOffset? CompletedOn);
