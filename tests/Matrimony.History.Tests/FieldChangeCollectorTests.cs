using Matrimony.DataLayer.History;
using Matrimony.History.Tests.Fakes;

namespace Matrimony.History.Tests;

public sealed class FieldChangeCollectorTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 13, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void SignInAndActivityStampsAreNotRecorded()
    {
        using var context = new TrackedAccountContext();
        var account = context.Accounts.Attach(new TrackedAccount()).Entity;
        (account.LastSignInOn, account.LastActiveOn) = (Now, Now);

        Assert.Empty(context.CollectFieldChanges("system", Now));
    }

    [Fact]
    public void RealFieldChangesAreStillRecordedNextToTheStamps()
    {
        using var context = new TrackedAccountContext();
        var account = context.Accounts.Attach(new TrackedAccount()).Entity;
        (account.DisplayName, account.LastActiveOn) = ("Asha Rao", Now);

        var change = Assert.Single(context.CollectFieldChanges("system", Now));

        Assert.Equal((nameof(TrackedAccount.DisplayName), "Asha", "Asha Rao"), (change.Field, change.OldValue, change.NewValue));
    }

    [Theory]
    [InlineData(FieldChangeExclusions.LastSignInOn, true)]
    [InlineData(FieldChangeExclusions.LastActiveOn, true)]
    [InlineData("UpdatedOn", true)]
    [InlineData("DisplayName", false)]
    public void ExcludesAuditAndActivityProperties(string propertyName, bool expected) =>
        Assert.Equal(expected, FieldChangeExclusions.IsExcluded(propertyName));
}
