using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Rules;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Search.Tests;

public sealed class VerifiedDetailsFilterTests
{
    [Theory]
    [InlineData(VerificationTypeCodes.Education, true)]
    [InlineData(VerificationTypeCodes.Employment, false)]
    public void FindsOnlyMembersWithTheChosenCheck(string typeCode, bool expected) =>
        Assert.Equal(expected, SearchTestData.Matches(SearchTestData.Among(SearchFieldCodes.VerifiedDetails, typeCode), Checked(VerificationTypeCodes.Age, VerificationTypeCodes.Education)));

    [Fact]
    public void AnyOfTheChosenChecksIsEnough() =>
        Assert.True(SearchTestData.Matches(SearchTestData.Among(SearchFieldCodes.VerifiedDetails, VerificationTypeCodes.Employment, VerificationTypeCodes.Age), Checked(VerificationTypeCodes.Age)));

    [Fact]
    public void LeavesOutMembersWithoutAnyCheck() =>
        Assert.False(SearchTestData.Matches(SearchTestData.Among(SearchFieldCodes.VerifiedDetails, VerificationTypeCodes.Age), Checked()));

    [Fact]
    public void ReadsBackTheStoredList() =>
        Assert.Equal([VerificationTypeCodes.Age, VerificationTypeCodes.Education], VerifiedTypeList.Read(VerifiedTypeList.Write([VerificationTypeCodes.Education, VerificationTypeCodes.Age])));

    private static CandidateSearchDocument Checked(params string[] typeCodes)
    {
        var document = SearchTestData.Document(SearchTestData.Facts());
        document.ApplyVerification(typeCodes);
        return document;
    }
}
