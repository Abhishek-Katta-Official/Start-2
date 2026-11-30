using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.BusinessLogicServices.Mappers;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.DTOs.Responses;
using Matrimony.Verification.Models.ValueObjects;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationRequestService(IVerificationRequestRepository repository) : IVerificationRequestService
{
    public async Task<VerificationRequestResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = VerificationRequest.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<VerificationRequestResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<VerificationRequestResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<VerificationRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new VerificationRequestStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == VerificationRequestStatus.Active),
            entities.Count(entity => entity.Status == VerificationRequestStatus.Archived));
        return statistics.MapToResponse();
    }
}
