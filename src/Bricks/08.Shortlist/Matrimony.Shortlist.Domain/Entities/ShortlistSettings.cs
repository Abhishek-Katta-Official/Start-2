using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistSettings : AuditableEntity
{
    private ShortlistSettings()
    {
    }

    public int FreeLimit { get; private set; }

    public int PaidLimit { get; private set; }

    public static ShortlistSettings CreateDefault() => new() { FreeLimit = 20, PaidLimit = 200 };

    public int LimitFor(bool hasPaidPlan) => hasPaidPlan ? PaidLimit : FreeLimit;

    public void Update(int freeLimit, int paidLimit)
    {
        FreeLimit = ShortlistRules.EnsureValidLimit(freeLimit, "Free shortlist limit");
        PaidLimit = ShortlistRules.EnsureValidLimit(paidLimit, "Paid shortlist limit");
    }
}
