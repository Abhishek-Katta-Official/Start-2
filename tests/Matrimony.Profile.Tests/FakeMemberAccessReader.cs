using Matrimony.SharedKernel.Members;

namespace Matrimony.Profile.Tests;

public sealed class FakeMemberAccessReader(params Guid[] managedMemberUserIds) : IMemberAccessReader
{
    public int Calls { get; private set; }

    public Task<bool> CanActForAsync(Guid actorUserId, Guid memberUserId, MemberAccessArea area, CancellationToken cancellationToken)
    {
        Calls++;
        return Task.FromResult(managedMemberUserIds.Contains(memberUserId));
    }
}
