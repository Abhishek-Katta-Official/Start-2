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
        var banded = documents.Where(document => ActivityBandRules.Band(document.LastActiveOn, today) is not null).ToList();
        var connected = await ListConnectedAsync(context, banded, cancellationToken);
        return banded
            .Where(document => ActivityBandRules.IsShown(context.IsMemberContext, document.ActivityAudience, connected.Contains(document.CandidateUserId)))
            .ToDictionary(document => document.CandidateUserId, document => ActivityBandRules.Band(document.LastActiveOn, today)!.Value);
    }

    private async Task<IReadOnlyList<Guid>> ListConnectedAsync(SearchContext context, IReadOnlyList<CandidateSearchDocument> documents, CancellationToken cancellationToken)
    {
        var needing = documents.Where(document => ActivityBandRules.Visibility(context.IsMemberContext, document.ActivityAudience) == ActivityBandVisibility.NeedsConnection).Select(document => document.CandidateUserId).ToList();
        return needing.Count == 0 ? [] : await connections.ListConnectedAmongAsync(context.RequireMember(), needing, cancellationToken);
    }
}
