using Matrimony.Preferences.Domain.Criteria;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PartnerPreference : AuditableEntity, IChangeTracked
{
    private PartnerPreference()
    {
    }

    public Guid OwnerUserId { get; private set; }

    Guid IChangeTracked.HistorySubjectUserId => OwnerUserId;

    public PartnerCriteria Criteria { get; private set; } = PartnerCriteria.Empty;

    public static PartnerPreference Create(Guid ownerUserId) => new() { OwnerUserId = ownerUserId };

    public void Update(PartnerCriteria criteria) => Criteria = PartnerCriteriaRules.EnsureValid(criteria).Normalized();
}
