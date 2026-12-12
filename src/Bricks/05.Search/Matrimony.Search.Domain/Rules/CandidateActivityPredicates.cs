using System.Linq.Expressions;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.Domain.Rules;

public static class CandidateActivityPredicates
{
    public static Expression<Func<CandidateSearchDocument, bool>> Build(SearchFilter filter, DateOnly today, bool isAudienceRestricted)
    {
        var since = ActivityBandRules.Since(ActivityBandRules.DaysOf(filter), today);
        return isAudienceRestricted
            ? document => document.LastActiveOn >= since && (document.ActivityAudience == ActivityAudience.Everyone || document.ActivityAudience == ActivityAudience.Members)
            : document => document.LastActiveOn >= since;
    }
}
