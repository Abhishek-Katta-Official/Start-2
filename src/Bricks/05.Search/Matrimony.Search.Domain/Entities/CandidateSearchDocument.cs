using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.Domain.Entities;

public sealed class CandidateSearchDocument : AuditableEntity
{
    public const int CurrentProjectionVersion = 1;

    public const string RemovedStatus = "Removed";

    private CandidateSearchDocument()
    {
    }

    public Guid CandidateUserId { get; private set; }

    public Guid? ProfileId { get; private set; }

    public string ProfileNumber { get; private set; } = string.Empty;

    public string ProfileStatus { get; private set; } = RemovedStatus;

    public string? MemberStatus { get; private set; }

    public Guid? TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public bool IsDiscoverable { get; private set; }

    public string DisplayName { get; private set; } = string.Empty;

    public string Initials { get; private set; } = string.Empty;

    public CandidateFacts Facts { get; private set; } = CandidateFacts.Empty;

    public int SourceVersion { get; private set; }

    public DateTimeOffset JoinedOn { get; private set; }

    public DateTimeOffset ProfileUpdatedOn { get; private set; }

    public DateTimeOffset IndexedOn { get; private set; }

    public int ProjectionVersion { get; private set; }

    public DateTimeOffset? LastActiveOn { get; private set; }

    public ActivityAudience? ActivityAudience { get; private set; }

    public string? VerifiedTypeCodes { get; private set; }

    public static CandidateSearchDocument Create(Guid candidateUserId) => new() { CandidateUserId = candidateUserId };

    public void Apply(CandidateIndexEntry entry, DateTimeOffset now)
    {
        (ProfileId, ProfileNumber, ProfileStatus, MemberStatus, TenantId, BranchId, DisplayName, Initials) =
            (entry.ProfileId, entry.ProfileNumber, entry.ProfileStatus, entry.MemberStatus, entry.TenantId, entry.BranchId, entry.DisplayName, entry.Initials);
        (Facts, SourceVersion, JoinedOn, ProfileUpdatedOn, IndexedOn, ProjectionVersion) =
            (entry.Facts, entry.SourceVersion, entry.JoinedOn, entry.ProfileUpdatedOn, now, CurrentProjectionVersion);
        IsDiscoverable = CandidateDiscoverability.IsDiscoverable(ProfileStatus, MemberStatus);
    }

    public bool ApplyActivity(DateTimeOffset? lastActiveOn, ActivityAudience? audience)
    {
        var isChanged = LastActiveOn != lastActiveOn || ActivityAudience != audience;
        (LastActiveOn, ActivityAudience) = (lastActiveOn, audience);
        return isChanged;
    }

    public void ApplyVerification(IEnumerable<string> typeCodes) => VerifiedTypeCodes = VerifiedTypeList.Write(typeCodes);

    public void Withdraw(DateTimeOffset now) =>
        (ProfileStatus, IsDiscoverable, IndexedOn, ProjectionVersion) = (RemovedStatus, false, now, CurrentProjectionVersion);
}
