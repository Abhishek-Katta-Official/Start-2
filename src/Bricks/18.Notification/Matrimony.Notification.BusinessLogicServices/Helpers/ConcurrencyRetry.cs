using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public static class ConcurrencyRetry
{
    public const int MaximumAttempts = 5;

    public static async Task<TResult> RunAsync<TResult>(Func<Task<TResult>> action, int attemptsLeft = MaximumAttempts)
    {
        try
        {
            return await action();
        }
        catch (BusinessRuleException exception) when (exception.Code == NotificationOutcomeCodes.ConcurrentChange && attemptsLeft > 1)
        {
            return await RunAsync(action, attemptsLeft - 1);
        }
    }
}
