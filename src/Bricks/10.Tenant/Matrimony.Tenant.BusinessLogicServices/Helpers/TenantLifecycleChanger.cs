using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Requests;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class TenantLifecycleChanger(ITenantRecordRepository records, TenantOwnerReader owners, TenantStatusRecorder recorder, TenantChangeCommitter committer, TimeProvider timeProvider)
{
    public async Task ChangeAsync(BureauTenant tenant, TenantLifecycleAction action, TenantLifecycleRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        TenantVersionRules.EnsureMatches(tenant.RowVersion, request.ExpectedVersion);
        await EnsurePreconditionsAsync(tenant, action, request, cancellationToken);
        var now = timeProvider.GetUtcNow();
        recorder.Record(tenant.Id, tenant.Apply(action, request.Reason, now), request.Reason, actorUserId, now);
        await committer.CommitAsync(cancellationToken);
    }

    private async Task EnsurePreconditionsAsync(BureauTenant tenant, TenantLifecycleAction action, TenantLifecycleRequest request, CancellationToken cancellationToken)
    {
        if (action == TenantLifecycleAction.Activate && TenantLifecycle.CanTransition(tenant.Status, action)) TenantReadiness.EnsureReady(tenant, await records.FindJobAsync(tenant.Id, cancellationToken), await owners.HasOwnerAsync(tenant.Id, cancellationToken));
        if (action == TenantLifecycleAction.CompleteClosure && !request.ConfirmExportAndRetention) throw TenantErrors.ClosureNotConfirmed();
    }
}
