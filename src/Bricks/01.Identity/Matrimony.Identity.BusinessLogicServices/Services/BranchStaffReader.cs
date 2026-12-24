using Matrimony.Identity.BusinessLogicServices.Mappers;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class BranchStaffReader(IAccessControlRepository access, IUserAccountRepository users, TimeProvider timeProvider) : IBranchStaffReader
{
    private const string UnknownName = "Unknown";

    public async Task<IReadOnlyList<BranchStaffMember>> ListAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken)
    {
        var holders = await access.ListBranchAccessAsync(branchIds, timeProvider.GetUtcNow(), cancellationToken);
        var names = await users.ListDisplayNamesAsync(holders.Select(holder => holder.UserId).Distinct().ToList(), cancellationToken);
        return holders.Select(holder => holder.MapToStaffMember(names.GetValueOrDefault(holder.UserId, UnknownName))).OrderBy(member => member.DisplayName).ToList();
    }
}
