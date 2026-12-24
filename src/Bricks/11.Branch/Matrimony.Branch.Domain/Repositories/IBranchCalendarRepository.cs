using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.Domain.Repositories;

public interface IBranchCalendarRepository
{
    Task<IReadOnlyList<BranchOpeningPeriod>> ListPeriodsAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<BranchClosedDate>> ListClosedDatesAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken);

    Task ReplaceAsync(Guid branchId, OpeningCalendar calendar, CancellationToken cancellationToken);
}
