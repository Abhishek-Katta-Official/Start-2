using System.Text.Json;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Events;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Infrastructure.Persistence;

public static class MemberOutboxCollector
{
    public static int CollectOutboxMessages(this MemberDbContext context)
    {
        var entities = context.ChangeTracker.Entries<Entity>().Select(entry => entry.Entity).Where(entity => entity.DomainEvents.Count > 0).ToList();
        var messages = entities.SelectMany(entity => entity.DomainEvents).OfType<MemberDomainEvent>().Select(ToMessage).ToList();
        context.MemberOutboxMessages.AddRange(messages);
        entities.ForEach(entity => entity.ClearDomainEvents());
        return messages.Count;
    }

    private static MemberOutboxMessage ToMessage(MemberDomainEvent domainEvent) =>
        MemberOutboxMessage.Create(domainEvent.EventType, domainEvent.MemberId, domainEvent.MemberUserId, domainEvent.TargetUserId, JsonSerializer.Serialize(domainEvent.Data), domainEvent.OccurredOn);
}
