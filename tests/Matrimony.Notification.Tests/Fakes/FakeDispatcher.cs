using Matrimony.Integrations.Abstractions.Notifications;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeDispatcher : INotificationDispatcher
{
    public Queue<NotificationReceipt> Receipts { get; } = new();

    public List<NotificationMessage> Sent { get; } = [];

    public bool Throws { get; set; }

    public Action? OnSend { get; set; }

    public Func<CancellationToken, Task> BeforeAnswerAsync { get; set; } = _ => Task.CompletedTask;

    public static NotificationReceipt Transient { get; } = new("test", string.Empty, false, NotificationFailureKind.Transient, "provider_unavailable");

    public static NotificationReceipt Permanent { get; } = new("test", string.Empty, false, NotificationFailureKind.Permanent, "invalid_recipient");

    public async Task<NotificationReceipt> DispatchAsync(NotificationMessage message, CancellationToken cancellationToken)
    {
        Sent.Add(message);
        OnSend?.Invoke();
        await BeforeAnswerAsync(cancellationToken);
        if (Throws) throw new InvalidOperationException("provider down");
        return Receipts.Count > 0 ? Receipts.Dequeue() : new NotificationReceipt("test", $"msg-{Sent.Count}", true);
    }
}
