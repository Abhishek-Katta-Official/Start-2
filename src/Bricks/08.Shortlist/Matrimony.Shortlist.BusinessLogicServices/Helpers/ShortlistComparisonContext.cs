using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed record ShortlistComparisonContext(
    IReadOnlyList<ShortlistEntry> Entries,
    IReadOnlyDictionary<Guid, MatchProfileSnapshot> Profiles,
    IReadOnlyDictionary<Guid, MatchScore>? Scores,
    IReadOnlySet<Guid> ConnectedCandidates,
    int MaxCandidates);
