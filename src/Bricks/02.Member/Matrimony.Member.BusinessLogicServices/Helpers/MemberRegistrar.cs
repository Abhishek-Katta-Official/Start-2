using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberRegistrar(
    IMemberAccountRepository accounts,
    IMemberRegistrationRepository registrations,
    IMemberUserRepository links,
    IMemberStatusHistoryRepository history,
    IMemberRecordRepository records,
    MemberNumberIssuer numbers,
    MemberBureauWriter bureau)
{
    public async Task<MemberAccount> RegisterAsync(RegistrationPlan plan, ChangeContext context, CancellationToken cancellationToken)
    {
        var number = await numbers.IssueAsync(plan.TenantId, plan.BranchId, context.Now, cancellationToken);
        var member = accounts.Add(MemberAccount.Register(plan.MemberUserId, RegistrationPolicy.MemberTypeFor(plan.Kind), plan.ProfileFor, number, RegistrationPolicy.InitialStatus(plan.Channel), RegistrationPolicy.ConsentsFor(plan), context));
        RecordRegistration(member, plan, context);
        if (plan.TenantId is { } tenantId) await bureau.JoinAsync(member, new TenantJoin(tenantId, plan.BranchId, plan.ExternalReference, true, BranchAssignmentReason.Initial), context, cancellationToken);
        return member;
    }

    private void RecordRegistration(MemberAccount member, RegistrationPlan plan, ChangeContext context)
    {
        member.MarkTestRecord(plan.IsTestRecord);
        history.Add(MemberStatusHistory.Record(member.Id, null, member.Status, new StatusReason("REGISTERED", $"{plan.Kind} registration via {plan.Channel}"), context));
        registrations.Add(MemberRegistration.Complete(member.Id, plan.Source, plan.Kind, plan.Channel, plan.RegistrationReference, plan.ReferralMemberId, plan.IdempotencyKey, context)).AttachMetadata(plan.Metadata);
        var link = links.Add(MemberUser.Link(member.Id, plan.ManagerUserId ?? plan.MemberUserId, plan.ManagerRelationship, plan.ManagerFlags, "Registration", context));
        member.RecordEvent(MemberEventTypes.MemberUserLinked, context, link.IdentityUserId, ("relationship", link.RelationshipType.ToString()), ("isPrimary", "True"));
        plan.Consents.ToList().ForEach(consent => records.Add(MemberConsent.Capture(member.Id, consent.Type, RegistrationPolicy.CurrentPolicyVersion, consent.IsGranted, RegistrationPolicy.ConsentChannelFor(plan.Channel), "registration", context)));
    }
}
