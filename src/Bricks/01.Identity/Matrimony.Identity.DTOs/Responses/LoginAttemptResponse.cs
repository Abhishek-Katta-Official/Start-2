namespace Matrimony.Identity.DTOs.Responses;

public sealed record LoginAttemptResponse(DateTimeOffset AttemptedOn, string Method, bool IsSuccessful, string? FailureReason, string? IpAddress);
