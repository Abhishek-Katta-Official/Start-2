using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public static class SearchUnitOfWorkExtensions
{
    public const int MaximumAttempts = 4;

    public static async Task<TResult> RetryOnConflictAsync<TResult>(this ISearchUnitOfWork unitOfWork, Func<Task<TResult>> change)
    {
        for (var attempt = 1; ; attempt += 1)
        {
            try
            {
                return await change();
            }
            catch (BusinessRuleException exception) when (exception.Code == SearchErrors.ConcurrentChange && attempt < MaximumAttempts)
            {
                unitOfWork.DiscardChanges();
            }
        }
    }
}
