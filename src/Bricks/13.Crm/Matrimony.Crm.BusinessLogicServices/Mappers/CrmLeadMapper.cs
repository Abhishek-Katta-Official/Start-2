using Matrimony.Crm.Domain.Entities;
using Matrimony.Crm.DTOs.Responses;
using Matrimony.Crm.Models.ValueObjects;

namespace Matrimony.Crm.BusinessLogicServices.Mappers;

public static class CrmLeadMapper
{
    public static CrmLeadResponse MapToResponse(this CrmLead entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static CrmLeadStatisticsResponse MapToResponse(this CrmLeadStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
