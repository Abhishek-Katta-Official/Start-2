using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Entities;

public sealed class MatchmakerProposal : AuditableEntity
{
    private MatchmakerProposal()
    {
    }

    public Guid AssignmentId { get; private set; }

    public Guid MemberUserId { get; private set; }

    public Guid CandidateUserId { get; private set; }

    public Guid MatchmakerUserId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid BranchId { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public MatchmakerProposalStatus Status { get; private set; }

    public DateTimeOffset PresentedOn { get; private set; }

    public DateTimeOffset ExpiresOn { get; private set; }

    public DateTimeOffset? AnsweredOn { get; private set; }

    public Guid? AnsweredByUserId { get; private set; }

    public string? AnswerReasonCode { get; private set; }

    public string? AnswerNote { get; private set; }

    public static MatchmakerProposal Present(MatchmakerAssignment assignment, ProposalDraft draft, DateTimeOffset now) => new()
    {
        AssignmentId = assignment.Id,
        MemberUserId = assignment.MemberUserId,
        CandidateUserId = draft.CandidateUserId,
        MatchmakerUserId = assignment.MatchmakerUserId,
        TenantId = assignment.TenantId,
        BranchId = assignment.BranchId,
        Reason = draft.Reason,
        Status = MatchmakerProposalStatus.Presented,
        PresentedOn = now,
        ExpiresOn = now + ProposalRules.Validity
    };

    public bool IsOpen(DateTimeOffset now) => Status == MatchmakerProposalStatus.Presented && ExpiresOn > now;

    public MatchmakerProposalStatus ReadStatus(DateTimeOffset now) =>
        Status == MatchmakerProposalStatus.Presented && !IsOpen(now) ? MatchmakerProposalStatus.Expired : Status;

    public void Answer(ProposalAnswer answer, DateTimeOffset now)
    {
        EnsureOpen(now);
        Status = answer.IsInterested ? MatchmakerProposalStatus.Interested : MatchmakerProposalStatus.NotInterested;
        (AnsweredOn, AnsweredByUserId, AnswerReasonCode, AnswerNote) = (now, answer.ActorUserId, answer.IsInterested ? null : answer.ReasonCode, answer.Note);
    }

    public void Withdraw(DateTimeOffset now)
    {
        EnsureOpen(now);
        Status = MatchmakerProposalStatus.Withdrawn;
    }

    public void Close(DateTimeOffset now) => Status = IsOpen(now) ? MatchmakerProposalStatus.Withdrawn : MatchmakerProposalStatus.Expired;

    private void EnsureOpen(DateTimeOffset now)
    {
        if (!IsOpen(now)) throw MatchmakerErrors.ProposalClosed();
    }
}
