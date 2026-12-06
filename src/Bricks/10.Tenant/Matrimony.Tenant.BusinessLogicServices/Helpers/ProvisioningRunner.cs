using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class ProvisioningRunner(ProvisioningStepExecutor executor, TenantChangeCommitter committer, TimeProvider timeProvider)
{
    public const string StepFailedCode = "provisioning.step_failed";

    public async Task RunAsync(BureauTenant tenant, TenantProvisioningJob job, Guid? actorUserId, CancellationToken cancellationToken)
    {
        job.Resume();
        while (job.Status == ProvisioningJobStatus.Running)
        {
            await RunStepAsync(tenant, job, actorUserId, cancellationToken);
        }
    }

    private async Task RunStepAsync(BureauTenant tenant, TenantProvisioningJob job, Guid? actorUserId, CancellationToken cancellationToken)
    {
        var errorCode = await TryRunStepAsync(tenant, job, actorUserId, cancellationToken);
        if (errorCode is null) job.CompleteStep(timeProvider.GetUtcNow()); else job.Fail(errorCode);
        await committer.CommitAsync(cancellationToken);
    }

    private async Task<string?> TryRunStepAsync(BureauTenant tenant, TenantProvisioningJob job, Guid? actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            await executor.RunAsync(tenant, job, actorUserId, cancellationToken);
            return null;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return (exception as BusinessRuleException)?.Code ?? StepFailedCode;
        }
    }
}
