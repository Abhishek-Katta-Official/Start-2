using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileMatchSource(IMemberProfileRepository repository, TimeProvider timeProvider) : IMatchProfileSource
{
    public async Task<MatchProfileSnapshot?> FindPublishedAsync(Guid userId, CancellationToken cancellationToken) =>
        await repository.FindByOwnerAsync(userId, cancellationToken) is { Status: MemberProfileStatus.Published } profile
            ? profile.MapToMatchSnapshot(Today())
            : null;

    public async Task<IReadOnlyList<MatchProfileSnapshot>> ListPublishedAsync(CancellationToken cancellationToken) =>
        (await repository.ListByStatusAsync(MemberProfileStatus.Published, cancellationToken)).Select(profile => profile.MapToMatchSnapshot(Today())).ToList();

    public async Task<IReadOnlyList<MatchProfileSnapshot>> ListPublishedAmongAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) =>
        (await repository.ListByOwnersAsync(userIds, cancellationToken)).Where(profile => profile.Status == MemberProfileStatus.Published).Select(profile => profile.MapToMatchSnapshot(Today())).ToList();

    private DateOnly Today() => timeProvider.GetUtcNow().ToDateOnly();
}
