using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberStatusHistoryRepository(MemberDbContext context) : IMemberStatusHistoryRepository
{
    public MemberStatusHistory Add(MemberStatusHistory entity) => context.MemberStatusHistory.Add(entity).Entity;

    public async Task<IReadOnlyList<MemberStatusHistory>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberStatusHistory.AsNoTracking().Where(history => history.MemberId == memberId).OrderByDescending(history => history.ChangedOn).ToListAsync(cancellationToken);
}
