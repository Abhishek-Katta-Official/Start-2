using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.Interest.Models.ValueObjects;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestStatisticsMapper
{
    public static InterestRequestStatistics MapToStatistics(this IReadOnlyDictionary<string, int> countsByStatus, int openConnectionCount)
    {
        var open = InterestLifecycle.Open.Append(InterestRequestStatus.Accepted).Select(status => status.ToString()).ToHashSet();
        var active = countsByStatus.Where(pair => open.Contains(pair.Key)).Sum(pair => pair.Value);
        return new(countsByStatus.Values.Sum(), active, countsByStatus.Values.Sum() - active, openConnectionCount, countsByStatus);
    }

    public static InterestRequestStatisticsResponse MapToResponse(this InterestRequestStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount, statistics.OpenConnectionCount, statistics.CountsByStatus);
}
