namespace Matrimony.Integrations.Abstractions.Storage;

public sealed record StoredFile(string Key, string ContentType, long SizeInBytes);
