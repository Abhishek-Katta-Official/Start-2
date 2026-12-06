using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Mappers;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.Domain.Values;
using Matrimony.Tenant.DTOs.Requests;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class TenantCreator(IBureauTenantRepository tenants, ITenantRecordRepository records, TenantStatusRecorder recorder, TimeProvider timeProvider)
{
    public async Task<(BureauTenant Tenant, TenantProvisioningJob Job)> CreateAsync(CreateTenantRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var tenant = BureauTenant.Provision(request.Code, EnumReader.Read<TenantType>(request.TenantType, "TenantType"), request.MapToDetails(), now);
        await EnsureCodeFreeAsync(tenant.Code, cancellationToken);
        var job = TenantProvisioningJob.Start(tenant.Id, ProvisioningPlan.ResolveIdempotencyKey(request.IdempotencyKey), InvitationRules.NormalizeEmail(request.OwnerEmail), ProvisioningPlan.ResolveBranchName(request.DefaultBranchName, tenant.City), now);
        Add(tenant, job, actorUserId, now);
        return (tenant, job);
    }

    public async Task<(BureauTenant Tenant, TenantProvisioningJob Job)?> FindReplayAsync(string? idempotencyKey, CancellationToken cancellationToken)
    {
        var job = string.IsNullOrWhiteSpace(idempotencyKey) ? null : await records.FindJobByIdempotencyKeyAsync(idempotencyKey.Trim(), cancellationToken);
        var tenant = job is null ? null : await tenants.FindAsync(job.TenantId, cancellationToken);
        return job is not null && tenant is not null ? (tenant, job) : null;
    }

    private async Task EnsureCodeFreeAsync(string code, CancellationToken cancellationToken)
    {
        if (await tenants.IsCodeTakenAsync(code, cancellationToken)) throw TenantErrors.CodeTaken(code);
    }

    private void Add(BureauTenant tenant, TenantProvisioningJob job, Guid actorUserId, DateTimeOffset now)
    {
        tenants.Add(tenant);
        records.Add(job);
        recorder.Record(tenant.Id, new StatusChange(null, tenant.Status, "Create"), null, actorUserId, now);
    }
}
