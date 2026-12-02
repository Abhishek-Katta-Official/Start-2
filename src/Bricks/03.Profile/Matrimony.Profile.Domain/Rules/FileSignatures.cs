namespace Matrimony.Profile.Domain.Rules;

public static class FileSignatures
{
    public const string Jpeg = "image/jpeg";
    public const string Png = "image/png";
    public const string Webp = "image/webp";
    public const string Pdf = "application/pdf";
    public const int HeaderLength = 12;

    public static string? Detect(ReadOnlySpan<byte> header) =>
        header.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }) ? Jpeg
        : header.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }) ? Png
        : header.Length >= HeaderLength && header[..4].SequenceEqual("RIFF"u8) && header[8..12].SequenceEqual("WEBP"u8) ? Webp
        : header.StartsWith("%PDF-"u8) ? Pdf
        : null;
}
