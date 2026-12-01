using Matrimony.Preferences.Domain.Criteria;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;
using Matrimony.Preferences.Models.ValueObjects;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PartnerPreferenceMapper
{
    public static PartnerCriteria MapToCriteria(this PartnerPreferenceRequest request) =>
        new(
            request.MinAge,
            request.MaxAge,
            request.MinHeightCm,
            request.MaxHeightCm,
            [.. request.Religions ?? []],
            [.. request.MotherTongues ?? []],
            [.. request.Cities ?? []],
            [.. request.Educations ?? []],
            [.. request.MaritalStatuses ?? []],
            [.. request.MustHaves ?? MustHaveCriteria.Defaults]);

    public static PartnerPreferenceResponse MapToResponse(this PartnerPreference entity) =>
        new(
            entity.Id,
            entity.OwnerUserId,
            entity.Criteria.MinAge,
            entity.Criteria.MaxAge,
            entity.Criteria.MinHeightCm,
            entity.Criteria.MaxHeightCm,
            entity.Criteria.Religions,
            entity.Criteria.MotherTongues,
            entity.Criteria.Cities,
            entity.Criteria.Educations,
            entity.Criteria.MaritalStatuses,
            entity.Criteria.ListMustHaves(),
            entity.UpdatedOn);

    public static PartnerPreferenceStatisticsResponse MapToStatisticsResponse(this IReadOnlyList<PartnerPreference> preferences) =>
        new(preferences.Count, preferences.Count, 0);
}
