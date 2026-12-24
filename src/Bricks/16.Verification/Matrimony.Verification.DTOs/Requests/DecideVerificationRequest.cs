namespace Matrimony.Verification.DTOs.Requests;

public sealed record DecideVerificationRequest(string Decision, string? ReasonCode, string? Notes);
