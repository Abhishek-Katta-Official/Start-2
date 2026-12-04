namespace Matrimony.Search.Domain.Rules;

public static class CandidateDiscoverability
{
    public const string PublishedStatus = "Published";

    public static readonly IReadOnlyList<string> HiddenMemberStatuses = ["Inactive", "Suspended", "ClosureRequested", "DeletionRequested", "Closed", "Merged"];

    public static bool IsDiscoverable(string profileStatus, string? memberStatus) =>
        profileStatus == PublishedStatus && !IsMemberHidden(memberStatus);

    public static bool IsMemberHidden(string? memberStatus) => memberStatus is not null && HiddenMemberStatuses.Contains(memberStatus);
}
