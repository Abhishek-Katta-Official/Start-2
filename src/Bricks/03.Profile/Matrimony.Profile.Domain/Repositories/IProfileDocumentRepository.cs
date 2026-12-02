using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.Domain.Repositories;

public interface IProfileDocumentRepository
{
    ProfileDocument Add(ProfileDocument document);

    void Remove(ProfileDocument document);

    Task<ProfileDocument?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileDocument>> ListByProfileAsync(Guid profileId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileDocument>> ListPendingAsync(CancellationToken cancellationToken);
}
