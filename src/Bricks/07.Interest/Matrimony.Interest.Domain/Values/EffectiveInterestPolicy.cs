namespace Matrimony.Interest.Domain.Values;

public sealed record EffectiveInterestPolicy(InterestPolicySettings Settings, string Version)
{
    public static EffectiveInterestPolicy Default => new(InterestPolicySettings.Default, "P0.T0.B0");
}
