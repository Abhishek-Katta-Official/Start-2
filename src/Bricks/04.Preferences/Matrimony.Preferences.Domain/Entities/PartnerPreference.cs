using Matrimony.Preferences.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PartnerPreference : AuditableEntity
{
    private PartnerPreference()
    {
    }

    public PartnerPreferenceStatus Status { get; private set; }

    public static PartnerPreference Create() => new()
    {
        Status = PartnerPreferenceStatus.Pending
    };

    public void Activate() => Status = PartnerPreferenceStatus.Active;

    public void Archive() => Status = PartnerPreferenceStatus.Archived;
}
