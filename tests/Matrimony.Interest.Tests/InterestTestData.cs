using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Interest.Tests;

public static class InterestTestData
{
    public static readonly Guid Sender = Guid.Parse("00000000-0000-0000-0000-00000000000a");

    public static readonly Guid Receiver = Guid.Parse("00000000-0000-0000-0000-00000000000b");

    public static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    public static InterestChange By(Guid memberUserId, DateTimeOffset? at = null) => new(InterestActor.Self(memberUserId), at ?? Now);

    public static InterestRequest Send(string? message = "  Hello, I liked your profile.  ", InterestPolicySettings? settings = null) =>
        InterestRequest.Send(new InterestOpening("INT-000001", Receiver, message, MemberPlacement.None, new EffectiveInterestPolicy(settings ?? InterestPolicySettings.Default, "P1.T0.B0"), null), By(Sender));
}
