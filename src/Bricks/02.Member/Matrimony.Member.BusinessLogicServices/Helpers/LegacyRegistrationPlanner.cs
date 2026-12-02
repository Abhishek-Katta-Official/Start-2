using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class LegacyRegistrationPlanner(RegistrationPlanner planner, RegistrationBureauResolver bureau)
{
    public async Task<RegistrationPlan> PlanAsync(Guid actorUserId, Guid subjectUserId, ProfileFor profileFor, CancellationToken cancellationToken)
    {
        var kind = actorUserId != subjectUserId ? RegistrationKind.BureauAssisted : profileFor == ProfileFor.Myself ? RegistrationKind.Self : RegistrationKind.FamilyManaged;
        var channel = kind == RegistrationKind.BureauAssisted ? RegistrationChannel.Branch : RegistrationChannel.Web;
        var location = await bureau.ResolveAsync(actorUserId, kind, null, cancellationToken);
        var source = await planner.RequireSourceAsync(RegistrationPolicy.DefaultSourceCode(kind, channel), cancellationToken);
        var relationship = kind == RegistrationKind.BureauAssisted ? ManagerRelationship.Self : RelationshipRules.ManagerFor(profileFor);
        return new RegistrationPlan(subjectUserId, kind, channel, source, profileFor, subjectUserId, relationship, new ManagerFlags(true, true, true, true),
            location.TenantId, location.BranchId, null, null, null, [], null, null, false);
    }
}
