using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public static class RegistrationPlanFactory
{
    private static readonly ManagerFlags FullFlags = new(true, true, true, true);

    public static RegistrationPlan Create(RegisterMemberRequest request, RegistrationKind kind, RegistrationChannel channel, Guid subject, Guid actorUserId, MemberSource source, (Guid? TenantId, Guid? BranchId) bureau)
    {
        var manager = ResolveManager(request, kind, subject, actorUserId);
        return new RegistrationPlan(
            subject, kind, channel, source, ResolveProfileFor(request, kind), manager.ManagerUserId, manager.Relationship, manager.Flags,
            bureau.TenantId, bureau.BranchId, request.ExternalMemberReference.TrimToNull(), request.RegistrationReference.TrimToNull(), request.ReferralMemberId,
            ReadConsents(request, kind), request.Metadata, request.IdempotencyKey.TrimToNull(), request.IsTestRecord);
    }

    public static IReadOnlyList<ConsentDecision> ReadConsents(RegisterMemberRequest request, RegistrationKind kind)
    {
        var consents = (request.Consents ?? []).Select(consent => new ConsentDecision(EnumReader.Read<ConsentType>(consent.ConsentType, "Consent type"), consent.IsGranted)).ToList();
        var isMissingRequired = RegistrationPolicy.RequiredConsents.Any(type => !consents.Any(consent => consent.Type == type && consent.IsGranted));
        return kind != RegistrationKind.BureauAssisted && isMissingRequired ? throw MemberErrors.ConsentRequired() : consents;
    }

    private static ManagerAssignment ResolveManager(RegisterMemberRequest request, RegistrationKind kind, Guid subject, Guid actorUserId) =>
        kind == RegistrationKind.FamilyManaged
            ? new ManagerAssignment(actorUserId, ReadFamilyRelationship(request.ManagerRelationship),
                new ManagerFlags(true, request.CanManageMembership ?? true, request.CanEditProfile ?? false, request.CanReceiveNotifications ?? true))
            : new ManagerAssignment(subject, ManagerRelationship.Self, FullFlags);

    private static ManagerRelationship ReadFamilyRelationship(string? value) =>
        EnumReader.ReadOptional<ManagerRelationship>(value, "Manager relationship") is { } relationship && relationship != ManagerRelationship.Self
            ? relationship
            : ManagerRelationship.Parent;

    private static ProfileFor ResolveProfileFor(RegisterMemberRequest request, RegistrationKind kind) =>
        EnumReader.ReadOptional<ProfileFor>(request.ProfileFor, "Profile for")
        ?? kind switch { RegistrationKind.Self => ProfileFor.Myself, RegistrationKind.BureauAssisted => ProfileFor.Client, _ => ProfileFor.Relative };
}
