using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.DTOs.Responses;
using Matrimony.Tenant.Models.ValueObjects;

namespace Matrimony.Tenant.BusinessLogicServices.Mappers;

public static class BureauTenantMapper
{
    public static BureauTenantResponse MapToResponse(this BureauTenant entity) =>
        new(entity.Id, entity.Name, entity.Code, entity.City, entity.Status.ToString(), entity.CreatedOn);

    public static BureauTenantStatisticsResponse MapToResponse(this BureauTenantStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
