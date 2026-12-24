using Matrimony.Search.BusinessLogicServices.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class CandidateRefreshJob(CandidateRefreshGate gate, CandidateProjectionBuilder projection)
{
    public static Task RunAsync(IServiceProvider services, Guid candidateUserId, CancellationToken cancellationToken) =>
        services.GetRequiredService<CandidateRefreshJob>().RefreshAsync(candidateUserId, cancellationToken);

    public Task RefreshAsync(Guid candidateUserId, CancellationToken cancellationToken) =>
        gate.RunAsync(candidateUserId, () => projection.RefreshAsync(candidateUserId, cancellationToken), cancellationToken);
}
