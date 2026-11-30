using Matrimony.Reporting.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Reporting.Domain.Entities;

public sealed class ReportDefinition : AuditableEntity
{
    private ReportDefinition()
    {
    }

    public ReportDefinitionStatus Status { get; private set; }

    public static ReportDefinition Create() => new()
    {
        Status = ReportDefinitionStatus.Pending
    };

    public void Activate() => Status = ReportDefinitionStatus.Active;

    public void Archive() => Status = ReportDefinitionStatus.Archived;
}
