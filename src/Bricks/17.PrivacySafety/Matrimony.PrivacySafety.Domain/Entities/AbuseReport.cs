using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class AbuseReport : Entity
{
    private AbuseReport()
    {
    }

    public AbuseReportStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static AbuseReport Create() => new()
    {
        Status = AbuseReportStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = AbuseReportStatus.Active;

    public void Archive() => Status = AbuseReportStatus.Archived;
}
