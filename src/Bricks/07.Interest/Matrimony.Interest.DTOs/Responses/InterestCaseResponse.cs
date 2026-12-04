namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestCaseResponse(Guid Id, string InterestNumber, Guid SenderUserId, Guid ReceiverUserId, string Status, string Source, DateTimeOffset SentOn, DateTimeOffset ExpiresOn, string? ClosureReason, string PolicyVersion);
