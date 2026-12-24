using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Responses;

namespace Matrimony.Verification.BusinessLogicServices.Mappers;

public static class VerificationTypeMapper
{
    public static VerificationTypeResponse MapToResponse(this VerificationTypeDefinition type, bool canRequest) =>
        new(type.Code, type.Title, type.BadgeLabel, type.Purpose, type.ScopeStatement, type.ConsentText, type.AcceptedEvidence, type.ValidityMonths, VerificationTypeDefinition.PolicyVersion, type.IsEnabled, canRequest);
}
