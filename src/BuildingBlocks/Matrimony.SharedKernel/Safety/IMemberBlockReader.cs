namespace Matrimony.SharedKernel.Safety;

public interface IMemberBlockReader
{
    Task<IReadOnlyList<Guid>> ListBlockedRelationsAsync(Guid userId, CancellationToken cancellationToken);
}
