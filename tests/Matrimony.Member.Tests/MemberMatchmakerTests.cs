using Matrimony.Member.Domain.Entities;

namespace Matrimony.Member.Tests;

public sealed class MemberMatchmakerTests
{
    private static readonly Guid First = Guid.NewGuid();
    private static readonly Guid Second = Guid.NewGuid();

    [Fact]
    public void Following_a_matchmaker_changes_the_member_once()
    {
        var member = AssignTo(First);
        Assert.False(member.FollowMatchmaker(First));
        Assert.True(member.FollowMatchmaker(Second));
        Assert.Equal(Second, member.MatchmakerId);
    }

    [Fact]
    public void The_end_of_an_older_assignment_keeps_the_new_matchmaker()
    {
        var member = AssignTo(Second);
        Assert.False(member.LeaveMatchmaker(First));
        Assert.Equal(Second, member.MatchmakerId);
        Assert.True(member.LeaveMatchmaker(Second));
        Assert.Null(member.MatchmakerId);
    }

    private static MemberAccount AssignTo(Guid matchmakerId)
    {
        var member = MemberTestData.ActiveMember();
        member.AssignBureau(Guid.NewGuid(), matchmakerId);
        return member;
    }
}
