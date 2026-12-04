using Matrimony.Interest.Domain.Enums;

namespace Matrimony.Interest.Domain.Values;

public sealed record InterestListQuery(Guid MemberUserId, InterestDirection? Direction, IReadOnlyList<InterestRequestStatus> Statuses, int Skip, int Take);
