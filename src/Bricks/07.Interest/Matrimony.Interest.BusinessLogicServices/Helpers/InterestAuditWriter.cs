using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestAuditWriter(IInterestAuditRepository audits)
{
    public void Write(InterestAuditEntry entry, InterestChange change) => audits.Add(InterestAudit.Write(entry, change));

    public void WriteIfOnBehalf(InterestRequest interest, string action, InterestChange change)
    {
        if (change.Actor is not { IsOnBehalf: true }) return;
        Write(new InterestAuditEntry(InterestAuditActions.ActedOnBehalf, interest.Id, interest.ConnectionId, Metadata: $"action={action};source={change.Actor.Source}"), change);
    }
}
