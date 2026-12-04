using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Interest.Domain.Entities;

public sealed class InterestPolicy : AuditableEntity
{
    public const int NotesMaxLength = 500;

    private InterestPolicy()
    {
    }

    public InterestPolicyScope Scope { get; private set; }

    public Guid? ScopeId { get; private set; }

    public InterestPolicyStatus Status { get; private set; }

    public int Version { get; private set; }

    public InterestPolicySettings Settings { get; private set; } = InterestPolicySettings.Default;

    public string? Notes { get; private set; }

    public DateTimeOffset? EffectiveFrom { get; private set; }

    public DateTimeOffset? EffectiveTo { get; private set; }

    public Guid? PublishedByUserId { get; private set; }

    public static InterestPolicy CreateDraft(InterestPolicyScope scope, Guid? scopeId, int version, InterestPolicySettings settings, string? notes) =>
        new()
        {
            Scope = scope,
            ScopeId = scope == InterestPolicyScope.Platform ? null : scopeId ?? throw new BusinessRuleException("interest.policy_scope_required", "Choose the tenant or branch this policy applies to."),
            Status = InterestPolicyStatus.Draft,
            Version = version,
            Settings = InterestPolicyRules.EnsureValid(settings),
            Notes = NormalizeNotes(notes),
        };

    public void Update(InterestPolicySettings settings, string? notes)
    {
        EnsureDraft();
        (Settings, Notes) = (InterestPolicyRules.EnsureValid(settings), NormalizeNotes(notes));
    }

    public void Publish(Guid publishedByUserId, DateTimeOffset now)
    {
        EnsureDraft();
        (Status, EffectiveFrom, PublishedByUserId) = (InterestPolicyStatus.Published, now, publishedByUserId);
    }

    public void Supersede(DateTimeOffset now) => (Status, EffectiveTo) = (InterestPolicyStatus.Superseded, now);

    private void EnsureDraft()
    {
        if (Status != InterestPolicyStatus.Draft) throw new BusinessRuleException("interest.policy_not_draft", "Only a draft policy can be changed or published. Create a new draft instead.");
    }

    private static string? NormalizeNotes(string? notes) =>
        notes.TrimToNull() is { Length: > NotesMaxLength } ? throw new BusinessRuleException("interest.policy_notes_too_long", $"Notes can be at most {NotesMaxLength} characters.") : notes.TrimToNull();
}
