using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Matchmaker.Tests;

public sealed class MembershipChangeTests
{
    private readonly MatchmakerOffice office = new();

    [Theory]
    [InlineData(MemberEventTypes.MemberClosed)]
    [InlineData(MemberEventTypes.MemberMerged)]
    [InlineData(MemberEventTypes.MemberDeletionRequested)]
    public async Task A_membership_that_ends_ends_the_assignment(string eventType)
    {
        await ServeAsync(eventType);
        Assert.False(office.Store.Assignments.Single().IsActive);
        Assert.Equal(eventType == MemberEventTypes.MemberDeletionRequested, office.Store.ErasedMembers.Contains(office.Member));
    }

    [Fact]
    public async Task Moving_to_another_branch_ends_the_assignment()
    {
        office.Platform.Placements[office.Member] = new MemberPlacement(MatchmakerOffice.Tenant, Guid.NewGuid());
        await ServeAsync(MemberEventTypes.MemberBranchTransferred);
        Assert.Equal(AssignmentReasons.BranchChanged, office.Store.Assignments.Single().EndReason);
    }

    [Theory]
    [InlineData(MemberEventTypes.MemberBranchTransferred)]
    [InlineData(MemberEventTypes.MemberActivated)]
    public async Task Staying_in_the_branch_keeps_the_assignment(string eventType)
    {
        await ServeAsync(eventType);
        Assert.True(office.Store.Assignments.Single().IsActive);
    }

    private async Task ServeAsync(string eventType)
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.Get<IMemberEventSubscriber>().HandleAsync(new MemberEventEnvelope(Guid.NewGuid(), eventType, Guid.NewGuid(), office.Member, null, "{}", office.Time.Now), CancellationToken.None);
    }
}
