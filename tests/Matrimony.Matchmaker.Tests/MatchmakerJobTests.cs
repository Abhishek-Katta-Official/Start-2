using Matrimony.Matchmaker.BusinessLogicServices.Services;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.Tests;

public sealed class MatchmakerJobTests
{
    private readonly MatchmakerOffice office = new();

    [Fact]
    public async Task Earlier_assisted_members_are_imported_once_without_permission_or_message()
    {
        office.Lakshmi.ChangeCapacity(1);
        office.Platform.AssistedMembers.AddRange([new(office.Member, office.Lakshmi.Id, MatchmakerOffice.Branch, office.Time.Now), new(office.Candidate, office.Lakshmi.Id, MatchmakerOffice.Branch, office.Time.Now), new(Guid.NewGuid(), Guid.NewGuid(), null, office.Time.Now)]);
        await ImportAsync();
        await ImportAsync();
        Assert.Equal((2, 0, 0), (office.Store.Assignments.Count, office.Store.Delegations.Count, office.Store.Outbox.Count));
    }

    [Fact]
    public async Task A_member_who_left_is_not_imported_again()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.Assigner.ReleaseAsync(office.Member, office.Member, CancellationToken.None);
        office.Platform.AssistedMembers.Add(new(office.Member, office.Lakshmi.Id, MatchmakerOffice.Branch, office.Time.Now));
        await ImportAsync();
        Assert.False(office.Store.Assignments.Single().IsActive);
    }

    [Fact]
    public async Task Upkeep_closes_what_ran_out()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        await office.ProposeAsync();
        office.Time.Now += TimeSpan.FromDays(31);
        await office.Get<MatchmakerUpkeepRunner>().RunAsync(CancellationToken.None);
        Assert.Equal((MatchmakerProposalStatus.Expired, MatchmakerDelegationStatus.Expired), (office.Store.Proposals.Single().Status, office.Store.Delegations.Single().Status));
    }

    private Task ImportAsync() => office.Get<AssistedMemberImporter>().RunAsync(CancellationToken.None);
}
