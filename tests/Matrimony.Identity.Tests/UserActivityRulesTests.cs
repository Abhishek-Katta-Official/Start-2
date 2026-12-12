using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Rules;

namespace Matrimony.Identity.Tests;

public sealed class UserActivityRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void RecordsTheFirstActivity()
    {
        Assert.True(UserActivityRules.ShouldRecord(null, Now));
    }

    [Fact]
    public void SkipsActivityWithinFifteenMinutes()
    {
        Assert.False(UserActivityRules.ShouldRecord(Now.AddMinutes(-14), Now));
    }

    [Fact]
    public void RecordsActivityAfterFifteenMinutes()
    {
        Assert.True(UserActivityRules.ShouldRecord(Now.AddMinutes(-15), Now));
    }

    [Fact]
    public void SignInSetsLastActiveOn()
    {
        var user = UserAccount.Register("+919876543210");
        user.RecordSignIn(Now);

        Assert.Equal(Now, user.LastActiveOn);
    }

    [Fact]
    public void RefreshActivityIsThrottledToOnceEveryFifteenMinutes()
    {
        var user = UserAccount.Register("+919876543210");
        user.RecordSignIn(Now);
        user.RecordActivity(Now.AddMinutes(10));
        Assert.Equal(Now, user.LastActiveOn);
        user.RecordActivity(Now.AddMinutes(16));

        Assert.Equal(Now.AddMinutes(16), user.LastActiveOn);
    }

    [Fact]
    public void ANewAccountHasNoActivity()
    {
        Assert.Null(UserAccount.Register("+919876543210").LastActiveOn);
    }
}
