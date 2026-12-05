using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;
using Matrimony.Shortlist.DTOs.Responses;

namespace Matrimony.Shortlist.BusinessLogicServices.Mappers;

public static class ShortlistComparisonMapper
{
    private static readonly IReadOnlyDictionary<string, Func<MatchProfileSnapshot, string?>> ProfileValues = new Dictionary<string, Func<MatchProfileSnapshot, string?>>
    {
        ["age"] = profile => profile.Age is { } age ? $"{age} years" : null,
        ["height"] = profile => profile.HeightCm is { } height ? $"{height} cm" : null,
        ["maritalStatus"] = profile => profile.MaritalStatus,
        ["religion"] = profile => profile.Religion,
        ["motherTongue"] = profile => profile.MotherTongue,
        ["location"] = profile => JoinPresent(profile.City, profile.State),
        ["education"] = profile => profile.HighestEducation,
        ["occupation"] = profile => profile.Occupation,
        ["income"] = profile => profile.AnnualIncomeRange,
        ["family"] = profile => JoinPresent(profile.FamilyType, profile.FamilyValues),
        ["diet"] = profile => profile.Diet,
        ["smoking"] = profile => profile.Smoking,
        ["drinking"] = profile => profile.Drinking,
        ["horoscope"] = profile => profile.HasHoroscopeOptIn ? profile.BirthStar ?? "Shared" : null,
    };

    public static IReadOnlyList<ShortlistComparisonFieldResponse> MapToFieldResponses(this IReadOnlyList<ShortlistComparisonField> fields) =>
        fields.Select(field => new ShortlistComparisonFieldResponse(field.Code, field.Label, field.Visibility.ToString())).ToList();

    public static ShortlistComparisonResponse MapToComparison(this ShortlistComparisonContext context) =>
        new(
            context.Entries.Select(entry => MapCandidate(entry, context.Profiles.GetValueOrDefault(entry.CandidateUserId))).ToList(),
            ShortlistComparisonFields.All.Select(field => new ShortlistComparisonRowResponse(field.Code, field.Label, context.Entries.Select(entry => ReadValue(field, entry, context)).ToList())).ToList(),
            context.MaxCandidates);

    private static ShortlistComparisonCandidateResponse MapCandidate(ShortlistEntry entry, MatchProfileSnapshot? profile) =>
        new(entry.Id, entry.CandidateUserId, profile?.DisplayName ?? ShortlistComparisonRules.NotAvailable, profile?.Initials ?? "?", profile is not null);

    private static string ReadValue(ShortlistComparisonField field, ShortlistEntry entry, ShortlistComparisonContext context) =>
        context.Profiles.GetValueOrDefault(entry.CandidateUserId) is not { } profile ? ShortlistComparisonRules.NotAvailable
        : field.Visibility switch
        {
            ShortlistFieldVisibility.Matching => context.Scores?.GetValueOrDefault(entry.CandidateUserId) is { } score ? $"{score.Percent}%" : ShortlistComparisonRules.NotAvailable,
            ShortlistFieldVisibility.Interest => context.ConnectedCandidates.Contains(entry.CandidateUserId) ? "Connected" : "Not connected",
            ShortlistFieldVisibility.Connection when !context.ConnectedCandidates.Contains(entry.CandidateUserId) => ShortlistComparisonRules.NotAvailable,
            _ => ProfileValues[field.Code](profile) ?? ShortlistComparisonRules.NotProvided,
        };

    private static string? JoinPresent(params string?[] values) =>
        string.Join(" · ", values.Where(value => !string.IsNullOrWhiteSpace(value))) is { Length: > 0 } joined ? joined : null;
}
