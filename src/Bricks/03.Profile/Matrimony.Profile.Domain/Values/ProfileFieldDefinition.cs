using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileFieldDefinition(
    string Code,
    ProfileSection Section,
    string Label,
    ProfileFieldKind Kind,
    Func<MemberProfile, object?> Read,
    int DisplayOrder,
    bool Required = false,
    bool PubliclyVisible = true,
    bool AllowsPublic = true,
    bool IsSensitive = false,
    bool IsProtected = false,
    bool Searchable = false,
    decimal? MinValue = null,
    decimal? MaxValue = null,
    int? MaxLength = null,
    string? OptionsSource = null)
{
    public bool HasNumericRange => Kind is ProfileFieldKind.Number or ProfileFieldKind.Decimal;

    public bool HasTextLength => Kind is ProfileFieldKind.Text or ProfileFieldKind.LongText;
}
