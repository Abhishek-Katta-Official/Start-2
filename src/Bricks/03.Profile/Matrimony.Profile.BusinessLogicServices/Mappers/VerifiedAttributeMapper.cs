using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class VerifiedAttributeMapper
{
    public static IReadOnlyList<VerifiedAttributeResponse> MapToResponses(this IReadOnlyList<VerifiedAttribute> attributes) =>
        attributes.Select(attribute => new VerifiedAttributeResponse(attribute.TypeCode, attribute.Label, attribute.ScopeStatement, attribute.Method, attribute.VerifiedOn, attribute.ValidUntil)).ToList();
}
