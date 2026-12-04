namespace Matrimony.SharedKernel.Members;

public interface IMemberStatusReader
{
    Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, string>> ListStatusesAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken);
}
