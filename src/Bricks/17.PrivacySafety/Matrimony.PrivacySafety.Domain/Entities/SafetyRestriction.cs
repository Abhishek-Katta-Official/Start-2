using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class SafetyRestriction : AuditableEntity
{
    private SafetyRestriction()
    {
    }

    public Guid SubjectUserId { get; private set; }

    public RestrictionType RestrictionType { get; private set; }

    public string ReasonCode { get; private set; } = string.Empty;

    public RestrictionStatus Status { get; private set; }

    public int? DurationDays { get; private set; }

    public DateTimeOffset? StartsOn { get; private set; }

    public DateTimeOffset? EndsOn { get; private set; }

    public DateTimeOffset? EndedOn { get; private set; }

    public Guid IssuedByUserId { get; private set; }

    public Guid? ApprovedByUserId { get; private set; }

    public DateTimeOffset? ReviewedOn { get; private set; }

    public Guid? ModerationCaseId { get; private set; }

    public AppealStatus AppealStatus { get; private set; }

    public string? AppealStatement { get; private set; }

    public DateTimeOffset? AppealedOn { get; private set; }

    public Guid? AppealDecidedByUserId { get; private set; }

    public string? AppealDecisionReason { get; private set; }

    public static SafetyRestriction Issue(RestrictionIssue issue, DateTimeOffset now)
    {
        var restriction = new SafetyRestriction
        {
            SubjectUserId = issue.SubjectUserId, RestrictionType = issue.Type, ReasonCode = issue.ReasonCode, DurationDays = issue.DurationDays,
            IssuedByUserId = issue.IssuedByUserId, ModerationCaseId = issue.ModerationCaseId, AppealStatus = AppealStatus.None, Status = RestrictionStatus.PendingApproval,
        };
        if (!SafetyRestrictionRules.RequiresApproval(issue.Type)) restriction.Start(now);
        return restriction;
    }

    public bool IsInForceOn(DateTimeOffset now) => Status == RestrictionStatus.Active && (EndsOn is null || EndsOn > now);

    public void Approve(Guid approverUserId, DateTimeOffset now)
    {
        SafetyRestrictionRules.EnsureCanReview(this, approverUserId);
        (ApprovedByUserId, ReviewedOn) = (approverUserId, now);
        Start(now);
    }

    public void Reject(Guid approverUserId, DateTimeOffset now)
    {
        SafetyRestrictionRules.EnsureCanReview(this, approverUserId);
        (ApprovedByUserId, ReviewedOn, Status, EndedOn) = (approverUserId, now, RestrictionStatus.Rejected, now);
    }

    public void Lift(DateTimeOffset now)
    {
        if (Status != RestrictionStatus.Active) throw PrivacySafetyErrors.InvalidTransition(Status.ToString(), RestrictionStatus.Lifted.ToString());
        (Status, EndedOn) = (RestrictionStatus.Lifted, now);
    }

    public bool ExpireIfDue(DateTimeOffset now)
    {
        if (Status != RestrictionStatus.Active || EndsOn is null || EndsOn > now) return false;
        (Status, EndedOn) = (RestrictionStatus.Expired, now);
        return true;
    }

    public void SubmitAppeal(string statement, DateTimeOffset now)
    {
        SafetyRestrictionRules.EnsureCanAppeal(this, statement);
        (AppealStatus, AppealStatement, AppealedOn) = (AppealStatus.Submitted, statement, now);
    }

    public void DecideAppeal(Guid reviewerUserId, bool isOverturned, string reason, DateTimeOffset now)
    {
        SafetyRestrictionRules.EnsureCanDecideAppeal(this, reviewerUserId, reason);
        (AppealStatus, AppealDecidedByUserId, AppealDecisionReason) = (isOverturned ? AppealStatus.Overturned : AppealStatus.Upheld, reviewerUserId, reason);
        if (isOverturned) (Status, EndedOn) = (RestrictionStatus.Overturned, now);
    }

    private void Start(DateTimeOffset now) => (Status, StartsOn, EndsOn) = (RestrictionStatus.Active, now, DurationDays is { } days ? now.AddDays(days) : null);
}
