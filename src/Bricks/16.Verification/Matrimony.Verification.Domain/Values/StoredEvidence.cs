namespace Matrimony.Verification.Domain.Values;

public sealed record StoredEvidence(string StorageKey, string FileName, string ContentType, long SizeInBytes, string Checksum, string ScannerName);
