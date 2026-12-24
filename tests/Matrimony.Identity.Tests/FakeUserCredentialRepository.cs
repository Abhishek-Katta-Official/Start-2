using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Repositories;

namespace Matrimony.Identity.Tests;

public sealed class FakeUserCredentialRepository : IUserCredentialRepository
{
    public List<UserCredential> Stored { get; } = [];

    public UserCredential Add(UserCredential credential)
    {
        Stored.Add(credential);
        return credential;
    }

    public Task<UserCredential?> FindByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult(Stored.FirstOrDefault(credential => credential.UserId == userId));
}
