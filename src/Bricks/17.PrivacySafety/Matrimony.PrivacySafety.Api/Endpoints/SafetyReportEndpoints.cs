using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.PrivacySafety.Api.Endpoints;

public static class SafetyReportEndpoints
{
    public static RouteGroupBuilder MapSafetyReportEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/reports", (SubmitSafetyReportRequest request, ClaimsPrincipal user, ISafetyReportService service, CancellationToken cancellationToken) =>
            service.SubmitAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        group.MapGet("/reports", (ClaimsPrincipal user, ISafetyReportService service, CancellationToken cancellationToken) => service.ListMineAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapGet("/reports/{reportId:guid}", (Guid reportId, ClaimsPrincipal user, ISafetyReportService service, CancellationToken cancellationToken) =>
            service.FindMineAsync(user.ReadUserId(), reportId, cancellationToken).ToOkAsync());
        group.MapGet("/restrictions", (ClaimsPrincipal user, IRestrictionService service, CancellationToken cancellationToken) => service.ListMineAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapPost("/restrictions/{restrictionId:guid}/appeal", (Guid restrictionId, SubmitAppealRequest request, ClaimsPrincipal user, IRestrictionService service, CancellationToken cancellationToken) =>
            service.AppealAsync(user.ReadUserId(), restrictionId, request, cancellationToken).ToOkAsync());
        return group;
    }
}
