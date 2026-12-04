namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestMessageResponse(Guid Id, string MessageType, string Direction, string Text, string? ReasonCode, DateTimeOffset SentOn, bool IsWrittenOnBehalf);
