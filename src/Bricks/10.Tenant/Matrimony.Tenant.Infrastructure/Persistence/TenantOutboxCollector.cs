using System.Text.Json;
using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Events;

namespace Matrimony.Tenant.Infrastructure.Persistence;

public static class TenantOutboxCollector
{
    public static int CollectOutboxMessages(this TenantDbContext context)
    {
        var entities = context.ChangeTracker.Entries<Entity>().Select(entry => entry.Entity).Where(entity => entity.DomainEvents.Count > 0).ToList();
        var messages = entities.SelectMany(entity => entity.DomainEvents).OfType<TenantDomainEvent>().Select(ToMessage).ToList();
        context.TenantOutboxMessages.AddRange(messages);
        entities.ForEach(entity => entity.ClearDomainEvents());
        return messages.Count;
    }

    private static TenantOutboxMessage ToMessage(TenantDomainEvent domainEvent) =>
        TenantOutboxMessage.Create(domainEvent.EventType, domainEvent.TenantId, JsonSerializer.Serialize(domainEvent.Data), domainEvent.OccurredOn);
}
