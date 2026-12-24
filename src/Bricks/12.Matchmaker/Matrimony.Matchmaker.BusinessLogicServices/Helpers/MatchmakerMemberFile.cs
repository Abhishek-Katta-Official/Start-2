using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed record MatchmakerMemberFile(
    MatchmakerMemberRecords Records,
    IReadOnlyDictionary<Guid, MatchmakerStaff> Matchmakers,
    IReadOnlyDictionary<Guid, MatchProfileSnapshot> Candidates,
    IReadOnlyDictionary<Guid, string> Names,
    DateTimeOffset ReadOn)
{
    public IReadOnlyDictionary<Guid, Guid> ProfileIds { get; init; } = new Dictionary<Guid, Guid>();

    public MatchmakerDelegation? Permission =>
        Records.LatestDelegation is { } delegation && delegation.IsEffective(ReadOn) && delegation.AssignmentId == Records.ActiveAssignment?.Id ? delegation : null;

    public Guid? FindProfileId(Guid userId) => ProfileIds.TryGetValue(userId, out var profileId) ? profileId : null;
}
