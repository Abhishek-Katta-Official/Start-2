using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class ModerationScope(IModerationCaseRepository cases, IMemberPlacementReader placements, ITenantContext tenantContext)
{
    public Guid? TenantId => tenantContext.TenantId;

    public async Task<ModerationCase> RequireCaseAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var moderationCase = await cases.FindAsync(caseId, cancellationToken);
        return moderationCase is not null && IsInScope(moderationCase.SubjectTenantId) ? moderationCase : throw PrivacySafetyErrors.NotFound();
    }

    public async Task EnsureSubjectInScopeAsync(Guid subjectUserId, CancellationToken cancellationToken)
    {
        if (TenantId is null) return;
        if (!IsInScope((await placements.ReadAsync(subjectUserId, cancellationToken)).TenantId)) throw PrivacySafetyErrors.NotFound();
    }

    private bool IsInScope(Guid? subjectTenantId) => TenantId is not { } tenantId || subjectTenantId == tenantId;
}
