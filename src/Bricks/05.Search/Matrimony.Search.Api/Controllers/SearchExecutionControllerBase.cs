using Matrimony.Endpoints;
using Matrimony.Search.Api.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Search.Api.Controllers;

public abstract class SearchExecutionControllerBase(ICandidateSearchService service) : ControllerBase
{
    protected abstract SearchTargetReader Target { get; }

    [HttpGet("filters")]
    public Task<IResult> ListFiltersAsync(CancellationToken cancellationToken) =>
        service.ListFiltersAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("filters/{fieldCode}/options")]
    public Task<IResult> ListOptionsAsync(string fieldCode, CancellationToken cancellationToken) =>
        service.ListOptionsAsync(Target.Read(HttpContext), fieldCode, cancellationToken).ToOkAsync();

    [HttpPost("validate")]
    public Task<IResult> ValidateAsync(ExecuteSearchRequest request, CancellationToken cancellationToken) =>
        service.ValidateAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPost("execute")]
    public Task<IResult> ExecuteAsync(ExecuteSearchRequest request, CancellationToken cancellationToken) =>
        service.ExecuteAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();
}
