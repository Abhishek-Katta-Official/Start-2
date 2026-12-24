using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class ProposalWriter(IMatchmakerAssignmentRepository assignments, IMatchmakerProposalRepository proposals, CandidateGuard candidates, MatchmakerRecorder recorder, MatchmakerCommitter committer)
{
    public Task PresentAsync(MatchmakerServiceActor staff, ProposalDraft draft, CancellationToken cancellationToken) =>
        committer.RunAsync(async () =>
        {
            var assignment = await assignments.RequireServedByAsync(staff, cancellationToken);
            await candidates.EnsureSuitableAsync(staff, draft.CandidateUserId, cancellationToken);
            await CloseEarlierAsync(draft, assignment, cancellationToken);
            Present(assignment, draft);
        }, cancellationToken);

    public Task AnswerAsync(MatchmakerServiceActor actor, Guid proposalId, ProposalAnswer answer, CancellationToken cancellationToken) =>
        committer.RunAsync(async () =>
        {
            var proposal = await RequireAsync(actor.MemberUserId, proposalId, cancellationToken);
            proposal.Answer(answer, recorder.Now);
            var assignment = await assignments.FindActiveAsync(actor.MemberUserId, cancellationToken) ?? throw MatchmakerErrors.ProposalClosed();
            recorder.Record(assignment, answer.IsInterested ? MatchmakerActivityActions.ProposalInterested : MatchmakerActivityActions.ProposalNotInterested, actor.UserId, proposal.CandidateUserId);
            recorder.Raise(MatchmakerEventTypes.ProposalAnswered, assignment, actor.UserId, proposal.Id);
        }, cancellationToken);

    public Task WithdrawAsync(MatchmakerServiceActor staff, Guid proposalId, CancellationToken cancellationToken) =>
        committer.RunAsync(async () =>
        {
            var assignment = await assignments.RequireServedByAsync(staff, cancellationToken);
            var proposal = await RequireAsync(staff.MemberUserId, proposalId, cancellationToken);
            proposal.Withdraw(recorder.Now);
            recorder.Record(assignment, MatchmakerActivityActions.ProposalWithdrawn, staff.UserId, proposal.CandidateUserId);
        }, cancellationToken);

    private void Present(MatchmakerAssignment assignment, ProposalDraft draft)
    {
        var proposal = proposals.Add(MatchmakerProposal.Present(assignment, draft, recorder.Now));
        assignment.MarkServed(recorder.Now);
        recorder.Record(assignment, MatchmakerActivityActions.ProposalPresented, assignment.MatchmakerUserId, draft.CandidateUserId);
        recorder.Raise(MatchmakerEventTypes.ProposalPresented, assignment, assignment.MatchmakerUserId, proposal.Id);
    }

    private async Task CloseEarlierAsync(ProposalDraft draft, MatchmakerAssignment assignment, CancellationToken cancellationToken)
    {
        var earlier = (await proposals.ListPresentedAsync(assignment.MemberUserId, cancellationToken)).FirstOrDefault(proposal => proposal.CandidateUserId == draft.CandidateUserId);
        if (earlier?.IsOpen(recorder.Now) == true) throw MatchmakerErrors.ProposalOpen();
        earlier?.Close(recorder.Now);
    }

    private async Task<MatchmakerProposal> RequireAsync(Guid memberUserId, Guid proposalId, CancellationToken cancellationToken) =>
        await proposals.FindAsync(memberUserId, proposalId, cancellationToken) ?? throw MatchmakerErrors.NotFound();
}
