using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class NotificationTypeCatalogue
{
    private static readonly DeliveryChannel[] InAppOnly = [DeliveryChannel.InApp];

    private static readonly DeliveryChannel[] InAppAndPush = [DeliveryChannel.InApp, DeliveryChannel.Push];

    private static readonly DeliveryChannel[] InAppAndEmail = [DeliveryChannel.InApp, DeliveryChannel.Email];

    private static readonly string[] ProfileLinks = ["/profile"];

    private static readonly string[] InterestLinks = ["/interests"];

    private static readonly string[] VerificationLinks = ["/verification"];

    private static readonly string[] VerificationVariables = ["caseId", "checkName"];

    private static readonly string[] MatchmakerLinks = ["/matchmaker"];

    private static readonly string[] MatchmakerVariables = ["displayName"];

    private static readonly string[] BranchLinks = ["/branches"];

    private static readonly string[] BranchVariables = ["branchName"];

    private static readonly string[] MembershipLinks = ["/memberships", "/memberships/{id}"];

    public static IReadOnlyList<NotificationTypeDefinition> All { get; } =
    [
        new("identity.password_changed", NotificationCategory.Security, NotificationPriority.High, InAppAndEmail, [], ["/account"]),
        new("profile.published", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["profileId"], ProfileLinks),
        new("profile.rejected", NotificationCategory.Service, NotificationPriority.High, InAppAndPush, ["profileId", "reasonCode"], ProfileLinks),
        new("profile.status_changed", NotificationCategory.Service, NotificationPriority.Normal, InAppOnly, ["profileId", "status"], ProfileLinks),
        new("profile.media_reviewed", NotificationCategory.Service, NotificationPriority.Normal, InAppOnly, ["profileId", "mediaId", "outcome"], ProfileLinks),
        new("profile.photo_request", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["profileId", "requestId", "displayName"], ["/photo-requests"], NotificationGroupPolicy.MergeUnread),
        new("profile.photo_request_approved", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["profileId", "requestId", "displayName"], ["/profile-view/{id}", "/photo-requests"]),
        new("interest.received", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["interestId", "displayName"], InterestLinks, NotificationGroupPolicy.MergeUnread, new ExternalSendCap(3, TimeSpan.FromHours(1))),
        new("interest.accepted", NotificationCategory.Service, NotificationPriority.High, InAppAndPush, ["interestId", "displayName", "conversationId"], ["/interests", "/chat/{id}"]),
        new("interest.declined", NotificationCategory.Service, NotificationPriority.Normal, InAppOnly, ["interestId", "reasonCode"], InterestLinks),
        new("interest.withdrawn", NotificationCategory.Service, NotificationPriority.Low, InAppOnly, ["interestId"], InterestLinks),
        new("interest.information_requested", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["interestId", "displayName"], InterestLinks),
        new("interest.information_responded", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["interestId", "displayName"], InterestLinks),
        new("interest.reminder", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["interestId", "pendingCount"], InterestLinks),
        new("interest.expired", NotificationCategory.Service, NotificationPriority.Low, InAppOnly, ["interestId"], InterestLinks),
        new("interest.cancelled", NotificationCategory.Service, NotificationPriority.Low, InAppOnly, ["interestId"], InterestLinks),
        new("member.created", NotificationCategory.Transactional, NotificationPriority.Normal, InAppAndEmail, ["memberId", "memberNumber"], MembershipLinks),
        new("member.user_linked", NotificationCategory.Security, NotificationPriority.High, InAppAndEmail, ["memberId", "relationship"], MembershipLinks),
        new("member.user_unlinked", NotificationCategory.Security, NotificationPriority.High, InAppAndEmail, ["memberId", "relationship"], MembershipLinks),
        new("member.access_granted", NotificationCategory.Security, NotificationPriority.High, InAppAndEmail, ["memberId", "area"], MembershipLinks),
        new("member.access_revoked", NotificationCategory.Security, NotificationPriority.High, InAppAndEmail, ["memberId", "area"], MembershipLinks),
        new("member.status_changed", NotificationCategory.Transactional, NotificationPriority.Normal, InAppAndEmail, ["memberId", "status"], MembershipLinks),
        new("onboarding.status_changed", NotificationCategory.Service, NotificationPriority.Normal, InAppOnly, ["status", "progress"], ["/onboarding"]),
        new("search.new_matches", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["savedSearchId", "savedSearchName", "newMatchCount"], ["/search"], NotificationGroupPolicy.None, new ExternalSendCap(1, TimeSpan.FromDays(1))),
        new("shortlist.reminder", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["shortlistId", "shortlistItemId"], ["/shortlists/{id}", "/shortlists"]),
        new("chat.message_received", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, ["conversationId", "sequence"], ["/chat/{id}"], NotificationGroupPolicy.MergeUnread, new ExternalSendCap(1, TimeSpan.FromMinutes(10), true)),
        new("verification.approved", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, VerificationVariables, VerificationLinks),
        new("verification.not_approved", NotificationCategory.Service, NotificationPriority.High, InAppAndPush, VerificationVariables, VerificationLinks),
        new("verification.more_information", NotificationCategory.Service, NotificationPriority.High, InAppAndPush, VerificationVariables, VerificationLinks),
        new("verification.expiring", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, VerificationVariables, VerificationLinks),
        new("verification.ended", NotificationCategory.Service, NotificationPriority.Normal, InAppOnly, VerificationVariables, VerificationLinks),
        new("matchmaker.assigned", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, MatchmakerVariables, MatchmakerLinks),
        new("matchmaker.ended", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, MatchmakerVariables, MatchmakerLinks),
        new("matchmaker.permission_recorded", NotificationCategory.Security, NotificationPriority.High, InAppAndEmail, MatchmakerVariables, MatchmakerLinks),
        new("matchmaker.proposal", NotificationCategory.Service, NotificationPriority.Normal, InAppAndPush, MatchmakerVariables, MatchmakerLinks),
        new("branch.move_asked", NotificationCategory.Service, NotificationPriority.High, InAppAndPush, BranchVariables, BranchLinks),
        new("branch.moved", NotificationCategory.Service, NotificationPriority.High, InAppAndPush, BranchVariables, BranchLinks),
    ];

    private static readonly Dictionary<string, NotificationTypeDefinition> ByCode = All.ToDictionary(definition => definition.Code, StringComparer.Ordinal);

    public static NotificationTypeDefinition? Find(string typeCode) => ByCode.GetValueOrDefault(typeCode);
}
