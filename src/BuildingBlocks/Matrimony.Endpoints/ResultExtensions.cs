using Microsoft.AspNetCore.Http;

namespace Matrimony.Endpoints;

public static class ResultExtensions
{
    public static async Task<IResult> ToOkAsync<TValue>(this Task<TValue> task) => Results.Ok(await task);

    public static async Task<IResult> ToOkOrNotFoundAsync<TValue>(this Task<TValue?> task)
        where TValue : class =>
        await task is { } value ? Results.Ok(value) : Results.NotFound();

    public static async Task<IResult> ToNoContentAsync(this Task task)
    {
        await task;
        return Results.NoContent();
    }
}
