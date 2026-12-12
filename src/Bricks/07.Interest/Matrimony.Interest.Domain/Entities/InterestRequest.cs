using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestRequest : AuditableEntity
{
    private readonly List<InterestStatusChange> _history = [];
    private readonly List<InterestReply> _replies = [];
    private readonly List<InterestMessage> _messages = [];
    private readonly List<InterestReminder> _reminders = [];

    private InterestRequest()
    {
    }

    public string InterestNumber { get; private set; } = string.Empty;

    public Guid SenderUserId { get; private set; }

    public Guid ReceiverUserId { get; private set; }

    public Guid? SenderTenantId { get; private set; }

    public Guid? SenderBranchId { get; private set; }

    public InterestRequestStatus Status { get; private set; }

    public InterestRequestStatus? StatusBeforeReview { get; private set; }

    public InterestSource Source { get; private set; }

    public string? Message { get; private set; }

    public Guid SentByUserId { get; private set; }

    public DateTimeOffset SentOn { get; private set; }

    public DateTimeOffset ExpiresOn { get; private set; }

    public DateTimeOffset? RespondedOn { get; private set; }

    public Guid? RespondedByUserId { get; private set; }

    public DateTimeOffset? ClosedOn { get; private set; }

    public string? ClosureReason { get; private set; }

    public Guid? ConnectionId { get; private set; }

    public string PolicyVersion { get; private set; } = string.Empty;

    public string? IdempotencyKey { get; private set; }

    public int InformationRequestCount { get; private set; }

    public int ReminderCount { get; private set; }

    public DateTimeOffset? LastRemindedOn { get; private set; }

    public DateTimeOffset? ExpiryReminderSentOn { get; private set; }

    public IReadOnlyCollection<InterestStatusChange> History => _history.AsReadOnly();

    public IReadOnlyCollection<InterestReply> Replies => _replies.AsReadOnly();

    public IReadOnlyCollection<InterestMessage> Messages => _messages.AsReadOnly();

    public IReadOnlyCollection<InterestReminder> Reminders => _reminders.AsReadOnly();

    public bool IsSentOnBehalf => SentByUserId != SenderUserId;

    public bool IsAwaitingResponse => InterestLifecycle.IsAwaitingResponse(Status);

    public bool IsOpen => InterestLifecycle.IsOpen(Status);

    public static InterestRequest Send(InterestOpening opening, InterestChange change)
    {
        var actor = change.Actor ?? throw InterestErrors.Forbidden();
        var interest = new InterestRequest
        {
            InterestNumber = opening.InterestNumber,
            SenderUserId = actor.MemberUserId,
            ReceiverUserId = InterestRules.EnsureDifferentMembers(actor.MemberUserId, opening.ReceiverUserId),
            SenderTenantId = opening.Placement.TenantId,
            SenderBranchId = opening.Placement.BranchId,
            Status = InterestRequestStatus.Pending,
            Source = actor.Source,
            Message = InterestMessageRules.NormalizeIntroduction(opening.Message, opening.Policy.Settings),
            SentByUserId = actor.UserId,
            SentOn = change.Now,
            ExpiresOn = change.Now.AddDays(opening.Policy.Settings.ExpirationDays),
            PolicyVersion = opening.Policy.Version,
            IdempotencyKey = opening.IdempotencyKey.TrimToNull(),
        };
        interest.Record(null, InterestRequestStatus.Pending, change);
        interest.WriteIntroduction(actor, change.Now);
        return interest;
    }

    public bool Involves(Guid memberUserId) => SenderUserId == memberUserId || ReceiverUserId == memberUserId;

    public Guid OtherMember(Guid memberUserId) => SenderUserId == memberUserId ? ReceiverUserId : SenderUserId;

    public void Accept(InterestChange change, InterestReplyInput reply, int maximumMessageLength)
    {
        EnsureRecipientCanAnswer(change);
        Move(InterestTransition.Accept, change);
        Reply(InterestReplyType.Accept, reply with { Message = InterestMessageRules.NormalizeOptional(reply.Message, maximumMessageLength) }, change);
    }

    public void Decline(InterestChange change, InterestReplyInput reply, int maximumMessageLength)
    {
        EnsureRecipientCanAnswer(change);
        var decline = new InterestReplyInput(InterestMessageRules.NormalizeOptional(reply.Message, maximumMessageLength), InterestDeclineReasons.Normalize(reply.ReasonCode));
        Move(InterestTransition.Decline, change);
        Reply(InterestReplyType.Decline, decline, change);
        WriteDeclineMessage(decline, change);
    }

    public void RequestInformation(InterestChange change, InterestReplyInput reply, InterestPolicySettings settings)
    {
        EnsureRecipientCanAnswer(change);
        InterestReminderRules.EnsureCanRequestInformation(InterestAvailableActions.CanRequestInformation(this, settings), settings);
        var text = InterestMessageRules.RequireText(reply.Message, settings.MaximumMessageLength);
        Move(InterestTransition.RequestInformation, change);
        Reply(InterestReplyType.RequestInformation, reply with { Message = text }, change);
        WriteMessage(InterestMessageType.InformationRequest, ReceiverUserId, text, reply.ReasonCode, change);
    }

    public void RespondInformation(InterestChange change, string? message, int maximumMessageLength)
    {
        InterestRules.EnsureActsFor(SenderUserId, change.Actor, "sender");
        InterestRules.EnsureNotExpired(ExpiresOn, change.Now);
        var text = InterestMessageRules.RequireText(message, maximumMessageLength);
        Move(InterestTransition.RespondInformation, change);
        WriteMessage(InterestMessageType.InformationResponse, SenderUserId, text, null, change);
    }

    public void Withdraw(InterestChange change)
    {
        InterestRules.EnsureActsFor(SenderUserId, change.Actor, "sender");
        Move(InterestTransition.Withdraw, change);
    }

    public void Cancel(InterestChange change) => Move(InterestTransition.Cancel, change.Because(InterestRules.EnsureReason(change.Reason)));

    public void HoldForReview(InterestChange change)
    {
        var previous = Status;
        Move(InterestTransition.HoldForReview, change.Because(InterestRules.EnsureReason(change.Reason)));
        StatusBeforeReview = previous;
    }

    public void ClearReview(InterestChange change)
    {
        InterestLifecycle.Next(Status, InterestTransition.ClearReview);
        MoveTo(StatusBeforeReview ?? InterestRequestStatus.Pending, change);
        StatusBeforeReview = null;
    }

    public bool BlockIfOpen(InterestChange change)
    {
        if (!InterestLifecycle.Allows(Status, InterestTransition.Block)) return false;
        Move(InterestTransition.Block, change);
        return true;
    }

    public bool ExpireIfDue(DateTimeOffset now)
    {
        if (!IsAwaitingResponse || ExpiresOn > now) return false;
        Move(InterestTransition.Expire, InterestChange.System(now, "The response period ended."));
        return true;
    }

    public void Remind(InterestChange change, InterestPolicySettings settings)
    {
        InterestRules.EnsureActsFor(SenderUserId, change.Actor, "sender");
        InterestRules.EnsureNotExpired(ExpiresOn, change.Now);
        InterestReminderRules.EnsureCanRemind(IsAwaitingResponse && InterestAvailableActions.CanRemind(this, settings, change.Now), settings);
        _reminders.Add(InterestReminder.SendNow(Id, InterestReminderType.Manual, change.Now));
        (ReminderCount, LastRemindedOn) = (ReminderCount + 1, change.Now);
    }

    public bool RemindBeforeExpiryIfDue(int daysBeforeExpiry, DateTimeOffset now)
    {
        if (!IsAwaitingResponse || ExpiryReminderSentOn is not null || !InterestReminderRules.IsExpiryReminderDue(ExpiresOn, daysBeforeExpiry, now)) return false;
        _reminders.Add(InterestReminder.SendNow(Id, InterestReminderType.BeforeExpiry, now));
        ExpiryReminderSentOn = now;
        return true;
    }

    public void LinkConnection(Guid connectionId) => ConnectionId = connectionId;

    private void EnsureRecipientCanAnswer(InterestChange change)
    {
        InterestRules.EnsureActsFor(ReceiverUserId, change.Actor, "recipient");
        InterestRules.EnsureNotExpired(ExpiresOn, change.Now);
    }

    private void Move(InterestTransition transition, InterestChange change) => MoveTo(InterestLifecycle.Next(Status, transition), change);

    private void MoveTo(InterestRequestStatus next, InterestChange change)
    {
        Record(Status, next, change);
        Status = next;
        ClosedOn = InterestLifecycle.IsOpen(next) ? null : change.Now;
        ClosureReason = InterestLifecycle.IsOpen(next) ? null : change.Reason;
    }

    private void Record(InterestRequestStatus? previous, InterestRequestStatus next, InterestChange change) =>
        _history.Add(InterestStatusChange.Write(Id, previous, next, change));

    private void Reply(InterestReplyType type, InterestReplyInput reply, InterestChange change)
    {
        _replies.ForEach(existing => existing.Supersede());
        _replies.Add(InterestReply.Write(Id, type, reply, ReceiverUserId, change));
        (RespondedOn, RespondedByUserId) = (change.Now, change.Actor?.UserId);
    }

    private void WriteIntroduction(InterestActor actor, DateTimeOffset now)
    {
        if (Message is null) return;
        _messages.Add(InterestMessage.Write(Id, InterestMessageType.Introduction, SenderUserId, actor.UserId, Message, null, now));
    }

    private void WriteDeclineMessage(InterestReplyInput decline, InterestChange change)
    {
        if (decline.Message is null && decline.ReasonCode is null) return;
        WriteMessage(InterestMessageType.Decline, ReceiverUserId, decline.Message ?? string.Empty, decline.ReasonCode, change);
    }

    private void WriteMessage(InterestMessageType type, Guid memberUserId, string text, string? reasonCode, InterestChange change)
    {
        _messages.Add(InterestMessage.Write(Id, type, memberUserId, change.Actor?.UserId ?? memberUserId, text, reasonCode, change.Now));
        InformationRequestCount += type == InterestMessageType.InformationRequest ? 1 : 0;
    }
}
