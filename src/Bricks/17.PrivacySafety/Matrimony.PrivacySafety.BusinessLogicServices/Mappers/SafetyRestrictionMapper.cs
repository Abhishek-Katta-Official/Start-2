using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class SafetyRestrictionMapper
{
    public static SafetyRestrictionResponse MapToResponse(this SafetyRestriction restriction) =>
        new(
            restriction.Id,
            restriction.SubjectUserId,
            restriction.RestrictionType.ToString(),
            restriction.ReasonCode,
            restriction.Status.ToString(),
            restriction.StartsOn,
            restriction.EndsOn,
            restriction.IssuedByUserId,
            restriction.ApprovedByUserId,
            restriction.ModerationCaseId,
            restriction.AppealStatus.ToString(),
            restriction.AppealStatement,
            restriction.AppealDecisionReason);

    public static MyRestrictionResponse MapToMine(this SafetyRestriction restriction) =>
        new(restriction.Id, restriction.RestrictionType.ToString(), restriction.Status.ToString(), restriction.StartsOn, restriction.EndsOn, restriction.AppealStatus.ToString(), restriction.AppealDecisionReason);
}
