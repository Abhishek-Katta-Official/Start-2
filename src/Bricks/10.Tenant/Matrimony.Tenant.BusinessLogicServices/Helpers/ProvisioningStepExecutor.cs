using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class ProvisioningStepExecutor(InvitationIssuer issuer, ITenantMembershipRepository members, IBranchProvisioner branches, TimeProvider timeProvider)
{
    public Task RunAsync(BureauTenant tenant, TenantProvisioningJob job, Guid? actorUserId, CancellationToken cancellationToken) => job.CurrentStep switch
    {
        ProvisioningStep.OwnerInvitation => EnsureOwnerInvitationAsync(tenant, job, actorUserId, cancellationToken),
        ProvisioningStep.DefaultBranch => EnsureDefaultBranchAsync(tenant, job, cancellationToken),
        ProvisioningStep.ReadinessCheck => CheckDetailsAsync(tenant),
        _ => Task.CompletedTask
    };

    private async Task EnsureOwnerInvitationAsync(BureauTenant tenant, TenantProvisioningJob job, Guid? actorUserId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var existing = (await members.ListInvitationsAsync(tenant.Id, cancellationToken)).FirstOrDefault(invitation => invitation.Email == job.OwnerEmail && invitation.IsOpen(now));
        var invitation = existing ?? await issuer.IssueAsync(tenant, job.OwnerEmail, actorUserId, cancellationToken);
        job.RecordOwnerInvitation(invitation.Id);
    }

    private async Task EnsureDefaultBranchAsync(BureauTenant tenant, TenantProvisioningJob job, CancellationToken cancellationToken) =>
        job.RecordDefaultBranch(await branches.EnsureDefaultBranchAsync(tenant.Id, job.DefaultBranchName, tenant.City, cancellationToken));

    private static Task CheckDetailsAsync(BureauTenant tenant) =>
        TenantDetailsRules.FindProblems(tenant.ReadDetails()) is { Count: > 0 } problems ? Task.FromException(TenantErrors.DetailsInvalid(problems)) : Task.CompletedTask;
}
