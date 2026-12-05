using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Tests;

public sealed class ShortlistComparisonAndSettingsTests
{
    [Fact]
    public void Comparing_one_candidate_is_rejected()
    {
        var error = Assert.Throws<BusinessRuleException>(() => ShortlistComparisonRules.EnsureValidSelection([Guid.NewGuid()], 4));
        Assert.Equal("shortlist.invalid_comparison_count", error.Code);
    }

    [Fact]
    public void Comparing_more_than_the_limit_is_rejected()
    {
        Assert.Throws<BusinessRuleException>(() => ShortlistComparisonRules.EnsureValidSelection([.. Enumerable.Range(0, 5).Select(_ => Guid.NewGuid())], 4));
    }

    [Fact]
    public void Repeated_items_count_once()
    {
        var id = Guid.NewGuid();
        var other = Guid.NewGuid();
        Assert.Equal([id, other], ShortlistComparisonRules.EnsureValidSelection([id, other, id], 2));
    }

    [Fact]
    public void Every_comparison_field_has_a_unique_code()
    {
        Assert.Equal(ShortlistComparisonFields.All.Count, ShortlistComparisonFields.All.Select(field => field.Code).Distinct().Count());
    }

    [Fact]
    public void Updating_settings_keeps_values_that_were_not_sent()
    {
        var settings = ShortlistSettings.CreateDefault();
        settings.Update(new ShortlistSettingsChange(30, 300, null, false, null, null, null, null, null, null, 6, null, null));
        Assert.Equal((30, false, 6, true), (settings.FreeLimit, settings.AllowNotes, settings.MaxCandidatesForComparison, settings.AllowReminders));
    }

    [Fact]
    public void A_comparison_limit_above_ten_is_rejected()
    {
        var settings = ShortlistSettings.CreateDefault();
        Assert.Throws<BusinessRuleException>(() => settings.Update(new ShortlistSettingsChange(20, 200, null, null, null, null, null, null, null, null, 11, null, null)));
    }

    [Fact]
    public void Disabled_features_are_refused()
    {
        var limits = new ShortlistFeatureLimits(false, 1, 100, true, 1, 1, true, 4, true, 1);
        var error = Assert.Throws<BusinessRuleException>(() => limits.EnsureNotesAllowed());
        Assert.Equal("shortlist.feature_disabled", error.Code);
    }
}
