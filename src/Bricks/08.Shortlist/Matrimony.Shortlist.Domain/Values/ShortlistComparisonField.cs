using Matrimony.Shortlist.Domain.Enums;

namespace Matrimony.Shortlist.Domain.Values;

public sealed record ShortlistComparisonField(string Code, string Label, ShortlistFieldVisibility Visibility);
