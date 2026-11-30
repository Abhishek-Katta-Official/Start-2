using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.Models.ValueObjects;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class MemberProfileService(IMemberProfileRepository repository) : IMemberProfileService
{
    public async Task<MemberProfileResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = MemberProfile.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<MemberProfileResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<MemberProfileResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<MemberProfileStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new MemberProfileStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == MemberProfileStatus.Active),
            entities.Count(entity => entity.Status == MemberProfileStatus.Archived));
        return statistics.MapToResponse();
    }
}
