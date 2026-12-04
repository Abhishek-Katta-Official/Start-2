using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Values;

public sealed record InterestPage(IReadOnlyList<InterestRequest> Items, int TotalCount);
