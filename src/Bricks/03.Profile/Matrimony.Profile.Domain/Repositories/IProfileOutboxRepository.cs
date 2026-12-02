using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.Domain.Repositories;

public interface IProfileOutboxRepository
{
    ProfileOutboxMessage Add(ProfileOutboxMessage message);

    Task<IReadOnlyList<ProfileOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
