using Matrimony.SharedKernel;

namespace Matrimony.PrivacySafety.Domain.Entities;

public sealed class ConsentText : AuditableEntity
{
    private ConsentText()
    {
    }

    public string PurposeCode { get; private set; } = string.Empty;

    public int Version { get; private set; }

    public string Wording { get; private set; } = string.Empty;

    public DateTimeOffset PublishedOn { get; private set; }

    public Guid? PublishedByUserId { get; private set; }

    public static ConsentText Publish(string purposeCode, int version, string wording, Guid publishedByUserId, DateTimeOffset now) =>
        new() { PurposeCode = purposeCode, Version = version, Wording = wording, PublishedOn = now, PublishedByUserId = publishedByUserId };
}
