namespace Matrimony.Verification.DTOs.Requests;

public sealed record VerificationUpload(string FileName, Stream Content);
