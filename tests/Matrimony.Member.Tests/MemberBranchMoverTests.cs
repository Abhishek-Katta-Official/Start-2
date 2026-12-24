using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Member.Tests;

public sealed class MemberBranchMoverTests
{
    [Fact]
    public async Task An_accepted_move_changes_the_branch_and_keeps_the_history()
    {
        var office = await MemberPlacementOffice.OpenAsync();
        await office.MoveAsync();
        Assert.Equal(MemberPlacementOffice.Karimnagar, office.Member.BranchId);
        Assert.Equal([MemberPlacementOffice.Hyderabad, MemberPlacementOffice.Karimnagar], office.Store.History.Select(assignment => assignment.BranchId));
        Assert.Equal(MemberPlacementOffice.Karimnagar, Assert.Single(office.Store.History, assignment => assignment.IsCurrent).BranchId);
    }

    [Fact]
    public async Task Moving_twice_changes_the_member_once()
    {
        var office = await MemberPlacementOffice.OpenAsync();
        await office.MoveAsync();
        await office.MoveAsync();
        Assert.Equal((1, 2), (office.Store.SaveCount, office.Store.History.Count));
    }

    [Fact]
    public async Task A_change_at_the_same_moment_is_reported_as_busy_and_not_as_refused()
    {
        var office = await MemberPlacementOffice.OpenAsync();
        office.Store.SaveFailure = new BusinessRuleException("member.concurrent_change", "Reload.");
        await Assert.ThrowsAsync<MemberBranchMoveBusyException>(office.MoveAsync);
    }

    [Fact]
    public async Task A_member_who_left_the_branch_is_not_moved()
    {
        var office = await MemberPlacementOffice.OpenAsync();
        office.Member.ServeFromBranch(Guid.NewGuid());
        Assert.Equal("member.branch_changed", await MemberPlacementOffice.RefusalAsync(office.MoveAsync));
    }

    [Fact]
    public async Task A_branch_that_is_not_open_takes_nobody()
    {
        var office = await MemberPlacementOffice.OpenAsync();
        office.Platform.OpenBranches.Remove(MemberPlacementOffice.Karimnagar);
        await MemberPlacementOffice.RefusalAsync(office.MoveAsync);
        Assert.Equal(MemberPlacementOffice.Hyderabad, office.Member.BranchId);
    }

    [Fact]
    public async Task A_bureau_transfer_to_the_same_bureau_is_refused()
    {
        var office = await MemberPlacementOffice.OpenAsync();
        var request = new TransferTenantRequest(MemberPlacementOffice.Tenant, MemberPlacementOffice.Karimnagar, "A way around the request");
        await MemberPlacementOffice.RefusalAsync(() => office.Transfers.TransferTenantAsync(office.Member, office.Store.Tenants.Single().Id, request, MemberTestData.Context(), CancellationToken.None));
        Assert.Equal((MemberPlacementOffice.Hyderabad, true), (office.Member.BranchId, office.Store.Tenants.Single().IsActive));
    }

    [Fact]
    public async Task A_second_bureau_does_not_move_the_member()
    {
        var office = await MemberPlacementOffice.OpenAsync();
        var (tenant, branch) = (Guid.NewGuid(), Guid.NewGuid());
        office.Platform.OpenBranches[branch] = tenant;
        await office.JoinAsync(tenant, branch, false);
        Assert.Equal(MemberPlacementOffice.Hyderabad, office.Member.BranchId);
    }

    [Fact]
    public async Task Leaving_the_bureau_service_closes_the_branch_history()
    {
        var office = await MemberPlacementOffice.OpenAsync();
        office.Member.ChoosePath(MatchmakingPath.SelfService);
        await office.Bureau.LeaveBranchAsync(office.Member, MemberTestData.Context(), CancellationToken.None);
        Assert.DoesNotContain(office.Store.History, assignment => assignment.IsCurrent);
    }
}
