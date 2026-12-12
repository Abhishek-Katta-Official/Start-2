using System.ComponentModel;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;
using ModelContextProtocol.Server;

namespace Matrimony.Profile.Mcp.Tools;

[McpServerToolType]
public sealed class PhotoRequestTools(IPhotoAccessRequestService photoRequests)
{
    [McpServerTool(Name = "profile_list_photo_requests", ReadOnly = true)]
    [Description("Lists a member's photo requests: received (Incoming, the default) or sent (Outgoing), optionally filtered by status (Pending, Approved, Declined, Withdrawn, Revoked).")]
    public Task<IReadOnlyList<PhotoAccessRequestResponse>> ListAsync(
        [Description("The member's user id.")] Guid memberUserId,
        [Description("Incoming or Outgoing.")] string? direction,
        [Description("Optional status filter.")] string? status,
        CancellationToken cancellationToken) =>
        photoRequests.ListAsync(PhotoRequestActor.Self(memberUserId), direction, status, cancellationToken);

    [McpServerTool(Name = "profile_decide_photo_request")]
    [Description("Approves, declines or revokes a photo request received by the profile owner. Approve and decline need a Pending request; revoke needs an Approved one.")]
    public Task<PhotoAccessRequestResponse> DecideAsync(
        [Description("The profile owner's user id.")] Guid ownerUserId,
        [Description("The photo request id.")] Guid requestId,
        [Description("approve, decline or revoke.")] string decision,
        CancellationToken cancellationToken) =>
        decision.Trim().ToLowerInvariant() switch
        {
            "approve" => photoRequests.ApproveAsync(PhotoRequestActor.Self(ownerUserId), requestId, cancellationToken),
            "decline" => photoRequests.DeclineAsync(PhotoRequestActor.Self(ownerUserId), requestId, cancellationToken),
            "revoke" => photoRequests.RevokeAsync(PhotoRequestActor.Self(ownerUserId), requestId, cancellationToken),
            _ => throw new ArgumentException("Decision must be approve, decline or revoke.", nameof(decision)),
        };
}
