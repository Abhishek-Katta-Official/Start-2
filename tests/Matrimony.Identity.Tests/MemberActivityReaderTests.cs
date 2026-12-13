using Matrimony.Identity.BusinessLogicServices.Services;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Rules;

namespace Matrimony.Identity.Tests;

public sealed class MemberActivityReaderTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ListsOnlyMembersActiveSinceTheMoment()
    {
        var (recent, old, staff, never) = (ActiveMember(Now.AddHours(-1)), ActiveMember(Now.AddDays(-9)), ActiveStaff(Now.AddMinutes(-5)), UserAccount.Register("+919800000004"));
        var reader = new MemberActivityReader(new InMemoryUserAccountRepository(recent, old, staff, never));

        var active = await reader.ListActiveSinceAsync(Now.AddDays(-7), CancellationToken.None);

        Assert.Equal([recent.Id], active);
    }

    [Fact]
    public async Task ListsAtMostOnePageOldestFirstSoACallerCanAdvanceTheCursor()
    {
        var members = Enumerable.Range(0, UserActivityRules.ActiveMemberPageSize + 1).Select(index => ActiveMember(Now.AddMinutes(-index))).ToList();
        var reader = new MemberActivityReader(new InMemoryUserAccountRepository(members.ToArray()));

        var page = await reader.ListActiveSinceAsync(Now.AddDays(-1), CancellationToken.None);

        Assert.Equal(members.AsEnumerable().Reverse().Take(UserActivityRules.ActiveMemberPageSize).Select(member => member.Id), page);
    }

    [Fact]
    public async Task ReturnsLastActiveOnlyForMembersThatWereActive()
    {
        var (member, staff, never) = (ActiveMember(Now.AddHours(-2)), ActiveStaff(Now), UserAccount.Register("+919800000005"));
        var reader = new MemberActivityReader(new InMemoryUserAccountRepository(member, staff, never));

        var lastActive = await reader.ListLastActiveAsync([member.Id, staff.Id, never.Id, Guid.NewGuid()], CancellationToken.None);

        Assert.Equal(Now.AddHours(-2), Assert.Single(lastActive, entry => entry.Key == member.Id).Value);
        Assert.Single(lastActive);
    }

    [Fact]
    public async Task AnEmptyRequestDoesNotQuery()
    {
        var repository = new InMemoryUserAccountRepository(ActiveMember(Now));

        var lastActive = await new MemberActivityReader(repository).ListLastActiveAsync([], CancellationToken.None);

        Assert.Empty(lastActive);
        Assert.Null(repository.LastRequestedIds);
    }

    [Fact]
    public async Task DuplicateIdsAreRequestedOnce()
    {
        var member = ActiveMember(Now);
        var repository = new InMemoryUserAccountRepository(member);

        await new MemberActivityReader(repository).ListLastActiveAsync([member.Id, member.Id], CancellationToken.None);

        Assert.Equal([member.Id], repository.LastRequestedIds);
    }

    private static UserAccount ActiveMember(DateTimeOffset activeOn)
    {
        var user = UserAccount.Register($"+9198{Random.Shared.Next(10000000, 99999999)}");
        user.RecordSignIn(activeOn);
        return user;
    }

    private static UserAccount ActiveStaff(DateTimeOffset activeOn)
    {
        var user = ActiveMember(activeOn);
        user.ChangeRole(UserRole.Matchmaker);
        return user;
    }
}
