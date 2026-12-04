using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.SharedKernel.Search;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileSearchCandidateSource(IMemberProfileRepository repository) : ISearchCandidateSource
{
    public async Task<SearchCandidateSnapshot?> FindAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        (await repository.FindByOwnerAsync(ownerUserId, cancellationToken))?.MapToSearchSnapshot();

    public Task<IReadOnlyList<Guid>> ListOwnerUserIdsAsync(CancellationToken cancellationToken) =>
        repository.ListOwnerUserIdsAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListPublishedAmongAsync(IReadOnlyCollection<Guid> ownerUserIds, CancellationToken cancellationToken) =>
        ownerUserIds.Count == 0 ? [] : await repository.ListOwnersWithStatusAsync(ownerUserIds, MemberProfileStatus.Published, cancellationToken);
}
