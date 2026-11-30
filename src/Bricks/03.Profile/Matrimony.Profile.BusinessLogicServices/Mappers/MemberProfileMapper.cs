using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.Profile.Models.ValueObjects;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class MemberProfileMapper
{
    public static MyProfileResponse MapToMine(this MemberProfile profile) =>
        new(
            profile.Id,
            profile.Status.ToString(),
            profile.CalculateCompletionPercent(),
            profile.ListCompletedSections().Select(section => section.ToString()).ToList(),
            profile.ListMissingMandatoryFields(),
            profile.RejectionReason,
            profile.SubmittedOn,
            profile.ReviewedOn,
            new BasicSection(profile.FirstName, profile.LastName, profile.Gender?.ToString(), profile.DateOfBirth, profile.MaritalStatus?.ToString()),
            new PersonalSection(profile.HeightCm, profile.MotherTongue, profile.Country, profile.State, profile.City),
            new FamilySection(profile.FatherName, profile.FatherOccupation, profile.MotherName, profile.MotherOccupation, profile.SiblingCount, profile.FamilyType, profile.FamilyValues),
            new CareerSection(profile.HighestEducation, profile.EducationField, profile.Occupation, profile.Employer, profile.AnnualIncomeRange),
            new LifestyleSection(profile.Religion, profile.Community, profile.Caste, profile.Diet, profile.Smoking, profile.Drinking, profile.AboutMe),
            new ContactSection(profile.ContactEmail, profile.AlternatePhone, profile.IncomeVisibility));

    public static ProfileCardResponse MapToCard(this MemberProfile profile, DateOnly today, MatchEvaluation? evaluation = null)
    {
        var firstName = profile.FirstName ?? "Member";
        var lastInitial = string.IsNullOrEmpty(profile.LastName) ? string.Empty : $" {profile.LastName[0]}.";
        var initials = $"{firstName[0]}{(string.IsNullOrEmpty(profile.LastName) ? string.Empty : profile.LastName[0].ToString())}".ToUpperInvariant();

        return new ProfileCardResponse(
            profile.Id,
            profile.OwnerUserId,
            $"{firstName}{lastInitial}",
            initials,
            profile.CalculateAge(today),
            profile.Gender?.ToString(),
            profile.HeightCm,
            profile.City,
            profile.State,
            profile.Religion,
            profile.Community,
            profile.MotherTongue,
            profile.HighestEducation,
            profile.Occupation,
            profile.MaritalStatus?.ToString(),
            profile.Status.ToString(),
            profile.CalculateCompletionPercent(),
            profile.SubmittedOn,
            evaluation?.Score,
            evaluation?.MatchedCriteria ?? []);
    }

    public static MemberProfileStatisticsResponse MapToResponse(this MemberProfileStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
