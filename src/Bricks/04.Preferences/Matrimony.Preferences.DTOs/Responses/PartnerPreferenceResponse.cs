namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PartnerPreferenceResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
