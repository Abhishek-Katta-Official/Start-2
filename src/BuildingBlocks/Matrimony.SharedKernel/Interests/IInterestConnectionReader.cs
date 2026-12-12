namespace Matrimony.SharedKernel.Interests;

public interface IInterestConnectionReader
{
    Task<bool> AreConnectedAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListConnectedAmongAsync(Guid memberUserId, IReadOnlyCollection<Guid> otherMemberUserIds, CancellationToken cancellationToken);
}
