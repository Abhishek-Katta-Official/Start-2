namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileUploadFile(string StorageKey, string FileName, string ContentType, long SizeInBytes);
