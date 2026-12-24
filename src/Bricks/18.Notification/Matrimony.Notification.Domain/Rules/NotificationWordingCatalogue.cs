namespace Matrimony.Notification.Domain.Rules;

public static class NotificationWordingCatalogue
{
    public static IReadOnlyList<NotificationWording> All { get; } =
    [
        new("identity.password_changed", "Your password was changed", "Your password was changed. If this was not you, reset it now."),
        new("profile.published", "Your profile is live", "Your profile is now visible to matching members."),
        new("profile.rejected", "Your profile needs changes", "Your profile was not approved. Open it to see what to fix."),
        new("profile.status_changed", "Profile status updated", "The status of your profile has changed."),
        new("profile.media_reviewed", "Photo review finished", "A photo or document you uploaded has been reviewed."),
        new("profile.photo_request", "New photo request", "A member asked to see your photos.", "{{displayName}} asked to see your photos."),
        new("profile.photo_request_approved", "Photo request approved", "A member shared their photos with you.", "{{displayName}} shared their photos with you."),
        new("interest.received", "You have a new interest", "Someone is interested in your profile.", "{{displayName}} is interested in your profile."),
        new("interest.accepted", "Your interest was accepted", "A member accepted your interest. You can now chat.", "{{displayName}} accepted your interest. You can now chat."),
        new("interest.declined", "Interest not taken forward", "A member decided not to go ahead with your interest."),
        new("interest.withdrawn", "An interest was withdrawn", "A member withdrew the interest they sent you."),
        new("interest.information_requested", "More details requested", "A member asked for more details before replying.", "{{displayName}} asked for more details before replying."),
        new("interest.information_responded", "Details shared with you", "A member answered your request for details.", "{{displayName}} answered your request for details."),
        new("interest.reminder", "Interests waiting for you", "You have interests waiting for a reply.", "You have {{pendingCount}} interests waiting for a reply."),
        new("interest.expired", "An interest expired", "An interest expired without a reply."),
        new("interest.cancelled", "An interest was cancelled", "An interest you were part of was cancelled."),
        new("member.created", "Your membership is ready", "Your membership has been created.", "Your membership {{memberNumber}} has been created."),
        new("member.user_linked", "New manager linked", "Someone was linked to manage a membership."),
        new("member.user_unlinked", "Manager removed", "A manager was removed from a membership."),
        new("member.access_granted", "Access granted", "Access to a membership was granted."),
        new("member.access_revoked", "Access removed", "Access to a membership was removed."),
        new("member.status_changed", "Membership status updated", "The status of a membership has changed."),
        new("onboarding.status_changed", "Onboarding progress updated", "Your onboarding progress has changed."),
        new("search.new_matches", "New matches for your search", "New profiles match one of your saved searches.", "{{newMatchCount}} new profiles match {{savedSearchName}}."),
        new("shortlist.reminder", "Shortlist reminder", "You asked to be reminded about a shortlisted profile."),
        new("chat.message_received", "New message", "New message from a connection."),
        new("verification.approved", "Your check is complete", "A detail on your profile was checked. Other members can now see it.", "{{checkName}} was checked. Other members can now see it on your profile."),
        new("verification.not_approved", "We could not confirm a detail", "Open your checks to see why, and to appeal or try again."),
        new("verification.more_information", "Your check needs another document", "Open your checks to see what is missing."),
        new("verification.expiring", "A check ends soon", "One of your checks ends within 30 days. Ask for it again to keep it on your profile."),
        new("verification.ended", "A check has ended", "One of your checks no longer applies. Open your checks to see why."),
        new("matchmaker.assigned", "You have a matchmaker", "A matchmaker now looks after you. You decide what they may do for you.", "{{displayName}} now looks after you. You decide what they may do for you."),
        new("matchmaker.ended", "Your matchmaker has changed", "Your matchmaker no longer looks after you. What you allowed them has ended."),
        new("matchmaker.permission_recorded", "Your permission was recorded", "Your matchmaker recorded what you allowed them to do. If this is not right, withdraw it now.", "{{displayName}} recorded what you allowed them to do. If this is not right, withdraw it now."),
        new("matchmaker.proposal", "A match to look at", "Your matchmaker chose a profile for you. Tell them what you think.", "{{displayName}} chose a profile for you. Tell them what you think."),
        new("branch.move_asked", "Your bureau wants to move you", "Your bureau asked to move you to another branch. You can stay where you are.", "Your bureau asked to move you to {{branchName}}. You can stay where you are."),
        new("branch.moved", "You have a new branch", "Your membership is now at another branch. Your earlier matchmaker and what you allowed them has ended.", "Your membership is now at {{branchName}}. Your earlier matchmaker and what you allowed them has ended."),
    ];

    public static IReadOnlyList<NotificationWording> Grouped { get; } =
    [
        new("interest.received.grouped", "You have {{groupCount}} new interests", "Open your interests to see who would like to connect."),
        new("profile.photo_request.grouped", "You have {{groupCount}} photo requests", "Open your photo requests to answer them."),
        new("chat.message_received.grouped", "You have {{groupCount}} new messages", "New messages from a connection."),
    ];

    private static readonly Dictionary<string, NotificationWording> ByCode = All.Concat(Grouped).ToDictionary(wording => wording.Code, StringComparer.Ordinal);

    public static NotificationWording Require(string typeCode) =>
        ByCode.TryGetValue(typeCode, out var wording) ? wording : throw new InvalidOperationException($"No wording for notification type {typeCode}.");
}
