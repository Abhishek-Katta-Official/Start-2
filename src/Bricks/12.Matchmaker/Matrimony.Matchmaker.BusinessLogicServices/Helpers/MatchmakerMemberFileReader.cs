using Matrimony.Matchmaker.Domain.Repositories;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class MatchmakerMemberFileReader(IMatchmakerStaffRepository staff, IMatchmakerAssignmentRepository assignments, IMatchmakerDelegationRepository delegations, IMatchmakerProposalRepository proposals, IMatchmakerActivityRepository activities, CandidateDirectory candidates, MatchmakerPeople people, TimeProvider timeProvider)
{
    public const int HistorySize = 50;

    public async Task<MatchmakerMemberFile> ReadAsync(Guid memberUserId, Guid? tenantId, CancellationToken cancellationToken)
    {
        var records = await ReadRecordsAsync(memberUserId, tenantId, cancellationToken);
        var matchmakers = await staff.ListInAnyTenantAsync(records.Assignments.Select(assignment => assignment.MatchmakerId).Distinct().ToList(), cancellationToken);
        var available = await candidates.ListAvailableAsync(memberUserId, records.ListCandidateIds(), cancellationToken);
        var names = await people.ListNamesAsync(records.ListPeopleIds(), cancellationToken);
        return new MatchmakerMemberFile(records, matchmakers.ToDictionary(matchmaker => matchmaker.Id), available, names, timeProvider.GetUtcNow()) { ProfileIds = await candidates.ListProfileIdsAsync(available.Keys, cancellationToken) };
    }

    private async Task<MatchmakerMemberRecords> ReadRecordsAsync(Guid memberUserId, Guid? tenantId, CancellationToken cancellationToken) =>
        new(
            memberUserId,
            (await assignments.ListByMemberAsync(memberUserId, cancellationToken)).Where(assignment => tenantId is null || assignment.TenantId == tenantId).ToList(),
            await delegations.ReadLatestAsync(memberUserId, cancellationToken),
            await proposals.ListLatestAsync(memberUserId, tenantId, HistorySize, cancellationToken),
            await activities.ListLatestAsync(memberUserId, tenantId, HistorySize, cancellationToken));
}
