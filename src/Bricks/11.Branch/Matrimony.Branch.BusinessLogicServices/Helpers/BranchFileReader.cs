using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class BranchFileReader(BranchCalendarReader calendars, BranchWorkReader work, IBranchStaffReader staff, IBranchHistoryRepository history, IUserDisplayNameReader names)
{
    public const int HistoryLimit = 50;

    public async Task<BranchFile> ReadAsync(BureauBranch branch, CancellationToken cancellationToken)
    {
        var entries = await history.ListLatestAsync(branch.Id, HistoryLimit, cancellationToken);
        var actors = await names.ListDisplayNamesAsync(entries.Select(entry => entry.ActorUserId).OfType<Guid>().Distinct().ToList(), cancellationToken);
        var opening = (await calendars.ReadAsync([branch], cancellationToken))[branch.Id];
        return new BranchFile(branch, opening, await work.CountAsync([branch.Id], cancellationToken), await staff.ListAsync([branch.Id], cancellationToken), entries, actors);
    }
}
