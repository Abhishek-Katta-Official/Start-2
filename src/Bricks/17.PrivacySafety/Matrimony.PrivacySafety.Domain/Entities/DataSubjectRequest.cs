using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class DataSubjectRequest : AuditableEntity
{
    private DataSubjectRequest()
    {
    }

    public Guid SubjectUserId { get; private set; }

    public DataSubjectRequestType RequestType { get; private set; }

    public DataSubjectRequestStatus Status { get; private set; }

    public string? Details { get; private set; }

    public DateTimeOffset RequestedOn { get; private set; }

    public DateTimeOffset DueOn { get; private set; }

    public DateTimeOffset? CompletedOn { get; private set; }

    public string? VerificationReference { get; private set; }

    public string? DecisionReason { get; private set; }

    public Guid? HandledByUserId { get; private set; }

    public static DataSubjectRequest Receive(Guid subjectUserId, DataSubjectRequestType requestType, string? details, DateTimeOffset now) =>
        new()
        {
            SubjectUserId = subjectUserId, RequestType = requestType, Details = details, Status = DataSubjectRequestStatus.Received,
            RequestedOn = now, DueOn = now.AddDays(DataSubjectRequestLifecycle.ResponseDays),
        };

    public void MoveTo(DataSubjectRequestStatus next, Guid actorUserId, string? reason, DateTimeOffset now)
    {
        DataSubjectRequestLifecycle.EnsureCanMove(Status, next, reason);
        (Status, HandledByUserId, DecisionReason) = (next, actorUserId, reason ?? DecisionReason);
        CompletedOn = DataSubjectRequestLifecycle.IsFinal(next) ? now : CompletedOn;
    }

    public void RecordVerification(string reference) => VerificationReference = reference;
}
