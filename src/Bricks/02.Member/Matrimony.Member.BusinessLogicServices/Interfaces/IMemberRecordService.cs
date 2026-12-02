using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberRecordService
{
    Task<IReadOnlyList<MemberRelationshipResponse>> ListRelationshipsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberRelationshipResponse>> RelateAsync(Guid actorUserId, Guid memberId, RelateMemberRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberRelationshipResponse>> DecideRelationshipAsync(Guid actorUserId, Guid memberId, Guid relationshipId, DecideRelationshipRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberConsentResponse>> ListConsentsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberConsentResponse>> RecordConsentAsync(Guid actorUserId, Guid memberId, RecordConsentRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTagAssignmentResponse>> ListTagsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTagAssignmentResponse>> AssignTagAsync(Guid actorUserId, Guid memberId, AssignTagRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTagAssignmentResponse>> RemoveTagAsync(Guid actorUserId, Guid memberId, Guid assignmentId, CancellationToken cancellationToken);
}
