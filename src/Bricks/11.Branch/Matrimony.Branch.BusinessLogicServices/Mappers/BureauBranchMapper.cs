using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Models.ValueObjects;

namespace Matrimony.Branch.BusinessLogicServices.Mappers;

public static class BureauBranchMapper
{
    public static BureauBranchResponse MapToResponse(this BureauBranch entity) =>
        new(entity.Id, entity.TenantId, entity.Name, entity.City, entity.Address, entity.PhoneNumber, entity.Status.ToString(), entity.CreatedOn);

    public static BureauBranchStatisticsResponse MapToResponse(this BureauBranchStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
