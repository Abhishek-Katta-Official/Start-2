using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Tests;

public sealed class PreferenceLifecycleTests
{
    [Fact]
    public void NewSetIsDraft() => Assert.Equal(PreferenceSetStatus.Draft, PreferenceTestData.Draft([]).Status);

    [Fact]
    public void ActivationPublishesFirstVersion()
    {
        var preference = PreferenceTestData.Active(PreferenceTestData.Basics());
        Assert.Equal((PreferenceSetStatus.Active, 1, false), (preference.Status, preference.CurrentVersionNumber!.Value, preference.HasUnpublishedChanges));
    }

    [Fact]
    public void EditingActiveSetKeepsPublishedVersion()
    {
        var preference = PreferenceTestData.Active(PreferenceTestData.Basics());
        preference.ReplaceCriteria([], 0);
        Assert.Equal((2, true, PreferenceSetStatus.Active), (preference.PublishedCriteria.Count, preference.HasUnpublishedChanges, preference.Status));
    }

    [Fact]
    public void PausedSetIsNotInEffect()
    {
        var preference = PreferenceTestData.Active(PreferenceTestData.Basics());
        preference.Pause(PreferenceTestData.Now);
        Assert.False(preference.IsInEffect(PreferenceTestData.Now));
    }

    [Fact]
    public void SetPastEndDateIsNotInEffectEvenBeforeExpiryJob()
    {
        var preference = PreferenceTestData.Active(PreferenceTestData.Basics());
        preference.ChangeSettings(new PreferenceSettings("Mine", null, PreferenceVisibility.Private, null, PreferenceTestData.Now.AddDays(-1)));
        Assert.Equal((false, true), (preference.IsInEffect(PreferenceTestData.Now), preference.IsDueToExpire(PreferenceTestData.Now)));
    }

    [Fact]
    public void ArchivedSetCannotBeActivatedOrEdited()
    {
        var preference = PreferenceTestData.Active(PreferenceTestData.Basics());
        preference.Archive(PreferenceTestData.Now);
        Assert.Throws<BusinessRuleException>(() => preference.ReplaceCriteria([], 0));
    }

    [Fact]
    public void RestoringPublishedSetLeavesItPaused()
    {
        var preference = PreferenceTestData.Active(PreferenceTestData.Basics());
        preference.Archive(PreferenceTestData.Now);
        preference.Restore(PreferenceTestData.Now);
        Assert.Equal(PreferenceSetStatus.Paused, preference.Status);
    }

    [Fact]
    public void StaleRevisionIsRejected()
    {
        var preference = PreferenceTestData.Draft([]);
        Assert.Throws<BusinessRuleException>(() => preference.EnsureRevision(preference.Revision - 1));
    }
}
