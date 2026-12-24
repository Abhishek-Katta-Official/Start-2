using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Values;
using Matrimony.Branch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Repositories;

public sealed class BranchCalendarRepository(BranchDbContext context) : IBranchCalendarRepository
{
    public async Task<IReadOnlyList<BranchOpeningPeriod>> ListPeriodsAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        await context.BranchOpeningPeriods.AsNoTracking().Where(period => branchIds.Contains(period.BranchId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BranchClosedDate>> ListClosedDatesAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        await context.BranchClosedDates.AsNoTracking().Where(closed => branchIds.Contains(closed.BranchId)).OrderBy(closed => closed.Date).ToListAsync(cancellationToken);

    public async Task ReplaceAsync(Guid branchId, OpeningCalendar calendar, CancellationToken cancellationToken)
    {
        context.BranchOpeningPeriods.RemoveRange(await context.BranchOpeningPeriods.Where(period => period.BranchId == branchId).ToListAsync(cancellationToken));
        context.BranchClosedDates.RemoveRange(await context.BranchClosedDates.Where(closed => closed.BranchId == branchId).ToListAsync(cancellationToken));
        context.BranchOpeningPeriods.AddRange(calendar.Periods.Select(period => BranchOpeningPeriod.Create(branchId, period)));
        context.BranchClosedDates.AddRange(calendar.ClosedDates.Select(closed => BranchClosedDate.Create(branchId, closed)));
    }
}
