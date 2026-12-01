using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Repositories;

public sealed class UserCredentialRepository(IdentityDbContext context) : IUserCredentialRepository
{
    public UserCredential Add(UserCredential credential) => context.UserCredentials.Add(credential).Entity;

    public Task<UserCredential?> FindByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        context.UserCredentials.FirstOrDefaultAsync(credential => credential.UserId == userId, cancellationToken);
}
