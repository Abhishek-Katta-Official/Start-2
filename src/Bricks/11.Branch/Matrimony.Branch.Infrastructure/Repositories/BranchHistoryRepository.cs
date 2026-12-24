using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Repositories;

public sealed class BranchHistoryRepository(BranchDbContext context) : IBranchHistoryRepository
{
    public void Add(BranchHistoryEntry entry) => context.BranchHistoryEntries.Add(entry);

    public async Task<IReadOnlyList<BranchHistoryEntry>> ListLatestAsync(Guid branchId, int take, CancellationToken cancellationToken) =>
        await context.BranchHistoryEntries.AsNoTracking().Where(entry => entry.BranchId == branchId).OrderByDescending(entry => entry.OccurredOn).Take(take).ToListAsync(cancellationToken);
}
