using Matrimony.Preferences.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PartnerPreference : Entity
{
    private PartnerPreference()
    {
    }

    public PartnerPreferenceStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static PartnerPreference Create() => new()
    {
        Status = PartnerPreferenceStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = PartnerPreferenceStatus.Active;

    public void Archive() => Status = PartnerPreferenceStatus.Archived;
}
