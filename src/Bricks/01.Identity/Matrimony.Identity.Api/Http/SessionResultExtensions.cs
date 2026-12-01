using Matrimony.Identity.DTOs.Responses;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Identity.Api.Http;

public static class SessionResultExtensions
{
    public static async Task<IResult> ToSessionResultAsync(this Task<SessionResponse> task, HttpContext http)
    {
        var session = await task;
        if (http.IsNative()) return Results.Ok(session);
        RefreshTokenCookie.Write(http, session.RefreshToken!, session.RefreshTokenExpiresOn);
        return Results.Ok(session with { RefreshToken = null });
    }

    public static async Task<IResult> ToSignedOutResultAsync<TValue>(this Task<TValue> task, HttpContext http)
    {
        var value = await task;
        RefreshTokenCookie.Clear(http);
        return Results.Ok(value);
    }
}
