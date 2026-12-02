namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileFileContent(Stream Content, string ContentType, string FileName);
