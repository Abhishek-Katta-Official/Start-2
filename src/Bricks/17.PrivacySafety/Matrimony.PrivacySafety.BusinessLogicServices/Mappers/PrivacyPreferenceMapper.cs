using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class PrivacyPreferenceMapper
{
    public static PrivacyPreferenceResponse MapToResponse(this PrivacyPreference preference) =>
        new(
            preference.ProfileDiscoverability.ToString(),
            preference.PhotoVisibility.ToString(),
            preference.ContactVisibility.ToString(),
            preference.OnlineStatusVisibility.ToString(),
            preference.LastSeenVisibility.ToString(),
            preference.Version,
            preference.UpdatedAt);

    public static PrivacySettings MapToSettings(this UpdatePrivacyPreferencesRequest request) =>
        new(
            EnumReader.Read<ProfileDiscoverability>(request.ProfileDiscoverability, "ProfileDiscoverability"),
            EnumReader.Read<AudienceVisibility>(request.PhotoVisibility, "PhotoVisibility"),
            EnumReader.Read<AudienceVisibility>(request.ContactVisibility, "ContactVisibility"),
            EnumReader.Read<AudienceVisibility>(request.OnlineStatusVisibility, "OnlineStatusVisibility"),
            EnumReader.Read<AudienceVisibility>(request.LastSeenVisibility, "LastSeenVisibility"));
}
