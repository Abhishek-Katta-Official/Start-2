using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Tests;

public sealed class ShortlistEntryTests
{
    [Fact]
    public void Organize_records_only_the_values_that_changed()
    {
        var entry = ShortlistTestData.CreateEntry();
        var changes = entry.Organize(ShortlistTestData.OwnerUserId, ShortlistPriority.High, ShortlistReviewStatus.Saved, null);
        Assert.Equal([ShortlistActivityAction.PriorityChanged], changes.Select(change => change.Action));
        Assert.Equal(ShortlistPriority.High, entry.Priority);
    }

    [Fact]
    public void A_member_cannot_shortlist_themselves()
    {
        var draft = new ShortlistEntryDraft(ShortlistTestData.OwnerUserId, null);
        var error = Assert.Throws<BusinessRuleException>(() => ShortlistEntry.Create(ShortlistTestData.CreateShortlist(), draft, ShortlistTestData.OwnerUserId, 0, ShortlistTestData.Now));
        Assert.Equal("shortlist.self", error.Code);
    }

    [Fact]
    public void An_archived_shortlist_accepts_no_new_candidates()
    {
        var shortlist = ShortlistTestData.CreateShortlist();
        shortlist.Archive(ShortlistTestData.Now);
        Assert.Throws<BusinessRuleException>(() => ShortlistTestData.CreateEntry(shortlist));
    }

    [Fact]
    public void The_default_shortlist_cannot_be_archived()
    {
        var shortlist = MemberShortlist.CreateDefault(ShortlistTestData.OwnerUserId, ShortlistTestData.OwnerUserId, ShortlistTestData.Now);
        var error = Assert.Throws<BusinessRuleException>(() => shortlist.Archive(ShortlistTestData.Now));
        Assert.Equal("shortlist.default_locked", error.Code);
    }

    [Fact]
    public void Priority_sort_puts_urgent_candidates_first()
    {
        var low = ShortlistTestData.CreateEntry();
        var urgent = ShortlistTestData.CreateEntry();
        urgent.Organize(ShortlistTestData.OwnerUserId, ShortlistPriority.Urgent, null, null);
        low.Organize(ShortlistTestData.OwnerUserId, ShortlistPriority.Low, null, null);
        Assert.Equal([urgent, low], new[] { low, urgent }.Sort(ShortlistItemSort.Priority));
    }

    [Fact]
    public void Every_activity_action_publishes_an_integration_event()
    {
        Assert.All(Enum.GetValues<ShortlistActivityAction>(), action => Assert.False(string.IsNullOrEmpty(ShortlistActivityEvents.EventTypeFor(action))));
    }
}
