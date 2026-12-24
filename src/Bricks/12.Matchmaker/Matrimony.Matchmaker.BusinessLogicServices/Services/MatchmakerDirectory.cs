using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerDirectory(IMatchmakerStaffRepository staff) : IMatchmakerDirectory
{
    public async Task<Guid?> FindUserIdAsync(Guid matchmakerId, CancellationToken cancellationToken) =>
        (await staff.ListInAnyTenantAsync([matchmakerId], cancellationToken)).FirstOrDefault()?.UserId;
}
