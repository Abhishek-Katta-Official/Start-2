using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed class VerificationDecisionMaker(IVerificationCaseRepository cases, IVerificationRecordRepository records, VerificationRequester requester, VerificationCaseCloser closer, VerificationRecorder recorder)
{
    public async Task DecideAsync(VerificationCaseFile file, VerificationOutcome outcome, CancellationToken cancellationToken)
    {
        ReviewerRules.EnsureAssigned(file.Case, outcome.ReviewerUserId);
        ReviewerRules.EnsureIndependent(file.Case, file.Evidence, outcome.ReviewerUserId);
        records.Add(VerificationReview.Record(file.Case.Id, file.OpenAppeal is null ? VerificationReviewStage.Review : VerificationReviewStage.Appeal, outcome));
        recorder.Audit(file.Case, outcome.ReviewerUserId, VerificationAuditActions.Decided, code: outcome.Decision.ToString());
        await ApplyAsync(file, outcome, cancellationToken);
    }

    private Task ApplyAsync(VerificationCaseFile file, VerificationOutcome outcome, CancellationToken cancellationToken) => outcome.Decision switch
    {
        VerificationDecision.Approve => ApproveAsync(file, outcome, cancellationToken),
        VerificationDecision.RequestMoreInformation => AskForMoreAsync(file.Case, outcome),
        VerificationDecision.Reject => RefuseAsync(file, VerificationCaseStatus.Rejected, outcome),
        _ => RefuseAsync(file, VerificationCaseStatus.Inconclusive, outcome),
    };

    private async Task ApproveAsync(VerificationCaseFile file, VerificationOutcome outcome, CancellationToken cancellationToken)
    {
        ReviewerRules.EnsureEvidenceOpened(file.Evidence, file.OpenedEvidenceIds);
        await requester.EnsureClaimUnchangedAsync(file.Case, cancellationToken);
        await ReplaceEarlierAsync(file.Case, cancellationToken);
        Conclude(file, VerificationCaseStatus.Verified, outcome);
        recorder.Raise(VerificationEventTypes.Approved, file.Case);
    }

    private Task AskForMoreAsync(VerificationCase item, VerificationOutcome outcome)
    {
        item.AskForMore(VerificationReasonCodes.RequireForReviewers(outcome.ReasonCode));
        recorder.Raise(VerificationEventTypes.MoreInformationRequested, item);
        return Task.CompletedTask;
    }

    private Task RefuseAsync(VerificationCaseFile file, VerificationCaseStatus status, VerificationOutcome outcome)
    {
        VerificationReasonCodes.RequireForReviewers(outcome.ReasonCode);
        Conclude(file, status, outcome);
        recorder.Raise(file.OpenAppeal is null ? VerificationEventTypes.NotApproved : VerificationEventTypes.AppealUpheld, file.Case);
        return Task.CompletedTask;
    }

    private void Conclude(VerificationCaseFile file, VerificationCaseStatus status, VerificationOutcome outcome)
    {
        var type = VerificationTypeCatalogue.Require(file.Case.TypeCode);
        file.Case.Decide(status, outcome, status == VerificationCaseStatus.Verified ? type.ValidUntil(outcome.DecidedOn) : null);
        file.OpenAppeal?.Close(status == VerificationCaseStatus.Verified ? VerificationAppealStatus.Overturned : VerificationAppealStatus.Upheld, outcome.ReviewerUserId, outcome.DecidedOn);
        records.Add(VerificationResult.Publish(file.Case, type, outcome.DecidedOn));
    }

    private async Task ReplaceEarlierAsync(VerificationCase item, CancellationToken cancellationToken)
    {
        var earlier = (await cases.ListByMemberAsync(item.MemberUserId, cancellationToken)).Where(other => other.Id != item.Id && other.TypeCode == item.TypeCode && other.Status == VerificationCaseStatus.Verified);
        foreach (var other in earlier) closer.Expire(other, VerificationReasonCodes.Renewed, null);
    }

    public static VerificationOutcome Read(Guid reviewerUserId, VerificationDecision decision, string? reasonCode, string? notes, DateTimeOffset now) =>
        new(decision, reviewerUserId, decision == VerificationDecision.Approve ? null : reasonCode.TrimToNull(), LimitNotes(notes.TrimToNull()), now);

    private static string? LimitNotes(string? notes) => notes is { Length: > 1000 } ? throw VerificationErrors.Invalid("notes_too_long", "Keep notes under 1,000 characters.") : notes;
}
