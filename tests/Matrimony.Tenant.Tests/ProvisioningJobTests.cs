using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.Tests;

public sealed class ProvisioningJobTests
{
    [Fact]
    public void New_job_starts_with_the_owner_invitation()
    {
        var job = TenantProvisioningJob.Start(Guid.NewGuid(), "key", " Owner@Example.com ", " Main ", TenantTestData.Now);

        Assert.Equal(ProvisioningStep.OwnerInvitation, job.CurrentStep);
        Assert.Equal("owner@example.com", job.OwnerEmail);
    }

    [Fact]
    public void Steps_run_in_order_until_finished()
    {
        var job = TenantTestData.CompletedJob(Guid.NewGuid());

        Assert.Equal(ProvisioningStep.Finished, job.CurrentStep);
        Assert.Equal(ProvisioningJobStatus.Completed, job.Status);
        Assert.Equal(TenantTestData.Now, job.CompletedOn);
    }

    [Fact]
    public void A_failed_step_is_resumed_from_where_it_stopped()
    {
        var job = TenantTestData.FailedJobAfterFirstStep("branch.unavailable");

        job.Resume();

        Assert.Equal((ProvisioningJobStatus.Running, ProvisioningStep.InitialRoles, 1), (job.Status, job.CurrentStep, job.RetryCount));
        Assert.Equal("branch.unavailable", job.LastErrorCode);
    }

    [Fact]
    public void Resuming_a_finished_job_changes_nothing()
    {
        var job = TenantTestData.CompletedJob(Guid.NewGuid());

        job.Resume();

        Assert.Equal(ProvisioningJobStatus.Completed, job.Status);
        Assert.Equal(0, job.RetryCount);
    }

    [Fact]
    public void Plan_reports_completed_and_remaining_steps()
    {
        Assert.Equal([ProvisioningStep.OwnerInvitation, ProvisioningStep.InitialRoles], ProvisioningPlan.Completed(ProvisioningStep.ConfigurationTemplate));
        Assert.Equal([ProvisioningStep.SubscriptionLink, ProvisioningStep.ReadinessCheck], ProvisioningPlan.Remaining(ProvisioningStep.SubscriptionLink));
    }

    [Fact]
    public void Idempotency_keys_are_generated_or_validated()
    {
        Assert.Equal(32, ProvisioningPlan.ResolveIdempotencyKey(null).Length);
        Assert.Equal("abc", ProvisioningPlan.ResolveIdempotencyKey(" abc "));
        Assert.Equal("tenant.idempotency_key_invalid", Assert.Throws<BusinessRuleException>(() => ProvisioningPlan.ResolveIdempotencyKey(new string('k', 101))).Code);
    }

    [Fact]
    public void Default_branch_name_falls_back_to_the_city()
    {
        Assert.Equal("Vijayawada main branch", ProvisioningPlan.ResolveBranchName(" ", "Vijayawada"));
        Assert.Equal("Head office", ProvisioningPlan.ResolveBranchName("Head office", "Vijayawada"));
    }
}
