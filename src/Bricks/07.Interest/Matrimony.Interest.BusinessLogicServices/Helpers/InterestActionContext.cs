using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Values;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed record InterestActionContext(InterestRequest Interest, EffectiveInterestPolicy Policy, InterestChange Change)
{
    public InterestPolicySettings Settings => Policy.Settings;
}
