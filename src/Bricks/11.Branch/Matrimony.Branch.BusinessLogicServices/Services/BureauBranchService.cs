using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Models.ValueObjects;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BureauBranchService(IBureauBranchRepository repository, BranchCalendarReader calendars, ITenantStatusReader tenants) : IBureauBranchService
{
    public async Task<BureauBranchResponse?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        (await ListActiveAsync(cancellationToken)).FirstOrDefault(branch => branch.Id == id);

    public async Task<IReadOnlyList<BureauBranchResponse>> ListActiveAsync(CancellationToken cancellationToken)
    {
        var branches = await repository.ListActiveInAnyTenantAsync(cancellationToken);
        var operational = await tenants.ListOperationalTenantIdsAsync(branches.Select(branch => branch.TenantId).Distinct().ToList(), cancellationToken);
        var visible = branches.Where(branch => operational.Contains(branch.TenantId)).ToList();
        var openings = await calendars.ReadAsync(visible, cancellationToken);
        return visible.Select(branch => branch.MapToResponse(openings[branch.Id])).ToList();
    }

    public async Task<BureauBranchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var branches = await repository.ListAsync(cancellationToken);
        return new BureauBranchStatistics(branches.Count, branches.Count(branch => branch.IsActive), branches.Count(branch => branch.Status == BureauBranchStatus.Closed)).MapToResponse();
    }
}
