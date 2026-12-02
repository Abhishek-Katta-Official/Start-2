using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberNumberSequenceRepository(MemberDbContext context) : IMemberNumberSequenceRepository
{
    public MemberNumberSequence Add(MemberNumberSequence entity) => context.MemberNumberSequences.Add(entity).Entity;

    public Task<MemberNumberSequence?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MemberNumberSequences.FirstOrDefaultAsync(sequence => sequence.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MemberNumberSequence>> ListAsync(CancellationToken cancellationToken) =>
        await context.MemberNumberSequences.OrderBy(sequence => sequence.TenantId).ThenBy(sequence => sequence.BranchId).ToListAsync(cancellationToken);

    public async Task<long> IncrementAsync(Guid sequenceId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var values = await context.Database.SqlQuery<long>($"""
            UPDATE [member].[MemberNumberSequences]
            SET [CurrentValue] = CASE WHEN [ResetPeriod] = 'Yearly' AND ([LastResetOn] IS NULL OR YEAR([LastResetOn]) < {now.Year}) THEN 1 ELSE [CurrentValue] + 1 END,
                [LastResetOn] = CASE WHEN [ResetPeriod] = 'Yearly' AND ([LastResetOn] IS NULL OR YEAR([LastResetOn]) < {now.Year}) THEN {now} ELSE [LastResetOn] END
            OUTPUT INSERTED.[CurrentValue] AS [Value]
            WHERE [Id] = {sequenceId}
            """).ToListAsync(cancellationToken);
        return values.Single();
    }
}
