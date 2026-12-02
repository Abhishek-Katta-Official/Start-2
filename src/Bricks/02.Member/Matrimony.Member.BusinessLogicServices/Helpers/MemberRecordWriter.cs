using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberRecordWriter(IMemberRecordRepository records, IMemberTagRepository tags, MemberLookup lookup)
{
    public async Task<MemberRelationship> RelateAsync(MemberAccount member, RelateMemberRequest request, ChangeContext context, CancellationToken cancellationToken)
    {
        var related = await lookup.RequireByNumberAsync(request.RelatedMemberNumber, cancellationToken);
        var existing = await records.ListRelationshipsAsync(member.Id, cancellationToken);
        if (existing.Any(relationship => relationship.IsOpen && relationship.OtherMemberId(member.Id) == related.Id)) throw RecordErrors.DuplicateRelationship();
        return records.Add(MemberRelationship.Propose(member.Id, related.Id, EnumReader.Read<MemberRelationshipType>(request.RelationshipType, "Relationship type"), context));
    }

    public void Decide(MemberRelationship relationship, DecideRelationshipRequest request, MemberAccess access)
    {
        relationship.Decide(EnumReader.Read<MemberRelationshipStatus>(request.Status, "Status"));
        if (request.IsVerified is { } isVerified && access.IsStaffInScope) relationship.MarkVerified(isVerified);
    }

    public MemberConsent RecordConsent(MemberAccount member, RecordConsentRequest request, MemberAccess access, ChangeContext context) =>
        records.Add(MemberConsent.Capture(
            member.Id,
            EnumReader.Read<ConsentType>(request.ConsentType, "Consent type"),
            string.IsNullOrWhiteSpace(request.ConsentVersion) ? RegistrationPolicy.CurrentPolicyVersion : request.ConsentVersion.Trim(),
            request.IsGranted,
            EnumReader.ReadOptional<ConsentChannel>(request.Channel, "Channel") ?? (access.IsLinked ? ConsentChannel.Web : ConsentChannel.Branch),
            request.EvidenceReference,
            context));

    public async Task<MemberTagAssignment> AssignTagAsync(MemberAccount member, Guid tagId, ChangeContext context, CancellationToken cancellationToken)
    {
        var tag = await tags.FindTagAsync(tagId, cancellationToken);
        if (tag is not { IsActive: true }) throw RecordErrors.TagUnavailable();
        if ((await tags.ListAssignmentsAsync(member.Id, cancellationToken)).Any(assignment => assignment.IsActive && assignment.MemberTagId == tagId)) throw RecordErrors.TagAlreadyAssigned();
        return tags.Add(MemberTagAssignment.Assign(member.Id, tagId, context));
    }
}
