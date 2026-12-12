namespace Matrimony.Integrations.PaymentPlugin.Http;

public sealed class PaymentPluginClient(IHttpClientFactory clients, PaymentPluginTokenProvider tokens)
{
    public async Task<TResponse> PostAsync<TResponse>(string path, object body, string idempotencyKey, CancellationToken cancellationToken)
    {
        using var request = PaymentPluginRequests.CreateJsonPost(path, body, idempotencyKey, await tokens.ReadAsync(cancellationToken));
        using var response = await clients.CreateClient(PaymentPluginRequests.ClientName).SendAsync(request, cancellationToken);
        return await response.ReadAcceptedAsync<TResponse>(cancellationToken);
    }
}
