using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.PrivacySafety.Models.ValueObjects;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class AbuseReportMapper
{
    public static AbuseReportResponse MapToResponse(this AbuseReport entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static AbuseReportStatisticsResponse MapToResponse(this AbuseReportStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
