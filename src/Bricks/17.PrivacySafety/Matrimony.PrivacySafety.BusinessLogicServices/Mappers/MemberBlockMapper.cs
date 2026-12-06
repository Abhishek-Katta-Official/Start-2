using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class MemberBlockMapper
{
    public static MemberBlockResponse MapToResponse(this MemberBlock block) => new(block.BlockedUserId, block.ReasonCode?.ToString(), block.Reason, block.BlockedOn);
}
