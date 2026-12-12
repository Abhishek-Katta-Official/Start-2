using Matrimony.Integrations.PaymentPlugin.Contracts;
using Matrimony.Integrations.PaymentPlugin.Options;
using Microsoft.Extensions.Options;

namespace Matrimony.Integrations.PaymentPlugin.Http;

public sealed class PaymentPluginTokenProvider(IHttpClientFactory clients, IOptions<PaymentPluginOptions> options, TimeProvider timeProvider) : IDisposable
{
    private static readonly TimeSpan RenewalMargin = TimeSpan.FromSeconds(30);

    private readonly SemaphoreSlim gate = new(1, 1);

    private PaymentPluginAccessToken? current;

    public async Task<string> ReadAsync(CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            return (IsFresh(current) ? current! : current = await RequestAsync(cancellationToken)).Value;
        }
        finally
        {
            gate.Release();
        }
    }

    public void Dispose() => gate.Dispose();

    private bool IsFresh(PaymentPluginAccessToken? token) =>
        token is not null && token.ExpiresAt - RenewalMargin > timeProvider.GetUtcNow();

    private async Task<PaymentPluginAccessToken> RequestAsync(CancellationToken cancellationToken)
    {
        using var request = PaymentPluginRequests.CreateTokenRequest(options.Value);
        using var response = await clients.CreateClient(PaymentPluginRequests.ClientName).SendAsync(request, cancellationToken);
        var token = await response.ReadAcceptedAsync<PluginTokenResponse>(cancellationToken);
        return new PaymentPluginAccessToken(token.AccessToken, timeProvider.GetUtcNow().AddSeconds(token.ExpiresIn));
    }
}
