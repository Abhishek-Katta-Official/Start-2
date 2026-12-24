namespace Matrimony.SharedKernel.Directory;

public interface IUserDirectory
{
    Task<bool> ExistsAsync(Guid userId, CancellationToken cancellationToken);

    Task<bool> IsStaffAsync(Guid userId, CancellationToken cancellationToken);

    Task<bool> WasCreatedByAsync(Guid userId, Guid creatorUserId, CancellationToken cancellationToken);
}
