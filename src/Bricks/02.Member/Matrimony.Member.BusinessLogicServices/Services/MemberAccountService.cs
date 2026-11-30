using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.DTOs.Responses;
using Matrimony.Member.Models.ValueObjects;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberAccountService(IMemberAccountRepository repository) : IMemberAccountService
{
    public async Task<MemberAccountResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = MemberAccount.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<MemberAccountResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<MemberAccountResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<MemberAccountStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new MemberAccountStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == MemberAccountStatus.Active),
            entities.Count(entity => entity.Status == MemberAccountStatus.Archived));
        return statistics.MapToResponse();
    }
}
