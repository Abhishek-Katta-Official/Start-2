namespace Matrimony.Matchmaker.Domain.Rules;

public static class MatchmakerActivityActions
{
    public const string Assigned = "assignment.assigned";
    public const string AssignmentEnded = "assignment.ended";
    public const string ChangeRequested = "assignment.change_requested";
    public const string PermissionGiven = "permission.given";
    public const string PermissionRecorded = "permission.recorded";
    public const string PermissionWithdrawn = "permission.withdrawn";
    public const string ProposalPresented = "proposal.presented";
    public const string ProposalInterested = "proposal.interested";
    public const string ProposalNotInterested = "proposal.not_interested";
    public const string ProposalWithdrawn = "proposal.withdrawn";
    public const string CapacityChanged = "capacity.changed";
    public const string RecordAdded = "record.added";
    public const string RecordChanged = "record.changed";
    public const string RecordPaused = "record.paused";
    public const string RecordResumed = "record.resumed";
    public const string RecordArchived = "record.archived";
    public const string InterestSent = "interest.sent";
    public const string InterestAccepted = "interest.accepted";
    public const string InterestDeclined = "interest.declined";
    public const string InterestWithdrawn = "interest.withdrawn";
    public const string InterestReminded = "interest.reminded";
    public const string InformationRequested = "interest.information_requested";
    public const string InformationSent = "interest.information_sent";
    public const string ConnectionClosed = "interest.connection_closed";
    public const string ShortlistAdded = "shortlist.added";
    public const string ShortlistRemoved = "shortlist.removed";

    private static readonly IReadOnlyDictionary<string, string> Titles = new Dictionary<string, string>
    {
        [Assigned] = "Matchmaker assigned",
        [AssignmentEnded] = "Matchmaker's service ended",
        [ChangeRequested] = "Asked for another matchmaker",
        [PermissionGiven] = "Permission given",
        [PermissionRecorded] = "Permission recorded by the matchmaker",
        [PermissionWithdrawn] = "Permission withdrawn",
        [ProposalPresented] = "Match proposed",
        [ProposalInterested] = "Interested in a proposed match",
        [ProposalNotInterested] = "Not interested in a proposed match",
        [ProposalWithdrawn] = "Proposed match taken back",
        [CapacityChanged] = "Caseload limit changed",
        [RecordAdded] = "Matchmaker added to the branch",
        [RecordChanged] = "Matchmaker details changed",
        [RecordPaused] = "Matchmaker paused",
        [RecordResumed] = "Matchmaker takes new members again",
        [RecordArchived] = "Matchmaker archived",
        [InterestSent] = "Interest sent",
        [InterestAccepted] = "Interest accepted",
        [InterestDeclined] = "Interest declined",
        [InterestWithdrawn] = "Interest withdrawn",
        [InterestReminded] = "Reminder sent",
        [InformationRequested] = "More information requested",
        [InformationSent] = "Information sent",
        [ConnectionClosed] = "Connection closed",
        [ShortlistAdded] = "Profile added to the shortlist",
        [ShortlistRemoved] = "Profile removed from the shortlist",
    };

    public static IReadOnlyCollection<string> All => Titles.Keys.ToList();

    public static string DescribeTitle(string action) => Titles.GetValueOrDefault(action, action);
}
