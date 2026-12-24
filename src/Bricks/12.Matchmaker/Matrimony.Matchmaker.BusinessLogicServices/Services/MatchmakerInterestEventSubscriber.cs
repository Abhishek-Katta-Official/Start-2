using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerInterestEventSubscriber(ReportedActionWriter writer) : IInterestEventSubscriber
{
    public async Task HandleAsync(InterestEventEnvelope interestEvent, CancellationToken cancellationToken)
    {
        foreach (var reported in InterestActivityRules.List(interestEvent)) await writer.WriteAsync(reported, cancellationToken);
    }
}
