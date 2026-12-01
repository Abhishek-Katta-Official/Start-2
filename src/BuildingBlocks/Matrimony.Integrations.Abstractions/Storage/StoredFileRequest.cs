namespace Matrimony.Integrations.Abstractions.Storage;

public sealed record StoredFileRequest(string Container, string FileName, string ContentType, Stream Content);
