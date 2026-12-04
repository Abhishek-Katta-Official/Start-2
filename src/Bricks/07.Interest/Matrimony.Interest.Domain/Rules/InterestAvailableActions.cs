using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Values;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestAvailableActions
{
    public static IReadOnlyList<string> For(InterestRequest interest, Guid viewerMemberUserId, InterestPolicySettings settings, DateTimeOffset now) =>
        interest.ExpiresOn <= now || !InterestLifecycle.IsAwaitingResponse(interest.Status)
            ? []
            : viewerMemberUserId == interest.ReceiverUserId
                ? ForRecipient(interest, settings)
                : viewerMemberUserId == interest.SenderUserId ? ForSender(interest, settings, now) : [];

    private static IReadOnlyList<string> ForRecipient(InterestRequest interest, InterestPolicySettings settings) =>
        new (bool IsAvailable, string Action)[]
        {
            (InterestLifecycle.Allows(interest.Status, InterestTransition.Accept), InterestActionCodes.Accept),
            (true, InterestActionCodes.Decline),
            (CanRequestInformation(interest, settings), InterestActionCodes.RequestInformation),
        }.Where(option => option.IsAvailable).Select(option => option.Action).ToList();

    private static IReadOnlyList<string> ForSender(InterestRequest interest, InterestPolicySettings settings, DateTimeOffset now) =>
        new (bool IsAvailable, string Action)[]
        {
            (interest.Status == InterestRequestStatus.InformationRequested, InterestActionCodes.RespondInformation),
            (true, InterestActionCodes.Withdraw),
            (CanRemind(interest, settings, now), InterestActionCodes.Remind),
        }.Where(option => option.IsAvailable).Select(option => option.Action).ToList();

    public static bool CanRequestInformation(InterestRequest interest, InterestPolicySettings settings) =>
        settings.AllowInformationRequest
        && InterestLifecycle.Allows(interest.Status, InterestTransition.RequestInformation)
        && interest.InformationRequestCount < settings.MaximumInformationRequests;

    public static bool CanRemind(InterestRequest interest, InterestPolicySettings settings, DateTimeOffset now) =>
        settings.AllowReminders
        && interest.Status != InterestRequestStatus.InformationRequested
        && interest.ReminderCount < settings.MaximumRemindersPerRequest
        && interest.SentOn.AddDays(InterestReminderRules.MinimumDaysBeforeManualReminder) <= now;
}
