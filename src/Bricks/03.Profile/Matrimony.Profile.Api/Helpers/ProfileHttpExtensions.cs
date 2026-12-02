using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Profile.Api.Helpers;

public static class ProfileHttpExtensions
{
    public static int? ReadExpectedVersion(this HttpContext http) =>
        int.TryParse(http.Request.Headers.IfMatch.ToString().Replace("W/", string.Empty).Trim('"', ' '), out var version) ? version : null;

    public static ProfileUpload ToUpload(this IFormFile file, string? kind) =>
        new(file.FileName, file.Length, file.OpenReadStream(), kind);

    public static async Task<IResult> ToFileAsync(this Task<ProfileFileContent> task)
    {
        var file = await task;
        return Results.Stream(file.Content, file.ContentType, enableRangeProcessing: false);
    }
}
