using System.Text.Json;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Values;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestEventWriter(IInterestOutboxRepository outbox)
{
    public void Write(string eventType, InterestRequest interest, InterestChange change) =>
        outbox.Add(InterestOutboxMessage.Create(eventType, interest.Id, interest.ConnectionId, JsonSerializer.Serialize(new
        {
            interest.InterestNumber,
            interest.SenderUserId,
            interest.ReceiverUserId,
            Status = interest.Status.ToString(),
            Source = interest.Source.ToString(),
            interest.ConnectionId,
            TenantId = interest.SenderTenantId,
            ActorUserId = change.Actor?.UserId,
            change.CorrelationId,
        }), change.Now));

    public void WriteConnection(string eventType, InterestConnection connection, InterestChange change) =>
        outbox.Add(InterestOutboxMessage.Create(eventType, connection.EstablishedByInterestId, connection.Id, JsonSerializer.Serialize(new
        {
            connection.MemberAUserId,
            connection.MemberBUserId,
            Status = connection.Status.ToString(),
            connection.TenantId,
            ActorUserId = change.Actor?.UserId,
            change.Actor?.MemberUserId,
            change.CorrelationId,
        }), change.Now));

    public void WritePolicy(string eventType, InterestPolicy policy, InterestChange change) =>
        outbox.Add(InterestOutboxMessage.Create(eventType, null, null, JsonSerializer.Serialize(new { Scope = policy.Scope.ToString(), policy.ScopeId, policy.Version, change.CorrelationId }), change.Now));
}
