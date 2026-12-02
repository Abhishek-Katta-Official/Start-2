namespace Matrimony.SharedKernel.Members;

public interface IMemberStatusReader
{
    Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken);
}
