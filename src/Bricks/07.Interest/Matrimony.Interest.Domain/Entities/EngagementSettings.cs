using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Entities;

public sealed class EngagementSettings : AuditableEntity
{
    private EngagementSettings()
    {
    }

    public int InterestExpiryDays { get; private set; }

    public int CoolingOffDays { get; private set; }

    public int FreeDailyInterestLimit { get; private set; }

    public int PaidDailyInterestLimit { get; private set; }

    public static EngagementSettings CreateDefault() =>
        new() { InterestExpiryDays = 30, CoolingOffDays = 30, FreeDailyInterestLimit = 5, PaidDailyInterestLimit = 10 };

    public int DailyLimitFor(bool hasPaidPlan) => hasPaidPlan ? PaidDailyInterestLimit : FreeDailyInterestLimit;

    public void Update(int interestExpiryDays, int coolingOffDays, int freeDailyInterestLimit, int paidDailyInterestLimit)
    {
        InterestExpiryDays = EngagementSettingsRules.EnsureBetween(interestExpiryDays, 1, 365, "Interest expiry days");
        CoolingOffDays = EngagementSettingsRules.EnsureBetween(coolingOffDays, 0, 365, "Cooling-off days");
        FreeDailyInterestLimit = EngagementSettingsRules.EnsureBetween(freeDailyInterestLimit, 0, 1000, "Free daily interest limit");
        PaidDailyInterestLimit = EngagementSettingsRules.EnsureBetween(paidDailyInterestLimit, 1, 1000, "Paid daily interest limit");
    }
}
