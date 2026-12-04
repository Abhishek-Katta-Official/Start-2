using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestConnectionViews(IConnectionCapabilityReader capabilities)
{
    public async Task<IReadOnlyList<InterestConnectionResponse>> MapAsync(IEnumerable<InterestConnection> connections, Guid viewerUserId, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, CancellationToken cancellationToken)
    {
        var views = new List<InterestConnectionResponse>();
        foreach (var connection in connections)
        {
            views.Add(await MapAsync(connection, viewerUserId, people, cancellationToken));
        }
        return views;
    }

    public async Task<InterestConnectionResponse> MapAsync(InterestConnection connection, Guid viewerUserId, IReadOnlyDictionary<Guid, MatchProfileSnapshot> people, CancellationToken cancellationToken) =>
        connection.MapToResponse(viewerUserId, people, await ReadCapabilitiesAsync(connection, viewerUserId, cancellationToken));

    public async Task<ConnectionCapabilities> ReadCapabilitiesAsync(InterestConnection? connection, Guid viewerUserId, CancellationToken cancellationToken) =>
        connection is { IsOpen: true } ? await capabilities.ReadAsync(viewerUserId, connection.OtherMember(viewerUserId), cancellationToken) : ConnectionCapabilities.None;
}
