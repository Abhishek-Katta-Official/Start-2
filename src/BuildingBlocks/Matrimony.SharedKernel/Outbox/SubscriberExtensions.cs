namespace Matrimony.SharedKernel.Outbox;

public static class SubscriberExtensions
{
    public static async Task HandleInTurnAsync<TSubscriber>(this IEnumerable<TSubscriber> subscribers, Func<TSubscriber, Task> handle)
    {
        var failures = new List<Exception>();
        foreach (var subscriber in subscribers) await HandleAsync(subscriber, handle, failures);
        if (failures.Count > 0) throw new AggregateException(failures);
    }

    private static async Task HandleAsync<TSubscriber>(TSubscriber subscriber, Func<TSubscriber, Task> handle, List<Exception> failures)
    {
        try
        {
            await handle(subscriber);
        }
        catch (Exception exception)
        {
            failures.Add(exception);
        }
    }
}
