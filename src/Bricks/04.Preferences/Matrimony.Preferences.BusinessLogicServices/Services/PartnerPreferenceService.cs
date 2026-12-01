using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PartnerPreferenceService(IPartnerPreferenceRepository repository) : IPartnerPreferenceService
{
    public async Task<PartnerPreferenceResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.FindByOwnerAsync(userId, cancellationToken))?.MapToResponse();

    public async Task<PartnerPreferenceResponse> SaveMineAsync(Guid userId, PartnerPreferenceRequest request, CancellationToken cancellationToken)
    {
        var preference = await repository.FindOrCreateAsync(userId, cancellationToken);
        preference.Update(request.MapToCriteria());
        await repository.SaveChangesAsync(cancellationToken);
        return preference.MapToResponse();
    }

    public async Task<IReadOnlyList<PartnerPreferenceResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).Select(preference => preference.MapToResponse()).ToList();

    public async Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToStatisticsResponse();
}
