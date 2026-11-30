using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.DTOs.Responses;
using Matrimony.Admin.Models.ValueObjects;

namespace Matrimony.Admin.BusinessLogicServices.Mappers;

public static class AuditEntryMapper
{
    public static AuditEntryResponse MapToResponse(this AuditEntry entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static AuditEntryStatisticsResponse MapToResponse(this AuditEntryStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
