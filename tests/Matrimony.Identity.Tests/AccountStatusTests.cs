using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Tests;

public sealed class AccountStatusTests
{
    private static readonly AccountLockoutPolicy Policy = new(5, TimeSpan.FromMinutes(15));

    [Fact]
    public void LocksAfterTheMaximumFailedAttemptsAndUnlocksWhenTheLockExpires()
    {
        var now = DateTimeOffset.UtcNow;
        var user = FailRepeatedly(now, 5);

        Assert.Equal(UserAccountStatus.Locked, user.Status);
        Assert.False(user.CanSignInNow(now.AddMinutes(10)));
        Assert.True(user.CanSignInNow(now.AddMinutes(16)));
    }

    private static UserAccount FailRepeatedly(DateTimeOffset now, int attempts)
    {
        var user = UserAccount.Register("+919876543210");
        foreach (var _ in Enumerable.Range(0, attempts))
        {
            user.RecordFailedSignIn(now, Policy);
        }

        return user;
    }

    [Fact]
    public void RefusesTransitionsThatTheStateMachineDoesNotAllow()
    {
        var error = Assert.Throws<BusinessRuleException>(() => AccountStatusRules.Apply(UserAccountStatus.Active, AccountAction.Unlock));

        Assert.Equal("identity.invalid_transition", error.Code);
        Assert.Equal(UserAccountStatus.Active, AccountStatusRules.Apply(UserAccountStatus.Suspended, AccountAction.Reactivate));
    }

    [Fact]
    public void VerifyingTheFirstContactActivatesARegisteredAccount()
    {
        var user = UserAccount.RegisterPending("Asha", null, null);
        user.MarkContactVerified(ContactType.Email, "asha@example.com");

        Assert.Equal(UserAccountStatus.Active, user.Status);
        Assert.True(user.IsEmailVerified);
        Assert.Equal("asha@example.com", user.Email);
    }

    [Fact]
    public void SuspendedAccountsCanNotSignIn()
    {
        var user = UserAccount.Register("+919876543210");
        user.Apply(AccountAction.Suspend, "Abuse report");

        Assert.False(user.CanSignInNow(DateTimeOffset.UtcNow));
        Assert.False(user.CanStaySignedIn(DateTimeOffset.UtcNow));
    }
}
