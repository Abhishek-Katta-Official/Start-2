using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class DataSubjectRequestMapper
{
    public static DataSubjectRequestResponse MapToResponse(this DataSubjectRequest request) =>
        new(request.Id, request.SubjectUserId, request.RequestType.ToString(), request.Status.ToString(), request.Details, request.RequestedOn, request.DueOn, request.CompletedOn, request.DecisionReason);
}
