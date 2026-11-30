using Matrimony.Reporting.Domain.Entities;
using Matrimony.Reporting.DTOs.Responses;
using Matrimony.Reporting.Models.ValueObjects;

namespace Matrimony.Reporting.BusinessLogicServices.Mappers;

public static class ReportDefinitionMapper
{
    public static ReportDefinitionResponse MapToResponse(this ReportDefinition entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static ReportDefinitionStatisticsResponse MapToResponse(this ReportDefinitionStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
