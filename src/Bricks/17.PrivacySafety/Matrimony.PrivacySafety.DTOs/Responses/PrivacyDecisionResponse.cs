namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record PrivacyDecisionResponse(string Outcome, string ReasonCode, string PolicyVersion, IReadOnlyList<string> Obligations, DateTimeOffset DecidedOn);
