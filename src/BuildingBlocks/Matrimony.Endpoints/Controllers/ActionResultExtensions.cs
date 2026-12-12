using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Endpoints.Controllers;

public static class ActionResultExtensions
{
    public static async Task<ActionResult<TValue>> ToOkOrNotFoundResultAsync<TValue>(this Task<TValue?> task)
        where TValue : class =>
        await task is { } value ? new OkObjectResult(value) : new NotFoundResult();

    public static async Task<IActionResult> ToNoContentResultAsync(this Task task)
    {
        await task;
        return new NoContentResult();
    }

    public static async Task<IActionResult> ToOkOrBadRequestResultAsync(this Task<bool> task) =>
        await task ? new OkResult() : new BadRequestResult();
}
