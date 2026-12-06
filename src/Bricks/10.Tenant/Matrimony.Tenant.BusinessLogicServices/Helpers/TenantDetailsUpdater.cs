using Matrimony.Tenant.BusinessLogicServices.Mappers;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Requests;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class TenantDetailsUpdater(TenantStatusRecorder recorder, TenantChangeCommitter committer, TimeProvider timeProvider)
{
    public async Task UpdateAsync(BureauTenant tenant, UpdateTenantRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        TenantVersionRules.EnsureMatches(tenant.RowVersion, request.ExpectedVersion);
        var now = timeProvider.GetUtcNow();
        var changed = tenant.UpdateDetails(request.MapToDetails(), now);
        recorder.Audit(tenant.Id, "tenant.updated", actorUserId, null, changed.Count == 0 ? "No changes" : $"Changed: {string.Join(", ", changed)}", now);
        await committer.CommitAsync(cancellationToken);
    }
}
