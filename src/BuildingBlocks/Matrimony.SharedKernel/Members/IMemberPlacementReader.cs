namespace Matrimony.SharedKernel.Members;

public interface IMemberPlacementReader
{
    Task<MemberPlacement> ReadAsync(Guid memberUserId, CancellationToken cancellationToken);
}
