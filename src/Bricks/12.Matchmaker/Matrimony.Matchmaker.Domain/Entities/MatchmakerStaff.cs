using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Entities;

public sealed class MatchmakerStaff : AuditableEntity, ITenantScoped
{
    private MatchmakerStaff()
    {
    }

    public Guid TenantId { get; private set; }

    public Guid BranchId { get; private set; }

    public Guid UserId { get; private set; }

    public string DisplayName { get; private set; } = string.Empty;

    public string Languages { get; private set; } = string.Empty;

    public int YearsOfExperience { get; private set; }

    public MatchmakerStaffStatus Status { get; private set; }

    public int CapacityLimit { get; private set; } = CapacityRules.Default;

    public int AssignmentRevision { get; private set; }

    public int Revision { get; private set; }

    public bool IsActive => Status == MatchmakerStaffStatus.Active;

    public bool IsServing => Status is MatchmakerStaffStatus.Active or MatchmakerStaffStatus.Paused;

    public static MatchmakerStaff Hire(Guid tenantId, Guid branchId, Guid userId, string displayName) => new()
    {
        TenantId = tenantId,
        BranchId = branchId,
        UserId = userId,
        DisplayName = displayName,
        Status = MatchmakerStaffStatus.Active
    };

    public void Describe(MatchmakerDetails details) =>
        (DisplayName, Languages, YearsOfExperience, Revision) = (details.DisplayName, details.Languages, details.YearsOfExperience, Revision + 1);

    public void Apply(MatchmakerAction action) => (Status, Revision) = (MatchmakerRecordRules.Resolve(Status, action), Revision + 1);

    public void EnsureRevision(int expectedRevision)
    {
        if (Revision != expectedRevision) throw MatchmakerErrors.Conflict("Someone else changed this matchmaker. Check the latest details and try again.");
    }

    public void ChangeCapacity(int limit) => CapacityLimit = CapacityRules.Require(limit);

    public void EnsureRoom(int activeCount)
    {
        if (!CapacityRules.HasRoom(activeCount, CapacityLimit)) throw MatchmakerErrors.CapacityReached();
    }

    public void TakeCase() => AssignmentRevision++;
}
