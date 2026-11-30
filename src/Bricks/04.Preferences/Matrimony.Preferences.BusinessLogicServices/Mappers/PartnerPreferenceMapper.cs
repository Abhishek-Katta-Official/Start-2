using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.DTOs.Responses;
using Matrimony.Preferences.Models.ValueObjects;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PartnerPreferenceMapper
{
    public static PartnerPreferenceResponse MapToResponse(this PartnerPreference entity) =>
        new(
            entity.Id,
            entity.OwnerUserId,
            entity.MinAge,
            entity.MaxAge,
            entity.MinHeightCm,
            entity.MaxHeightCm,
            entity.Religions,
            entity.MotherTongues,
            entity.Cities,
            entity.Educations,
            entity.MaritalStatuses,
            entity.UpdatedOn);

    public static PartnerPreferenceStatisticsResponse MapToResponse(this PartnerPreferenceStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
