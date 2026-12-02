using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Sections;
using Matrimony.SharedKernel;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class ProfileSectionRuleTests
{
    [Fact]
    public void MarriedBrothersCannotExceedBrothers() =>
        Assert.Throws<BusinessRuleException>(() => NewProfile().UpdateFamily(FamilyDetails.Empty with { BrothersCount = 1, MarriedBrothersCount = 2 }, MemberChange));

    [Fact]
    public void SiblingCountFollowsBrothersAndSisters()
    {
        var profile = NewProfile();
        profile.UpdateFamily(FamilyDetails.Empty with { BrothersCount = 2, SistersCount = 1 }, MemberChange);
        Assert.Equal(3, profile.Family.SiblingCount);
    }

    [Fact]
    public void NeverMarriedCandidatesCannotRecordChildren() =>
        Assert.Throws<BusinessRuleException>(() => NewProfile().UpdateBasic(CompleteBasic with { NumberOfChildren = 1 }, MemberChange));

    [Fact]
    public void DivorcedCandidatesCanRecordChildren()
    {
        var profile = NewProfile();
        profile.UpdateBasic(CompleteBasic with { MaritalStatus = MaritalStatus.Divorced, NumberOfChildren = 1, ChildrenLivingWith = ChildrenLivingWith.WithMe }, MemberChange);
        Assert.Equal(ChildrenLivingWith.WithMe, profile.Basic.ChildrenLivingWith);
    }

    [Fact]
    public void IncomeMaximumMustBeAtLeastTheMinimum() =>
        Assert.Throws<BusinessRuleException>(() => NewProfile().UpdateCareer(CareerDetails.Empty with { IncomeDisclosure = IncomeDisclosure.Annual, IncomeCurrency = "INR", IncomeMinimum = 900000, IncomeMaximum = 500000 }, MemberChange));

    [Fact]
    public void NotDisclosedIncomeClearsTheAmounts()
    {
        var profile = NewProfile();
        profile.UpdateCareer(CareerDetails.Empty with { IncomeDisclosure = IncomeDisclosure.NotDisclosed, IncomeCurrency = "INR", IncomeMinimum = 500000, AnnualIncomeRange = "5-10 LPA" }, MemberChange);
        Assert.Equal((null, null), (profile.Career.IncomeMinimum, profile.Career.AnnualIncomeRange));
    }

    [Fact]
    public void PadaMustBeBetweenOneAndFour() =>
        Assert.Throws<BusinessRuleException>(() => NewProfile().UpdateHoroscope(HoroscopeDetails.Empty with { Pada = 5 }, MemberChange));

    [Fact]
    public void UnknownBirthTimeIsMarkedUncertain()
    {
        var profile = NewProfile();
        profile.UpdateHoroscope(HoroscopeDetails.Empty with { IsAvailable = true, BirthTime = new TimeOnly(6, 45), BirthTimeAccuracy = BirthTimeAccuracy.Unknown }, MemberChange);
        Assert.Equal((null, true), (profile.Horoscope.BirthTime, profile.Horoscope.IsBirthTimeUncertain));
    }

    [Fact]
    public void OnlyOneEducationRecordIsPrimary()
    {
        var profile = NewProfile();
        profile.AddEducation(new EducationDetails("Bachelors", "B.Tech", null, null, null, null, 2016, false, false, 0), MemberChange);
        profile.AddEducation(new EducationDetails("Masters", "M.Tech", null, null, null, null, 2018, false, true, 1), MemberChange);
        Assert.Equal("Masters", Assert.Single(profile.Educations, education => education.IsPrimary).Level);
    }

    [Fact]
    public void FinishedEducationCannotEndInTheFuture() =>
        Assert.Throws<BusinessRuleException>(() => NewProfile().AddEducation(new EducationDetails("Masters", null, null, null, null, null, 2028, false, false, 0), MemberChange));
}
