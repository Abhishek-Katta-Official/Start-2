using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class EngagementSettingsMapper
{
    public static EngagementSettingsResponse MapToResponse(this EngagementSettings settings) =>
        new(settings.InterestExpiryDays, settings.CoolingOffDays, settings.FreeDailyInterestLimit, settings.PaidDailyInterestLimit, settings.UpdatedOn);
}
