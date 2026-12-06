using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class TenantProvisioningJob : AuditableEntity, ITenantScoped
{
    public const string CreateJobType = "Create";

    private TenantProvisioningJob()
    {
    }

    public Guid TenantId { get; private set; }

    public string JobType { get; private set; } = CreateJobType;

    public ProvisioningJobStatus Status { get; private set; }

    public ProvisioningStep CurrentStep { get; private set; }

    public int RetryCount { get; private set; }

    public string? LastErrorCode { get; private set; }

    public string IdempotencyKey { get; private set; } = string.Empty;

    public string OwnerEmail { get; private set; } = string.Empty;

    public string DefaultBranchName { get; private set; } = string.Empty;

    public Guid? OwnerInvitationId { get; private set; }

    public Guid? DefaultBranchId { get; private set; }

    public DateTimeOffset StartedOn { get; private set; }

    public DateTimeOffset? CompletedOn { get; private set; }

    public bool IsFinished => Status == ProvisioningJobStatus.Completed;

    public static TenantProvisioningJob Start(Guid tenantId, string idempotencyKey, string ownerEmail, string defaultBranchName, DateTimeOffset now) => new()
    {
        TenantId = tenantId,
        IdempotencyKey = idempotencyKey,
        OwnerEmail = ownerEmail.Trim().ToLowerInvariant(),
        DefaultBranchName = defaultBranchName.Trim(),
        Status = ProvisioningJobStatus.Running,
        CurrentStep = ProvisioningStep.OwnerInvitation,
        StartedOn = now
    };

    public void Resume()
    {
        RetryCount += Status == ProvisioningJobStatus.Failed ? 1 : 0;
        Status = IsFinished ? Status : ProvisioningJobStatus.Running;
    }

    public void CompleteStep(DateTimeOffset now)
    {
        CurrentStep = ProvisioningPlan.Next(CurrentStep);
        LastErrorCode = null;
        (Status, CompletedOn) = CurrentStep == ProvisioningStep.Finished ? (ProvisioningJobStatus.Completed, now) : (Status, CompletedOn);
    }

    public void Fail(string errorCode) => (Status, LastErrorCode) = (ProvisioningJobStatus.Failed, errorCode.Length > 100 ? errorCode[..100] : errorCode);

    public void RecordOwnerInvitation(Guid invitationId) => OwnerInvitationId = invitationId;

    public void RecordDefaultBranch(Guid branchId) => DefaultBranchId = branchId;
}
