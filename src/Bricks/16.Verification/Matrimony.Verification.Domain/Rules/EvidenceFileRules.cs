using Matrimony.SharedKernel.Files;

namespace Matrimony.Verification.Domain.Rules;

public static class EvidenceFileRules
{
    private static readonly IReadOnlySet<string> AllowedTypes = new HashSet<string> { FileSignatures.Pdf, FileSignatures.Jpeg, FileSignatures.Png };

    public static string Ensure(string? detectedType, long sizeInBytes, int existingFiles)
    {
        if (existingFiles >= VerificationPolicy.MaximumEvidenceFiles) throw VerificationErrors.Invalid("too_many_files", $"Add at most {VerificationPolicy.MaximumEvidenceFiles} files. Remove one first.");
        if (sizeInBytes is <= 0 or > VerificationPolicy.MaximumEvidenceBytes) throw VerificationErrors.Invalid("file_size", "The file must be smaller than 10 MB.");
        return detectedType is not null && AllowedTypes.Contains(detectedType) ? detectedType : throw VerificationErrors.Invalid("file_type", "Upload a PDF, JPG or PNG file.");
    }
}
