using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Rules;

namespace Matrimony.Matchmaker.BusinessLogicServices.Mappers;

public static class MatchmakerMemberFileMapper
{
    public static MatchmakerServiceResponse MapToService(this MatchmakerMemberFile file) =>
        new(
            file.Records.ActiveAssignment?.MapToResponse(file.Matchmakers),
            file.Permission?.MapToResponse(file.Names),
            MatchmakerOptionMapper.MapToActionOptions(),
            DelegationRules.DayOptions,
            MatchmakerOptionMapper.MapToAnswerReasons(),
            file.MapToProposals(),
            file.MapToActivity(),
            file.MapToPastAssignments());

    public static DeskMemberDetailResponse MapToDeskDetail(this MatchmakerMemberFile file, DeskCase desk) =>
        new(
            desk.Assignment.MapToDeskMember(file.Matchmakers, file.Names, file.Permission, file.Records.Proposals.Count(proposal => proposal.IsOpen(file.ReadOn)), !desk.IsMine),
            desk.IsMine,
            desk.HoldsRecording && DelegationRules.CanStaffRecord(file.Records.LatestDelegation),
            file.Permission?.MapToResponse(file.Names),
            MatchmakerOptionMapper.MapToActionOptions(),
            DelegationRules.DayOptions,
            file.MapToProposals(),
            file.MapToActivity(),
            file.MapToPastAssignments());

    public static DeskMemberResponse MapToDeskMember(this MatchmakerAssignment assignment, IReadOnlyDictionary<Guid, MatchmakerStaff> matchmakers, IReadOnlyDictionary<Guid, string> names, MatchmakerDelegation? permission, int openProposalCount, bool showsChangeReason) =>
        new(
            assignment.MemberUserId,
            names.GetValueOrDefault(assignment.MemberUserId, MatchmakerRecordMapper.UnknownName),
            assignment.MatchmakerId,
            matchmakers.GetValueOrDefault(assignment.MatchmakerId)?.DisplayName ?? MatchmakerRecordMapper.UnknownName,
            assignment.AssignedOn,
            permission?.ListActions() ?? [],
            permission?.ExpiresOn,
            openProposalCount,
            assignment.ChangeRequestedOn,
            showsChangeReason ? assignment.ChangeRequestReason : null);

    private static IReadOnlyList<MatchmakerProposalResponse> MapToProposals(this MatchmakerMemberFile file) =>
        file.Records.Proposals.Select(proposal => proposal.MapToResponse(file.Candidates.GetValueOrDefault(proposal.CandidateUserId), file.FindProfileId(proposal.CandidateUserId), file.ReadOn)).ToList();

    private static IReadOnlyList<MatchmakerActivityResponse> MapToActivity(this MatchmakerMemberFile file) =>
        file.Records.Activities.Select(activity => activity.MapToResponse(file)).ToList();

    private static IReadOnlyList<MatchmakerAssignmentResponse> MapToPastAssignments(this MatchmakerMemberFile file) =>
        file.Records.Assignments.Where(assignment => !assignment.IsActive).Select(assignment => assignment.MapToResponse(file.Matchmakers)).ToList();
}
