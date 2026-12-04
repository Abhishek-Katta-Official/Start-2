using Matrimony.Preferences.Domain.Criteria;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceSettingsMapper
{
    public static PreferenceSettings MapToSettings(this PreferenceSettingsRequest request, PartnerPreference current) =>
        PreferenceSettingsRules.EnsureValid(new PreferenceSettings(
            request.Name.TrimToNull() ?? current.Name,
            request.Description.TrimToNull(),
            EnumReader.ReadOptional<PreferenceVisibility>(request.Visibility, "Visibility") ?? current.Visibility,
            request.EffectiveFrom,
            request.EffectiveTo));

    public static PartnerCriteria MapToFlat(this PartnerPreferenceRequest request) =>
        new(request.MinAge, request.MaxAge, request.MinHeightCm, request.MaxHeightCm,
            [.. request.Religions ?? []], [.. request.MotherTongues ?? []], [.. request.Cities ?? []], [.. request.Educations ?? []], [.. request.MaritalStatuses ?? []],
            [.. request.MustHaves ?? MustHaveCriteria.Defaults]);
}
