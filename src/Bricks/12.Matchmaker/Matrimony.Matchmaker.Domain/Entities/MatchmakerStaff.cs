using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Entities;

public sealed class MatchmakerStaff : AuditableEntity, ITenantScoped
{
    private MatchmakerStaff()
    {
    }

    public Guid TenantId { get; private set; }

    public MatchmakerStaffStatus Status { get; private set; }

    public static MatchmakerStaff Create() => new()
    {
        Status = MatchmakerStaffStatus.Pending
    };

    public void Activate() => Status = MatchmakerStaffStatus.Active;

    public void Archive() => Status = MatchmakerStaffStatus.Archived;
}
