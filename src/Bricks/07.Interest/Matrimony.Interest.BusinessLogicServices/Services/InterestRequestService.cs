using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.Interest.Models.ValueObjects;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestRequestService(IInterestRequestRepository repository) : IInterestRequestService
{
    public async Task<InterestRequestResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = InterestRequest.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<InterestRequestResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<InterestRequestResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new InterestRequestStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == InterestRequestStatus.Active),
            entities.Count(entity => entity.Status == InterestRequestStatus.Archived));
        return statistics.MapToResponse();
    }
}
