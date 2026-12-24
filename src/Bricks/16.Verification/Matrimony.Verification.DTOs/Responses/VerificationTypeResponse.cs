namespace Matrimony.Verification.DTOs.Responses;

public sealed record VerificationTypeResponse(string Code, string Title, string BadgeLabel, string Purpose, string ScopeStatement, string ConsentText, IReadOnlyList<string> AcceptedEvidence, int? ValidityMonths, string PolicyVersion, bool IsEnabled, bool CanRequest);
