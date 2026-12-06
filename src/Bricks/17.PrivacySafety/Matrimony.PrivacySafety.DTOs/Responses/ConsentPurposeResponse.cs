namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record ConsentPurposeResponse(string Code, string Name, string Description, string Category, bool IsRequired, int TextVersion, string? Wording, IReadOnlyList<string> AllowedChannels, int? ValidityDays);
