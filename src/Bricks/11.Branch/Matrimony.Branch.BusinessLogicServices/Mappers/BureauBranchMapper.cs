using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Models.ValueObjects;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Branch.BusinessLogicServices.Mappers;

public static class BureauBranchMapper
{
    public static BureauBranchResponse MapToResponse(this BureauBranch branch, BranchOpeningResponse opening) =>
        new(branch.Id, branch.TenantId, branch.Name, branch.City, branch.Address, branch.PhoneNumber, branch.Status.ToString(), branch.CreatedOn, branch.Email, branch.Kind.ToString(), branch.TimeZoneId, opening);

    public static BranchRecordResponse MapToRecord(this BureauBranch branch) =>
        new(branch.Id, branch.TenantId, branch.Code, branch.Name, branch.Kind.ToString(), branch.City, branch.Address, branch.PhoneNumber, branch.Email, branch.TimeZoneId, branch.Status.ToString(), branch.OpenedOn, branch.ClosedOn, branch.Revision);

    public static BranchDeskItemResponse MapToItem(this BureauBranch branch, BranchOpeningResponse opening, IReadOnlyList<BranchWorkCount> work) =>
        new(branch.Id, branch.TenantId, branch.Code, branch.Name, branch.Kind.ToString(), branch.City, branch.Status.ToString(), opening, work.MapToResponses(branch.Id));

    public static IReadOnlyList<BranchWorkResponse> MapToResponses(this IReadOnlyList<BranchWorkCount> work, Guid branchId) =>
        work.Where(count => count.BranchId == branchId).Select(count => new BranchWorkResponse(count.Code, count.Count)).ToList();

    public static BureauBranchStatisticsResponse MapToResponse(this BureauBranchStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
