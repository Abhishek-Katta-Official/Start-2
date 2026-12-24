using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class UserDirectory(IUserAccountRepository users) : IUserDirectory
{
    public async Task<bool> ExistsAsync(Guid userId, CancellationToken cancellationToken) =>
        await users.FindAsync(userId, cancellationToken) is not null;

    public async Task<bool> IsStaffAsync(Guid userId, CancellationToken cancellationToken) =>
        await users.FindAsync(userId, cancellationToken) is { } user && user.Role != UserRole.Member;

    public async Task<bool> WasCreatedByAsync(Guid userId, Guid creatorUserId, CancellationToken cancellationToken) =>
        await users.FindAsync(userId, cancellationToken) is { } user && user.CreatedBy == creatorUserId.ToString();
}
