using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchVerificationEventSubscriber(IBackgroundJobScheduler scheduler) : IVerificationEventSubscriber
{
    public const string JobName = "search.index-refresh.verification";

    private static readonly IReadOnlySet<string> Watched = new HashSet<string> { VerificationEventTypes.Approved, VerificationEventTypes.Expired, VerificationEventTypes.ClaimChanged, VerificationEventTypes.Withdrawn };

    public Task HandleAsync(VerificationEventEnvelope verificationEvent, CancellationToken cancellationToken) =>
        Watched.Contains(verificationEvent.EventType)
            ? scheduler.EnqueueAsync(JobName, (services, token) => CandidateRefreshJob.RunAsync(services, verificationEvent.MemberUserId, token), cancellationToken)
            : Task.CompletedTask;
}
