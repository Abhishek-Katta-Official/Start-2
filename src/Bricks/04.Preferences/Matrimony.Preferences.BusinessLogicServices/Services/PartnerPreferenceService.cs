using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.DTOs.Responses;
using Matrimony.Preferences.Models.ValueObjects;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PartnerPreferenceService(IPartnerPreferenceRepository repository) : IPartnerPreferenceService
{
    public async Task<PartnerPreferenceResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = PartnerPreference.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<PartnerPreferenceResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<PartnerPreferenceResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<PartnerPreferenceStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new PartnerPreferenceStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == PartnerPreferenceStatus.Active),
            entities.Count(entity => entity.Status == PartnerPreferenceStatus.Archived));
        return statistics.MapToResponse();
    }
}
