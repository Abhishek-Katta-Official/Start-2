using System.Collections.Concurrent;

namespace Matrimony.Integrations.Tests.Messaging;

public sealed class HandlerJournal
{
    private readonly ConcurrentQueue<HandledEvent> entries = new();

    public IReadOnlyList<HandledEvent> Entries => entries.ToList();

    public void Record(HandledEvent entry) => entries.Enqueue(entry);
}
