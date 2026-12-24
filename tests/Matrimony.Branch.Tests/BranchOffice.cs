using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Services;
using Matrimony.Branch.BusinessLogicServices;
using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.Branch.Tests.Fakes;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.Tests;

public sealed class BranchOffice : IAsyncDisposable
{
    public static readonly Guid Tenant = Guid.NewGuid();

    private static readonly string[] BranchAdminCodes = [BranchPermissions.View, BranchPermissions.Update, BranchPermissions.RequestTransfer, BranchPermissions.ApproveTransfer];

    private static readonly string[] OwnerCodes = [.. BranchAdminCodes, BranchPermissions.Create, BranchPermissions.Activate, BranchPermissions.Suspend, BranchPermissions.Close];

    private readonly ServiceProvider services;

    private readonly AsyncServiceScope scope;

    public BranchOffice()
    {
        services = Register(new ServiceCollection().AddLogging()).BuildServiceProvider(validateScopes: true);
        scope = services.CreateAsyncScope();
        (Hyderabad, Karimnagar) = (Open("HYD", BranchKind.HeadOffice), Open("KNR", BranchKind.Local));
        EmployEveryone();
        Platform.Placements[Member] = new MemberPlacement(Tenant, Hyderabad.Id);
    }

    public InMemoryBranchStore Store { get; } = new();

    public FakeBranchPlatform Platform { get; } = new();

    public MovableTimeProvider Time { get; } = new();

    public BureauBranch Hyderabad { get; }

    public BureauBranch Karimnagar { get; }

    public Guid Owner { get; } = Guid.NewGuid();

    public Guid HyderabadAdmin { get; } = Guid.NewGuid();

    public Guid KarimnagarAdmin { get; } = Guid.NewGuid();

    public Guid Member { get; } = Guid.NewGuid();

    public IBranchDeskService Desk => Get<IBranchDeskService>();

    public IBranchTransferService Transfers => Get<IBranchTransferService>();

    public IMemberTransferService MemberTransfers => Get<IMemberTransferService>();

    public IBureauBranchService Finder => Get<IBureauBranchService>();

    public static BranchDetails Details(BranchKind kind = BranchKind.Local) => new("A branch", kind, "Hyderabad", "1 Main Road", "04012345678", null, "Asia/Kolkata");

    public static async Task<string> RefusalAsync(Func<Task> action) => (await Assert.ThrowsAsync<BusinessRuleException>(action)).Code;

    public TService Get<TService>()
        where TService : notnull => scope.ServiceProvider.GetRequiredService<TService>();

    public BureauBranch Open(string code, BranchKind kind)
    {
        var branch = BureauBranch.Draft(Tenant, code, Details(kind));
        branch.Apply(BranchAction.Activate, Time.Now);
        Store.Branches.Add(branch);
        return branch;
    }

    public Task<BranchTransferResponse> AskAsync(Guid? staffUserId = null) =>
        Transfers.RequestAsync(staffUserId ?? HyderabadAdmin, new RequestTransferRequest(Member, Karimnagar.Id, "The family lives there"), CancellationToken.None);

    public Task<BranchTransferResponse> AcceptAsync(Guid transferId, Guid? staffUserId = null) =>
        Transfers.AcceptAsync(staffUserId ?? KarimnagarAdmin, transferId, new AnswerTransferRequest(null), CancellationToken.None);

    public Task<BranchDeskDetailResponse> ChangeAsync(BureauBranch branch, BranchAction action, Guid? staffUserId = null) =>
        Desk.ChangeStatusAsync(staffUserId ?? Owner, branch.Id, action, new ChangeBranchStatusRequest("Moving to a new address", branch.Revision), CancellationToken.None);

    public Task DispatchAsync() => Get<BranchOutboxDispatcher>().DispatchAsync(CancellationToken.None);

    public Task KeepUpAsync() => Get<BranchUpkeepRunner>().RunAsync(CancellationToken.None);

    public ValueTask DisposeAsync() => services.DisposeAsync();

    private static StaffScope StaffScopeOf(BureauBranch branch) => new(false, [], [branch.Id], Tenant, branch.Id);

    private void EmployEveryone()
    {
        Employ(Owner, new StaffScope(false, [Tenant], [], Tenant, null), OwnerCodes);
        Employ(HyderabadAdmin, StaffScopeOf(Hyderabad), BranchAdminCodes);
        Employ(KarimnagarAdmin, StaffScopeOf(Karimnagar), BranchAdminCodes);
    }

    private void Employ(Guid userId, StaffScope staffScope, string[] codes)
    {
        Platform.Scopes[userId] = staffScope;
        foreach (var code in codes) Platform.Permissions.Add((userId, code));
    }

    private IServiceCollection Register(IServiceCollection collection)
    {
        foreach (var contract in typeof(FakeBranchPlatform).GetInterfaces()) collection.AddSingleton(contract, Platform);
        foreach (var contract in typeof(InMemoryBranchStore).GetInterfaces()) collection.AddSingleton(contract, Store);
        return collection.AddSingleton<TimeProvider>(Time).AddBranchBusinessLogic();
    }
}
