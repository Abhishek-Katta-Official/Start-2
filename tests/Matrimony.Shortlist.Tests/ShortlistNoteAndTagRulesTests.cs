using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.Tests;

public sealed class ShortlistNoteAndTagRulesTests
{
    [Fact]
    public void A_note_longer_than_the_configured_limit_is_rejected()
    {
        var error = Assert.Throws<BusinessRuleException>(() => ShortlistNoteRules.NormalizeText(new string('a', 51), 50));
        Assert.Equal("shortlist.note_limit_exceeded", error.Code);
    }

    [Fact]
    public void An_empty_note_is_rejected()
    {
        Assert.Throws<BusinessRuleException>(() => ShortlistNoteRules.NormalizeText("   ", 50));
    }

    [Fact]
    public void Editing_a_note_keeps_its_author_and_records_the_edit()
    {
        var note = ShortlistNote.Create(ShortlistTestData.CreateEntry(), ShortlistTestData.OwnerUserId, " Check horoscope ", 100, ShortlistTestData.Now);
        note.Edit("Horoscope matches", 100, ShortlistTestData.Now.AddHours(1));
        Assert.Equal(("Horoscope matches", ShortlistTestData.OwnerUserId), (note.Text, note.AuthorUserId));
        Assert.Equal(ShortlistTestData.Now.AddHours(1), note.EditedOn);
    }

    [Fact]
    public void Tag_names_are_unique_ignoring_case()
    {
        var existing = new[] { ShortlistTag.Create(ShortlistTestData.OwnerUserId, "Family Approved", null) };
        var error = Assert.Throws<BusinessRuleException>(() => ShortlistTagRules.EnsureUniqueName(existing, "family approved", null));
        Assert.Equal("shortlist.tag_duplicate", error.Code);
    }

    [Fact]
    public void Renaming_a_tag_to_its_own_name_is_allowed()
    {
        var tag = ShortlistTag.Create(ShortlistTestData.OwnerUserId, "Career", null);
        Assert.Equal("CAREER", ShortlistTagRules.EnsureUniqueName([tag], "CAREER", tag.Id));
    }

    [Theory]
    [InlineData("#b8893b", "#B8893B")]
    [InlineData(null, null)]
    public void Tag_colours_are_hex_codes(string? color, string? expected)
    {
        Assert.Equal(expected, ShortlistTagRules.NormalizeColor(color));
    }

    [Fact]
    public void An_invalid_tag_colour_is_rejected()
    {
        Assert.Throws<BusinessRuleException>(() => ShortlistTagRules.NormalizeColor("gold"));
    }

    [Fact]
    public void Built_in_tags_cannot_be_renamed()
    {
        var tag = ShortlistTag.CreateSystemDefined(ShortlistTestData.OwnerUserId, "Horoscope");
        var error = Assert.Throws<BusinessRuleException>(() => tag.Rename("Stars", null));
        Assert.Equal("shortlist.tag_system_defined", error.Code);
    }
}
