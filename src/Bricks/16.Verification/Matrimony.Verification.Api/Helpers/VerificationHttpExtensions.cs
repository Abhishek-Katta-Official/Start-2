using Matrimony.Verification.DTOs.Requests;
using Matrimony.Verification.DTOs.Responses;
using Microsoft.AspNetCore.Http;

namespace Matrimony.Verification.Api.Helpers;

public static class VerificationHttpExtensions
{
    public static VerificationUpload ToUpload(this IFormFile file) => new(file.FileName, file.OpenReadStream());

    public static async Task<IResult> ToPrivateFileAsync(this Task<VerificationEvidenceContent> task, HttpResponse response)
    {
        var file = await task;
        response.Headers.CacheControl = "no-store";
        response.Headers.XContentTypeOptions = "nosniff";
        return Results.Stream(file.Content, file.ContentType, enableRangeProcessing: false);
    }
}
