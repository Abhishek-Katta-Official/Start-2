using Matrimony.Integrations.SignalR.Hubs;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RealtimeGroupsTests
{
    [Fact]
    public void Names_the_group_user_and_the_subject()
    {
        var userId = Guid.NewGuid();

        Assert.Equal($"user:{userId:D}", RealtimeGroups.ForUser(userId));
    }

    [Fact]
    public void Reads_the_group_from_the_sub_claim()
    {
        var userId = Guid.NewGuid();

        Assert.Equal($"user:{userId:D}", RealtimeGroups.ForPrincipal(RealtimePrincipals.WithSubject(userId.ToString())));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-a-guid")]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public void Gives_no_group_for_a_missing_or_invalid_subject(string subject) =>
        Assert.Null(RealtimeGroups.ForPrincipal(RealtimePrincipals.WithSubject(subject)));

    [Fact]
    public void Gives_no_group_for_an_anonymous_caller() =>
        Assert.Null(RealtimeGroups.ForPrincipal(RealtimePrincipals.Anonymous()));
}
