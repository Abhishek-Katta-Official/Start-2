using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public static class InterestListQueryFactory
{
    public const int DefaultPageSize = 20;

    public const int MaximumPageSize = 100;

    public const string PendingFilter = "pending";

    public static InterestListQuery Create(Guid memberUserId, string? direction, string? status, int? page, int? pageSize)
    {
        var take = Math.Clamp(pageSize ?? DefaultPageSize, 1, MaximumPageSize);
        return new(memberUserId, EnumReader.ReadOptional<InterestDirection>(direction, "Direction"), ReadStatuses(status), (Math.Max(page ?? 1, 1) - 1) * take, take);
    }

    private static IReadOnlyList<InterestRequestStatus> ReadStatuses(string? status) =>
        string.Equals(status, PendingFilter, StringComparison.OrdinalIgnoreCase)
            ? InterestLifecycle.AwaitingResponse
            : EnumReader.ReadOptional<InterestRequestStatus>(status, "Status") is { } single ? [single] : [];
}
