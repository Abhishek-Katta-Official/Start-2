namespace Matrimony.SharedKernel.Members;

public interface IMemberAccessReader
{
    Task<bool> CanActForAsync(Guid actorUserId, Guid memberUserId, MemberAccessArea area, CancellationToken cancellationToken);
}
