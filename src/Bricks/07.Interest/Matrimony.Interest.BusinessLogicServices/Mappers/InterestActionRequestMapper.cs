using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestActionRequestMapper
{
    public static InterestReplyInput MapToReplyInput(this InterestActionRequest? request) => new(request?.Message, request?.ReasonCode);
}
