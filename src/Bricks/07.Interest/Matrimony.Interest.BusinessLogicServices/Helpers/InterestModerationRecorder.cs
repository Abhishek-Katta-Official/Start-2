using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestModerationRecorder(InterestEventWriter events, InterestAuditWriter audits, InterestCommitter committer)
{
    public async Task<InterestCaseResponse> RecordAsync(InterestRequest interest, string eventType, string auditAction, InterestChange change, CancellationToken cancellationToken)
    {
        events.Write(eventType, interest, change);
        audits.Write(new InterestAuditEntry(auditAction, interest.Id, interest.ConnectionId, Metadata: $"status={interest.Status}"), change);
        await committer.CommitAsync(cancellationToken);
        return interest.MapToCase();
    }
}
