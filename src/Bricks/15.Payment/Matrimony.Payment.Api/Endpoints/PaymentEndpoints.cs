using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.Domain.Rules;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Payment.Api.Endpoints;

public static class PaymentEndpoints
{
    public const string SignatureHeader = "X-Payment-Signature";

    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/payments").WithTags("Payment");
        group.MapGet("/orders/mine", (ClaimsPrincipal user, IPaymentQueryService service, CancellationToken cancellationToken) =>
            service.ListMineAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapGet("/orders/{orderId:guid}", (Guid orderId, ClaimsPrincipal user, IPaymentQueryService service, CancellationToken cancellationToken) =>
            service.FindMineAsync(user.ReadUserId(), orderId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/webhooks/{provider}", async (string provider, HttpRequest request, IPaymentWebhookService service, CancellationToken cancellationToken) =>
            await service.ReceiveAsync(provider, await request.ReadBodyAsync(cancellationToken), request.Headers[SignatureHeader].ToString(), cancellationToken) ? Results.Ok() : Results.BadRequest()).AllowAnonymous();
        return group.MapPaymentAdministrationEndpoints(endpoints);
    }

    private static IEndpointRouteBuilder MapPaymentAdministrationEndpoints(this RouteGroupBuilder group, IEndpointRouteBuilder endpoints)
    {
        group.MapGet("/admin/orders", (IPaymentQueryService service, CancellationToken cancellationToken) =>
            service.ListAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PaymentPermissions.TransactionView));
        group.MapGet("/statistics", (IPaymentQueryService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        return endpoints;
    }
}
