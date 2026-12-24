using System.Security.Cryptography;
using Matrimony.Integrations.Abstractions.Scanning;
using Matrimony.Integrations.Abstractions.Storage;
using Matrimony.SharedKernel.Files;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Requests;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed class EvidenceVault(IFileStorage storage, IMalwareScanner scanner, TimeProvider timeProvider)
{
    public const string Container = "verification-evidence";

    public async Task<StoredEvidence> StoreAsync(VerificationUpload upload, int existingFiles, CancellationToken cancellationToken)
    {
        await using var buffer = await ReadLimitedAsync(upload.Content, cancellationToken);
        var contentType = EvidenceFileRules.Ensure(FileSignatures.Detect(buffer.GetBuffer().AsSpan(0, (int)Math.Min(buffer.Length, FileSignatures.HeaderLength))), buffer.Length, existingFiles);
        var scannerName = await RequireCleanAsync(buffer, cancellationToken);
        var checksum = Convert.ToHexString(SHA256.HashData(buffer.GetBuffer().AsSpan(0, (int)buffer.Length)));
        var stored = await storage.UploadAsync(new StoredFileRequest(Container, SafeFileName(upload.FileName), contentType, Rewind(buffer)), cancellationToken);
        return new StoredEvidence(stored.Key, SafeFileName(upload.FileName), contentType, buffer.Length, checksum, scannerName);
    }

    public Task<Stream> OpenAsync(VerificationEvidence evidence, CancellationToken cancellationToken) =>
        evidence.StorageKey is { } key ? storage.OpenReadAsync(key, cancellationToken) : throw VerificationErrors.Invalid("evidence_deleted", "This file was deleted after the check, as promised to the member.");

    public async Task PurgeAsync(VerificationEvidence evidence, CancellationToken cancellationToken)
    {
        if (evidence.StorageKey is not { } key) return;
        await storage.DeleteAsync(key, cancellationToken);
        evidence.MarkPurged(timeProvider.GetUtcNow());
    }

    public Task DiscardAsync(StoredEvidence stored) => storage.DeleteAsync(stored.StorageKey, CancellationToken.None);

    private async Task<string> RequireCleanAsync(MemoryStream buffer, CancellationToken cancellationToken)
    {
        var scan = await scanner.ScanAsync(Rewind(buffer), cancellationToken);
        return scan.Verdict switch
        {
            MalwareScanVerdict.Clean => scan.ScannerName,
            MalwareScanVerdict.Infected => throw VerificationErrors.Invalid("file_unsafe", "This file was refused by our safety scan. Upload a clean copy."),
            _ => throw VerificationErrors.Invalid("scan_unavailable", "We can't check files right now. Try again in a few minutes."),
        };
    }

    private static async Task<MemoryStream> ReadLimitedAsync(Stream content, CancellationToken cancellationToken)
    {
        var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        return buffer;
    }

    private static MemoryStream Rewind(MemoryStream buffer)
    {
        buffer.Position = 0;
        return buffer;
    }

    private static string SafeFileName(string fileName) =>
        Path.GetFileName(fileName) is { Length: > 0 } name ? name[^Math.Min(name.Length, 150)..] : "document";
}
