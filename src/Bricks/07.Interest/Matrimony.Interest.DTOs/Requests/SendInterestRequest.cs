namespace Matrimony.Interest.DTOs.Requests;

public sealed record SendInterestRequest(Guid ReceiverUserId, string? Message, string? IdempotencyKey = null);
