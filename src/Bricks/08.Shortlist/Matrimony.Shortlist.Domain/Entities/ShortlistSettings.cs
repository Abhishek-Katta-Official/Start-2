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

    public int MaxShortlists { get; private set; } = ShortlistListRules.DefaultMaxShortlists;

    public static ShortlistSettings CreateDefault() => new() { FreeLimit = 20, PaidLimit = 200, MaxShortlists = ShortlistListRules.DefaultMaxShortlists };

    public int LimitFor(bool hasPaidPlan) => hasPaidPlan ? PaidLimit : FreeLimit;

    public void Update(int freeLimit, int paidLimit, int? maxShortlists)
    {
        FreeLimit = ShortlistRules.EnsureValidLimit(freeLimit, "Free shortlist limit");
        PaidLimit = ShortlistRules.EnsureValidLimit(paidLimit, "Paid shortlist limit");
        MaxShortlists = ShortlistListRules.EnsureValidMaximum(maxShortlists ?? MaxShortlists);
    }
}
