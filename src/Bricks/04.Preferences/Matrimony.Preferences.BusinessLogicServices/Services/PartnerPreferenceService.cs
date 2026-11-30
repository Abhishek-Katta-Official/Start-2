using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;
using Matrimony.Preferences.Models.ValueObjects;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PartnerPreferenceService(IPartnerPreferenceRepository repository) : IPartnerPreferenceService
{
    public async Task<PartnerPreferenceResponse?> FindMineAsync(Guid userId, CancellationToken cancellationToken)
    {
        var preference = await repository.FindByOwnerAsync(userId, cancellationToken);
        return preference?.MapToResponse();
    }

    public async Task<PartnerPreferenceResponse> SaveMineAsync(Guid userId, PartnerPreferenceRequest request, CancellationToken cancellationToken)
    {
        var preference = await repository.FindByOwnerAsync(userId, cancellationToken);
        if (preference is null)
        {
            preference = PartnerPreference.Create(userId);
            repository.Add(preference);
        }

        preference.Update(
            request.MinAge,
            request.MaxAge,
            request.MinHeightCm,
            request.MaxHeightCm,
            request.Religions,
            request.MotherTongues,
            request.Cities,
            request.Educations,
            request.MaritalStatuses);

        await repository.SaveChangesAsync(cancellationToken);
        return preference.MapToResponse();
    }

    public async Task<IReadOnlyList<PartnerPreferenceResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var preferences = await repository.ListAsync(cancellationToken);
        return preferences.Select(preference => preference.MapToResponse()).ToList();
    }

    public async Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var preferences = await repository.ListAsync(cancellationToken);
        return new PartnerPreferenceStatistics(preferences.Count, preferences.Count, 0).MapToResponse();
    }
}
