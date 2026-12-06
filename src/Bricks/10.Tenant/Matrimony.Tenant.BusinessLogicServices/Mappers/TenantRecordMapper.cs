using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Mappers;

public static class TenantRecordMapper
{
    public static TenantProvisioningResponse MapToResponse(this TenantProvisioningJob job) =>
        new(job.Id, job.JobType, job.Status.ToString(), job.CurrentStep.ToString(),
            ProvisioningPlan.Completed(job.CurrentStep).Select(step => step.ToString()).ToList(),
            ProvisioningPlan.Remaining(job.CurrentStep).Select(step => step.ToString()).ToList(),
            job.RetryCount, job.LastErrorCode, job.DefaultBranchId, job.OwnerInvitationId, job.StartedOn, job.CompletedOn);

    public static TenantStatusHistoryResponse MapToResponse(this TenantStatusHistory entry) =>
        new(entry.Id, entry.FromStatus?.ToString(), entry.ToStatus.ToString(), entry.Action, entry.Reason, entry.ActorUserId, entry.ChangedOn);

    public static TenantAuditEntryResponse MapToResponse(this TenantAuditEntry entry) =>
        new(entry.Id, entry.Action, entry.ActorUserId, entry.Reason, entry.ChangeSummary, entry.OccurredOn);
}
