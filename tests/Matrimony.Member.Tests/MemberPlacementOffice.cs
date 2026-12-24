using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Services;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.Tests.Fakes;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Member.Tests;

public sealed class MemberPlacementOffice
{
    public static readonly Guid Tenant = Guid.NewGuid();
    public static readonly Guid Hyderabad = Guid.NewGuid();
    public static readonly Guid Karimnagar = Guid.NewGuid();

    private MemberPlacementOffice()
    {
        (Platform.OpenBranches[Hyderabad], Platform.OpenBranches[Karimnagar]) = (Tenant, Tenant);
        Bureau = new MemberBureauWriter(Store, Platform);
        Transfers = new MemberTransferWriter(Store, Bureau);
        Mover = new MemberBranchMover(new MemberLookup(Store), Transfers, Store, new MemberChangeCommitter(Store, Platform), new MemberClock(TimeProvider.System));
    }

    public InMemoryMemberStore Store { get; } = new();

    public FakeMemberPlatform Platform { get; } = new();

    public MemberAccount Member { get; } = MemberTestData.ActiveMember();

    public MemberBureauWriter Bureau { get; }

    public MemberTransferWriter Transfers { get; }

    public MemberBranchMover Mover { get; }

    public static async Task<MemberPlacementOffice> OpenAsync()
    {
        var office = new MemberPlacementOffice();
        office.Store.Members.Add(office.Member);
        await office.JoinAsync(Tenant, Hyderabad, true);
        return office;
    }

    public static async Task<string> RefusalAsync(Func<Task> action) => (await Assert.ThrowsAsync<BusinessRuleException>(action)).Code;

    public Task<MemberTenant> JoinAsync(Guid tenantId, Guid branchId, bool isPrimary) =>
        Bureau.JoinAsync(Member, new TenantJoin(tenantId, branchId, null, isPrimary, BranchAssignmentReason.Initial), MemberTestData.Context(), CancellationToken.None);

    public Task MoveAsync() =>
        Mover.MoveAsync(new MemberBranchMove(Member.UserId, Hyderabad, Karimnagar, MemberTestData.Staff, "The family lives there"), CancellationToken.None);
}
