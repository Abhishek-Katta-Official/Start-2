using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class EngagementSettingsService(IEngagementSettingsRepository repository) : IEngagementSettingsService
{
    public async Task<EngagementSettingsResponse> ReadAsync(CancellationToken cancellationToken) =>
        (await repository.ReadCurrentAsync(cancellationToken)).MapToResponse();

    public async Task<EngagementSettingsResponse> UpdateAsync(EngagementSettingsRequest request, CancellationToken cancellationToken)
    {
        var settings = await repository.FindCurrentAsync(cancellationToken) ?? repository.Add(EngagementSettings.CreateDefault());
        settings.Update(request.InterestExpiryDays, request.CoolingOffDays, request.FreeDailyInterestLimit, request.PaidDailyInterestLimit);
        await repository.SaveChangesAsync(cancellationToken);
        return settings.MapToResponse();
    }
}
