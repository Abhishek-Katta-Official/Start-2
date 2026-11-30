using Matrimony.Matchmaker.Domain.Enums;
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

    public bool IsActive => Status == MatchmakerStaffStatus.Active;

    public void Activate() => Status = MatchmakerStaffStatus.Active;

    public void Archive() => Status = MatchmakerStaffStatus.Archived;
}
