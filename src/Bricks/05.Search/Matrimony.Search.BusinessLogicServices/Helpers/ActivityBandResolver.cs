using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class ActivityBandResolver(IInterestConnectionReader connections)
{
    public async Task<IReadOnlyDictionary<Guid, ActivityBand>> ResolveAsync(SearchContext context, IReadOnlyList<CandidateSearchDocument> documents, DateOnly today, CancellationToken cancellationToken)
    {
        var bands = new Dictionary<Guid, ActivityBand>();
        foreach (var document in documents)
        {
            if (ActivityBandRules.Band(document.LastActiveOn, today) is { } band && await IsVisibleAsync(context, document, cancellationToken)) bands[document.CandidateUserId] = band;
        }
        return bands;
    }

    private async Task<bool> IsVisibleAsync(SearchContext context, CandidateSearchDocument document, CancellationToken cancellationToken) =>
        ActivityBandRules.Visibility(context.IsMemberContext, document.ActivityAudience) switch
        {
            ActivityBandVisibility.Shown => true,
            ActivityBandVisibility.NeedsConnection => await connections.AreConnectedAsync(context.RequireMember(), document.CandidateUserId, cancellationToken),
            _ => false,
        };
}
