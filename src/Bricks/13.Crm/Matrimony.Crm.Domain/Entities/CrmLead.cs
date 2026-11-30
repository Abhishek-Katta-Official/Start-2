using Matrimony.Crm.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Crm.Domain.Entities;

public sealed class CrmLead : Entity
{
    private CrmLead()
    {
    }

    public CrmLeadStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static CrmLead Create() => new()
    {
        Status = CrmLeadStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = CrmLeadStatus.Active;

    public void Archive() => Status = CrmLeadStatus.Archived;
}
