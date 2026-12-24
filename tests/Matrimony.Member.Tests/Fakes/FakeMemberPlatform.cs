using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Member.Tests.Fakes;

public sealed class FakeMemberPlatform : IBranchDirectory, IBackgroundJobScheduler
{
    public Dictionary<Guid, Guid> OpenBranches { get; } = [];

    public Task<Guid?> FindTenantOfActiveBranchAsync(Guid branchId, CancellationToken cancellationToken) => Task.FromResult(OpenBranches.TryGetValue(branchId, out var tenantId) ? tenantId : (Guid?)null);

    public Task EnqueueAsync(string jobName, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task ScheduleRecurringAsync(string jobName, string cronExpression, BackgroundWork work, CancellationToken cancellationToken) => Task.CompletedTask;
}
