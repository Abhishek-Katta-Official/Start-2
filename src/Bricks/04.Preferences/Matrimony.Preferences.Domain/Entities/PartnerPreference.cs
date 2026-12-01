using Matrimony.Preferences.Domain.Criteria;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PartnerPreference : AuditableEntity
{
    private PartnerPreference()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public PartnerCriteria Criteria { get; private set; } = PartnerCriteria.Empty;

    public static PartnerPreference Create(Guid ownerUserId) => new() { OwnerUserId = ownerUserId };

    public void Update(PartnerCriteria criteria) => Criteria = PartnerCriteriaRules.EnsureValid(criteria).Normalized();
}
