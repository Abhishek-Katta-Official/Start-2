using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matchmaker.BusinessLogicServices.Mappers;

public static class MatchmakerRecordMapper
{
    public const string UnavailableName = "This profile is not available";
    public const string UnknownName = "Unknown";

    public static MatchmakerAssignmentResponse MapToResponse(this MatchmakerAssignment assignment, IReadOnlyDictionary<Guid, MatchmakerStaff> matchmakers)
    {
        var matchmaker = matchmakers.GetValueOrDefault(assignment.MatchmakerId);
        return new(assignment.Id, assignment.MatchmakerId, matchmaker?.DisplayName ?? UnknownName, matchmaker?.Languages ?? string.Empty, matchmaker?.YearsOfExperience ?? 0, assignment.AssignedOn, assignment.EndedOn, assignment.EndReason, assignment.ChangeRequestedOn);
    }

    public static MatchmakerPermissionResponse MapToResponse(this MatchmakerDelegation delegation, IReadOnlyDictionary<Guid, string> names) =>
        new(delegation.Id, delegation.ListActions(), delegation.Method.ToString(), delegation.Note, delegation.GrantedByUserId == delegation.MemberUserId ? null : names.GetValueOrDefault(delegation.GrantedByUserId), delegation.GrantedOn, delegation.ExpiresOn);

    public static MatchmakerProposalResponse MapToResponse(this MatchmakerProposal proposal, MatchProfileSnapshot? candidate, Guid? profileId, DateTimeOffset now) =>
        new(proposal.Id, proposal.CandidateUserId, candidate is null ? null : profileId, candidate?.DisplayName ?? UnavailableName, candidate?.Age, candidate?.City, candidate?.HighestEducation, candidate?.Occupation, candidate is not null, candidate is null ? string.Empty : proposal.Reason, proposal.ReadStatus(now).ToString(), proposal.PresentedOn, proposal.ExpiresOn, proposal.AnsweredOn, ProposalAnswerReasons.FindTitle(proposal.AnswerReasonCode), proposal.AnswerNote);

    public static MatchmakerActivityResponse MapToResponse(this MatchmakerActivity activity, MatchmakerMemberFile file) =>
        new(activity.Id, activity.Action, MatchmakerActivityActions.DescribeTitle(activity.Action), activity.ActorUserId is { } actor ? file.Names.GetValueOrDefault(actor) : null, activity.TargetUserId, activity.TargetUserId is { } target ? file.Candidates.GetValueOrDefault(target)?.DisplayName : null, activity.OccurredOn);
}
