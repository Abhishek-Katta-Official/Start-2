namespace Matrimony.PrivacySafety.DTOs.Requests;

public sealed record TakeModerationActionRequest(string Action, string ResolutionCode, int? DurationDays);
