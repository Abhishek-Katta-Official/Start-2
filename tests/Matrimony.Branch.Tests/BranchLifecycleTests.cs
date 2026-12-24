using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.Domain.Enums;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Tests;

public sealed class BranchLifecycleTests
{
    [Fact]
    public async Task A_new_branch_is_a_draft_until_it_is_opened()
    {
        await using var office = new BranchOffice();
        var created = await office.Desk.CreateAsync(office.Owner, NewBranch("wgl"), CancellationToken.None);
        Assert.Equal(("WGL", "Draft"), (created.Branch.Code, created.Branch.Status));
        Assert.DoesNotContain(await office.Finder.ListActiveAsync(CancellationToken.None), branch => branch.Id == created.Branch.Id);
    }

    [Fact]
    public async Task Opening_a_draft_is_recorded()
    {
        await using var office = new BranchOffice();
        await office.Desk.CreateAsync(office.Owner, NewBranch("WGL"), CancellationToken.None);
        var opened = await office.ChangeAsync(office.Store.Branches.Last(), BranchAction.Activate);
        Assert.Equal(("Active", 2), (opened.Branch.Status, opened.History.Count));
    }

    [Fact]
    public async Task A_code_is_used_once_in_a_bureau()
    {
        await using var office = new BranchOffice();
        Assert.Equal("branch.code_taken", await BranchOffice.RefusalAsync(() => office.Desk.CreateAsync(office.Owner, NewBranch("hyd"), CancellationToken.None)));
    }

    [Fact]
    public async Task A_stopped_bureau_gets_no_new_branches()
    {
        await using var office = new BranchOffice();
        office.Platform.StoppedTenants.Add(BranchOffice.Tenant);
        Assert.Equal("branch.tenant_not_active", await BranchOffice.RefusalAsync(() => office.Desk.CreateAsync(office.Owner, NewBranch("WGL"), CancellationToken.None)));
    }

    [Fact]
    public async Task A_bureau_has_one_active_head_office()
    {
        await using var office = new BranchOffice();
        await office.Desk.CreateAsync(office.Owner, NewBranch("WGL") with { Kind = "HeadOffice" }, CancellationToken.None);
        Assert.Equal("branch.head_office_taken", await BranchOffice.RefusalAsync(() => office.ChangeAsync(office.Store.Branches.Last(), BranchAction.Activate)));
    }

    [Theory]
    [InlineData(BranchWorkCodes.Members, "2 members")]
    [InlineData(BranchWorkCodes.Matchmakers, "2 matchmakers")]
    [InlineData(BranchWorkCodes.Staff, "2 staff with access")]
    public async Task A_branch_with_people_cannot_close(string code, string expected)
    {
        await using var office = new BranchOffice();
        office.Platform.Work.Add(new BranchWorkCount(office.Karimnagar.Id, code, 2));
        var refusal = await Assert.ThrowsAsync<BusinessRuleException>(() => office.ChangeAsync(office.Karimnagar, BranchAction.Close));
        Assert.Equal("branch.work_open", refusal.Code);
        Assert.Contains(expected, refusal.Message);
    }

    [Fact]
    public async Task A_branch_with_an_open_move_cannot_close()
    {
        await using var office = new BranchOffice();
        await office.AskAsync();
        Assert.Equal("branch.work_open", await BranchOffice.RefusalAsync(() => office.ChangeAsync(office.Karimnagar, BranchAction.Close)));
    }

    [Fact]
    public async Task An_empty_branch_closes_for_good()
    {
        await using var office = new BranchOffice();
        var closed = await office.ChangeAsync(office.Karimnagar, BranchAction.Close);
        Assert.Equal("Closed", closed.Branch.Status);
        Assert.Empty(closed.AllowedActions);
        Assert.False(closed.CanEdit);
    }

    [Fact]
    public async Task A_branch_admin_cannot_open_pause_or_close_branches()
    {
        await using var office = new BranchOffice();
        Assert.Equal("branch.forbidden", await BranchOffice.RefusalAsync(() => office.ChangeAsync(office.Hyderabad, BranchAction.Suspend, office.HyderabadAdmin)));
        Assert.Empty((await office.Desk.OpenAsync(office.HyderabadAdmin, office.Hyderabad.Id, CancellationToken.None)).AllowedActions);
    }

    [Fact]
    public async Task Staff_see_only_the_branches_in_their_scope()
    {
        await using var office = new BranchOffice();
        Assert.Equal(["HYD"], (await office.Desk.ListAsync(office.HyderabadAdmin, CancellationToken.None)).Select(branch => branch.Code));
        Assert.Equal(2, (await office.Desk.ListAsync(office.Owner, CancellationToken.None)).Count);
        Assert.Equal("branch.forbidden", await BranchOffice.RefusalAsync(() => office.Desk.OpenAsync(office.HyderabadAdmin, office.Karimnagar.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task A_change_based_on_an_old_copy_is_refused()
    {
        await using var office = new BranchOffice();
        var old = new UpdateBranchRequest("New name", "Local", "Karimnagar", "2 Main Road", "08781234567", null, null, office.Karimnagar.Revision - 1);
        Assert.Equal("branch.conflict", await BranchOffice.RefusalAsync(() => office.Desk.UpdateAsync(office.KarimnagarAdmin, office.Karimnagar.Id, old, CancellationToken.None)));
    }

    [Fact]
    public async Task Paused_branches_and_stopped_bureaus_disappear_for_members()
    {
        await using var office = new BranchOffice();
        await office.ChangeAsync(office.Karimnagar, BranchAction.Suspend);
        Assert.Equal([office.Hyderabad.Id], (await office.Finder.ListActiveAsync(CancellationToken.None)).Select(branch => branch.Id));
        office.Platform.StoppedTenants.Add(BranchOffice.Tenant);
        Assert.Empty(await office.Finder.ListActiveAsync(CancellationToken.None));
    }

    private static CreateBranchRequest NewBranch(string code) => new(null, code, "Warangal - Hanamkonda", "Local", "Warangal", "3 Main Road", "08701234567", "warangal@example.com", null);
}
