using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.BusinessLogicServices.Mappers;

public static class MatchmakerRequestMapper
{
    public static DelegationGrant MapToGrant(this GrantPermissionRequest request, Guid actorUserId) =>
        new(DelegatedActionCatalogue.Require(request.Actions), DelegationRules.RequireDays(request.Days), DelegationMethod.Online, null, actorUserId);

    public static DelegationGrant MapToGrant(this RecordPermissionRequest request, Guid staffUserId) =>
        new(DelegatedActionCatalogue.Require(request.Actions), DelegationRules.RequireDays(request.Days), DelegationRules.RequireStaffMethod(request.Method), MatchmakerText.RequireNote(request.Note), staffUserId);

    public static ProposalDraft MapToDraft(this ProposeCandidateRequest request) =>
        new(request.CandidateUserId, MatchmakerText.RequireReason(request.Reason, MatchmakerText.ProposalMinimum));

    public static ProposalAnswer MapToAnswer(this AnswerProposalRequest request, Guid actorUserId) =>
        new(actorUserId, request.IsInterested ?? throw MatchmakerErrors.Invalid("answer_required", "Say whether you are interested."), ProposalAnswerReasons.Read(request.ReasonCode), MatchmakerText.ReadNote(request.Note));

    public static AssignmentOrder MapToRepairOrder(this AssistedMember member) =>
        new(member.MemberUserId, member.BranchId ?? Guid.Empty, member.MatchmakerId, null, AssignmentReasons.Repaired, AssignmentReasons.Repaired);

    public static AssignmentOrder MapToOrder(this MatchmakerAssignmentCommand command)
    {
        var isChosenByMember = command.ActorUserId == command.MemberUserId;
        return new AssignmentOrder(command.MemberUserId, command.BranchId, command.MatchmakerId, command.ActorUserId, isChosenByMember ? AssignmentReasons.ChosenByMember : AssignmentReasons.ChosenByBureau, isChosenByMember ? AssignmentReasons.ReplacedByMember : AssignmentReasons.ReplacedByBureau);
    }

    public static AssignmentOrder MapToOrder(this AssignMatchmakerRequest request, MatchmakerServiceActor staff, Guid? branchId)
    {
        var reason = MatchmakerText.RequireReason(request.Reason, MatchmakerText.ShortMinimum);
        return new AssignmentOrder(staff.MemberUserId, branchId ?? Guid.Empty, request.MatchmakerId, staff.UserId, reason, reason);
    }
}
