using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Events;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberAccount : AuditableEntity, IChangeTracked
{
    private MemberAccount()
    {
    }

    public Guid UserId { get; private set; }

    Guid IChangeTracked.HistorySubjectUserId => UserId;

    public Guid PublicId { get; private set; } = Guid.NewGuid();

    public string MemberNumber { get; private set; } = string.Empty;

    public MemberType MemberType { get; private set; }

    public ProfileFor ProfileFor { get; private set; }

    public ProfileCreationMode CreationMode { get; private set; }

    public MatchmakingPath MatchmakingPath { get; private set; }

    public Guid? BranchId { get; private set; }

    public Guid? MatchmakerId { get; private set; }

    public MemberAccountStatus Status { get; private set; }

    public DateTimeOffset RegisteredOn { get; private set; }

    public DateTimeOffset? ActivatedOn { get; private set; }

    public DateTimeOffset? SuspendedOn { get; private set; }

    public DateTimeOffset? ClosedOn { get; private set; }

    public string? ClosureReasonCode { get; private set; }

    public string? ClosureRemarks { get; private set; }

    public bool IsTestRecord { get; private set; }

    public Guid? MergedIntoMemberId { get; private set; }

    public bool IsTerminal => MemberLifecycle.IsTerminal(Status);

    public static MemberAccount Register(Guid userId, MemberType memberType, ProfileFor profileFor, string memberNumber, MemberAccountStatus initialStatus, RegistrationConsents consents, ChangeContext context)
    {
        var member = new MemberAccount { UserId = userId, MemberType = memberType, MemberNumber = memberNumber, Status = initialStatus, RegisteredOn = context.Now, MatchmakingPath = MatchmakingPath.NotChosen };
        member.ChangeProfileFor(profileFor);
        member.ActivatedOn = initialStatus == MemberAccountStatus.Active ? context.Now : null;
        member.Raise(member.CreateEvent(MemberEventTypes.MemberCreated, context, null, MemberCreatedPayload.Describe(memberNumber, memberType, consents, context.ActorUserId)));
        return member;
    }

    public void ChangeProfileFor(ProfileFor profileFor)
    {
        ProfileFor = profileFor;
        CreationMode = profileFor switch { ProfileFor.Myself => ProfileCreationMode.Self, ProfileFor.Client => ProfileCreationMode.Matchmaker, _ => ProfileCreationMode.Family };
    }

    public void ChangeMemberType(MemberType memberType) => MemberType = memberType;

    public void MarkTestRecord(bool isTestRecord) => IsTestRecord = isTestRecord;

    public void ChoosePath(MatchmakingPath path)
    {
        if (path == MatchmakingPath.NotChosen)
        {
            throw new BusinessRuleException("member.path_required", "Choose Self-service or Assisted.");
        }

        MatchmakingPath = path;
        (BranchId, MatchmakerId) = path == MatchmakingPath.SelfService ? (null, null) : (BranchId, MatchmakerId);
    }

    public void AssignBureau(Guid branchId, Guid matchmakerId)
    {
        MatchmakingPath = MatchmakingPath.Assisted;
        BranchId = branchId;
        MatchmakerId = matchmakerId;
    }

    public bool FollowMatchmaker(Guid matchmakerId)
    {
        if (MatchmakerId == matchmakerId || IsTerminal) return false;
        (MatchmakingPath, MatchmakerId) = (MatchmakingPath.Assisted, matchmakerId);
        return true;
    }

    public void RestoreMatchmaker(Guid? matchmakerId) => MatchmakerId = matchmakerId;

    public bool LeaveMatchmaker(Guid matchmakerId)
    {
        if (MatchmakerId != matchmakerId) return false;
        MatchmakerId = null;
        return true;
    }

    public void ServeFromBranch(Guid? branchId) => BranchId = branchId;

    public MemberStatusHistory Apply(LifecycleAction action, StatusReason reason, ChangeContext context)
    {
        EnsureOpen();
        var previous = Status;
        Status = MemberLifecycle.Resolve(previous, action);
        StampStatusDates(reason, context.Now);
        RaiseStatusEvent(previous, reason, context);
        return MemberStatusHistory.Record(Id, previous, Status, reason, context);
    }

    public MemberStatusHistory MarkMerged(Guid targetMemberId, StatusReason reason, ChangeContext context)
    {
        if (!MemberLifecycle.CanMerge(Status)) throw RecordErrors.MergeNotAllowed();
        var previous = Status;
        (Status, MergedIntoMemberId, ClosedOn) = (MemberAccountStatus.Merged, targetMemberId, context.Now);
        Raise(CreateEvent(MemberEventTypes.MemberMerged, context, null, ("targetMemberId", targetMemberId.ToString())));
        return MemberStatusHistory.Record(Id, previous, Status, reason, context);
    }

    public void RecordEvent(string eventType, ChangeContext context, Guid? targetUserId, params (string Key, string? Value)[] data) =>
        Raise(CreateEvent(eventType, context, targetUserId, data));

    public void EnsureOpen()
    {
        if (IsTerminal) throw MemberErrors.Terminal();
    }

    private void StampStatusDates(StatusReason reason, DateTimeOffset now)
    {
        ActivatedOn = Status == MemberAccountStatus.Active && ActivatedOn is null ? now : ActivatedOn;
        SuspendedOn = Status == MemberAccountStatus.Suspended ? now : Status == MemberAccountStatus.Active ? null : SuspendedOn;
        ClosedOn = Status == MemberAccountStatus.Closed ? now : ClosedOn;
        (ClosureReasonCode, ClosureRemarks) = Status == MemberAccountStatus.Closed ? (reason.ReasonCode, reason.Remarks) : (ClosureReasonCode, ClosureRemarks);
    }

    private void RaiseStatusEvent(MemberAccountStatus previous, StatusReason reason, ChangeContext context)
    {
        if (MemberStatusEvents.EventFor(previous, Status) is { } eventType)
        {
            Raise(CreateEvent(eventType, context, null, ("previousStatus", previous.ToString()), ("newStatus", Status.ToString()), ("reasonCode", reason.ReasonCode)));
        }
    }

    private MemberDomainEvent CreateEvent(string eventType, ChangeContext context, Guid? targetUserId, params (string Key, string? Value)[] data) =>
        new(eventType, Id, UserId, targetUserId, data.ToDictionary(pair => pair.Key, pair => pair.Value), context.Now);
}
