using Matrimony.Search.Domain.Enums;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Search.Domain.Values;

public sealed record CandidateQuery(
    IReadOnlyList<(SearchFieldDefinition Field, SearchFilter Filter)> Filters,
    IReadOnlyList<Guid> ExcludedUserIds,
    bool IsDiscoverableOnly,
    StaffScope? Scope,
    DateOnly Today,
    SearchSort Sort,
    bool IsAudienceRestricted = false);
