namespace Matrimony.Notification.Tests;

public static class DeliveryWorkerRunner
{
    public static async Task RunHourlyAsync(DeliveryWorkerFixture fixture, int times)
    {
        var worker = fixture.CreateWorker();
        foreach (var _ in Enumerable.Range(0, times))
        {
            await worker.RunAsync(CancellationToken.None);
            fixture.Time.Now = fixture.Time.Now.AddHours(1);
        }
    }
}
