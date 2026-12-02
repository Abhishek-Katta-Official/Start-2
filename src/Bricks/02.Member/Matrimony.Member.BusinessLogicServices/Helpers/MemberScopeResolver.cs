using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberScopeResolver(IStaffScopeReader reader)
{
    private readonly Dictionary<Guid, StaffScope> _cache = [];

    public async Task<StaffScope> ReadAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        if (actorUserId == MemberActors.System) return StaffScope.PlatformWide;
        if (_cache.TryGetValue(actorUserId, out var cached)) return cached;
        return _cache[actorUserId] = await reader.ReadAsync(actorUserId, cancellationToken);
    }
}
