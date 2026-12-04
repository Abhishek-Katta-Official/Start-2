using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestConnector(IInterestConnectionRepository connections, InterestEventWriter events)
{
    public async Task<InterestConnection> EstablishAsync(InterestRequest interest, InterestChange change, CancellationToken cancellationToken)
    {
        var connection = await connections.FindOpenBetweenAsync(interest.SenderUserId, interest.ReceiverUserId, cancellationToken) ?? Open(interest, change);
        interest.LinkConnection(connection.Id);
        return connection;
    }

    private InterestConnection Open(InterestRequest interest, InterestChange change)
    {
        var connection = connections.Add(InterestConnection.Establish(interest, change.Now));
        events.WriteConnection(InterestEventTypes.MutualInterestEstablished, connection, change);
        return connection;
    }
}
