using System.Security.Cryptography;
using System.Text;

namespace Matrimony.SharedKernel.Extensions;

public static class GuidExtensions
{
    private static readonly Guid PlatformNamespace = new("6f1c2b8e-4d3a-5e7f-9a1b-2c3d4e5f6a7b");

    public static Guid ToDeterministicGuid(this string seed)
    {
        var hash = SHA1.HashData([.. PlatformNamespace.ToByteArray(bigEndian: true), .. Encoding.UTF8.GetBytes(seed)]);
        var bytes = hash.AsSpan(0, 16).ToArray();
        bytes[6] = (byte)((bytes[6] & 0x0F) | 0x50);
        bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80);
        return new Guid(bytes, bigEndian: true);
    }
}
