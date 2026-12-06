using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class PrivacyAuditEntryMapper
{
    public static PrivacyAuditEntryResponse MapToResponse(this PrivacyAuditEntry entry) =>
        new(entry.Id, entry.ActorUserId, entry.SubjectUserId, entry.Action, entry.ResourceType, entry.ResourceId, entry.Result, entry.OccurredOn);
}
