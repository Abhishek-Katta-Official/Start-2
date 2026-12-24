namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationQueueItemResponse(Guid Id, string CaseNumber, Guid MemberUserId, string MemberName, string TypeCode, string Title, string ClaimValue, string Status, DateTimeOffset? SubmittedOn, Guid? ReviewerUserId, string? ReviewerName);
