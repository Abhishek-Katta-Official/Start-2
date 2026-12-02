using System.Text.Json;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberRegistration : AuditableEntity
{
    private MemberRegistration()
    {
    }

    public Guid MemberId { get; private set; }

    public Guid MemberSourceId { get; private set; }

    public RegistrationKind RegistrationKind { get; private set; }

    public RegistrationChannel RegistrationChannel { get; private set; }

    public Guid? RegisteredByUserId { get; private set; }

    public string? RegistrationReference { get; private set; }

    public Guid? ReferralMemberId { get; private set; }

    public DateTimeOffset RegisteredOn { get; private set; }

    public RegistrationStatus RegistrationStatus { get; private set; }

    public string? IdempotencyKey { get; private set; }

    public string? RegistrationMetadata { get; private set; }

    public static MemberRegistration Complete(Guid memberId, MemberSource source, RegistrationKind kind, RegistrationChannel channel, string? reference, Guid? referralMemberId, string? idempotencyKey, ChangeContext context) => new()
    {
        MemberId = memberId,
        MemberSourceId = source.Id,
        RegistrationKind = kind,
        RegistrationChannel = channel,
        RegisteredByUserId = context.ActorUserId,
        RegistrationReference = reference,
        ReferralMemberId = referralMemberId,
        RegisteredOn = context.Now,
        RegistrationStatus = RegistrationStatus.Completed,
        IdempotencyKey = idempotencyKey
    };

    public void AttachMetadata(IReadOnlyDictionary<string, string>? metadata) =>
        RegistrationMetadata = metadata is null || metadata.Count == 0
            ? null
            : JsonSerializer.Serialize(metadata.Where(pair => !string.IsNullOrWhiteSpace(pair.Value)).Take(20).ToDictionary(pair => pair.Key, pair => pair.Value));

    public void MoveTo(Guid memberId) => MemberId = memberId;
}
