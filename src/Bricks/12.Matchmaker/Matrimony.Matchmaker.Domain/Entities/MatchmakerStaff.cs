using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Domain.Entities;

public sealed class MatchmakerStaff : Entity
{
    private MatchmakerStaff()
    {
    }

    public MatchmakerStaffStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static MatchmakerStaff Create() => new()
    {
        Status = MatchmakerStaffStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = MatchmakerStaffStatus.Active;

    public void Archive() => Status = MatchmakerStaffStatus.Archived;
}
