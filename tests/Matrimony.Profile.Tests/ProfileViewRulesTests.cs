using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class ProfileViewRulesTests
{
    private static readonly Guid Viewer = Guid.Parse("00000000-0000-0000-0000-0000000000d1");

    private static ProfileViewerContext MemberViewer(params Guid[] withheld) => new(Viewer, false, withheld.ToHashSet(), false);

    [Fact]
    public void OwnerSeesTheirOwnDraftProfile() =>
        Assert.True(ProfileViewRules.IsOwnedByOrOpenTo(NewProfile(), MemberViewer() with { ViewerUserId = Owner }));

    [Fact]
    public void PublishedProfileIsOpenToAnotherMember() =>
        Assert.True(ProfileViewRules.IsOwnedByOrOpenTo(PublishedProfile(), MemberViewer()));

    [Fact]
    public void DraftProfileIsNotOpenToAnotherMember() =>
        Assert.False(ProfileViewRules.IsOwnedByOrOpenTo(CompleteProfile(), MemberViewer()));

    [Fact]
    public void WithheldOwnerIsNotOpenToTheViewer() =>
        Assert.False(ProfileViewRules.IsOwnedByOrOpenTo(PublishedProfile(), MemberViewer(Owner)));

    [Fact]
    public void RestrictedViewerSeesNoOtherProfile() =>
        Assert.False(ProfileViewRules.IsOwnedByOrOpenTo(PublishedProfile(), ProfileViewerContext.FailClosed(Viewer, false)));
}
