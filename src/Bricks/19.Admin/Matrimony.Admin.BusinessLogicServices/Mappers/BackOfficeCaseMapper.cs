using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.DTOs.Responses;

namespace Matrimony.Admin.BusinessLogicServices.Mappers;

public static class BackOfficeCaseMapper
{
    public static BackOfficeCaseResponse MapToResponse(this BackOfficeCase backOfficeCase) =>
        new(backOfficeCase.Id, backOfficeCase.Type.ToString(), backOfficeCase.MemberUserId, backOfficeCase.Summary, backOfficeCase.Amount,
            backOfficeCase.Status.ToString(), backOfficeCase.RaisedByUserId, backOfficeCase.Resolution, backOfficeCase.ResolvedOn, backOfficeCase.CreatedOn);

    public static IReadOnlyList<BackOfficeCaseResponse> MapToResponses(this IEnumerable<BackOfficeCase> cases) =>
        cases.Select(MapToResponse).ToList();
}
