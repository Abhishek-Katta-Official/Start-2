namespace Matrimony.Profile.DTOs.Requests;

public sealed record ProfileUpload(string FileName, long Length, Stream Content, string? Kind);
