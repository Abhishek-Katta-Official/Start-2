namespace Matrimony.Verification.DTOs.Requests;

public sealed record RequestVerificationRequest(string TypeCode, bool HasConsent, string? PolicyVersion);
