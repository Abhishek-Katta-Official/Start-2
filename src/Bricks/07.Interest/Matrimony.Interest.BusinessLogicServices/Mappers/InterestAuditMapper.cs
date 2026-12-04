using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestAuditMapper
{
    public static InterestAuditResponse MapToResponse(this InterestAudit audit) =>
        new(audit.Id, audit.Action, audit.InterestRequestId, audit.ConnectionId, audit.PolicyId, audit.ActorUserId, audit.ActorMemberUserId, audit.Reason, audit.OccurredOn, audit.CorrelationId);
}
