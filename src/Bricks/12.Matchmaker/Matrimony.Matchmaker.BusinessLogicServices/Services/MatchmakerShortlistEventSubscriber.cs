using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Shortlists;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerShortlistEventSubscriber(ReportedActionWriter writer) : IShortlistEventSubscriber
{
    public Task HandleAsync(ShortlistEventEnvelope shortlistEvent, CancellationToken cancellationToken) =>
        ShortlistActivityRules.Find(shortlistEvent) is { } reported ? writer.WriteAsync(reported, cancellationToken) : Task.CompletedTask;
}
