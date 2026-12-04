using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Mappers;

public static class InterestConnectionMapper
{
    public static InterestConnectionResponse MapToResponse(this InterestConnection connection, Guid viewerUserId, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, ConnectionCapabilities capabilities)
    {
        var other = people.GetValueOrDefault(connection.OtherMember(viewerUserId));
        return new(
            connection.Id,
            connection.OtherMember(viewerUserId),
            other?.DisplayName ?? InterestMapper.ProfileNotAvailable,
            other?.Initials ?? "?",
            other?.Age,
            other?.City,
            other?.Occupation,
            connection.Status.ToString(),
            connection.EstablishedByInterestId,
            connection.EstablishedOn,
            connection.ClosedOn,
            connection.ClosureReason,
            connection.IsOpen,
            connection.IsOpen ? capabilities.MapToNextActions() : InterestNextActionsResponse.None);
    }

    public static InterestNextActionsResponse MapToNextActions(this ConnectionCapabilities capabilities) =>
        new(capabilities.IsChatAvailable, capabilities.IsContactSharingAvailable);
}
