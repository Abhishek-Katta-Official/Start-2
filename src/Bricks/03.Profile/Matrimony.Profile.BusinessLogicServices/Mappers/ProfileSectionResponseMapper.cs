using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Sections;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.DTOs.Sections;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileSectionResponseMapper
{
    public static BasicSection MapToSection(this BasicDetails details) =>
        new(details.FirstName, details.LastName, details.Gender?.ToString(), details.DateOfBirth, details.MaritalStatus?.ToString(), details.MiddleName, details.DisplayName, details.NumberOfChildren, details.ChildrenLivingWith?.ToString());

    public static PersonalSection MapToSection(this PersonalDetails details) =>
        new(details.HeightCm, details.MotherTongue, details.Country, details.State, details.City, details.PhysicalStatus, details.Headline);

    public static FamilySection MapToSection(this FamilyDetails details) =>
        new(details.FatherName, details.FatherOccupation, details.MotherName, details.MotherOccupation, details.SiblingCount, details.FamilyType, details.FamilyValues, details.FamilyStatus, details.BrothersCount, details.SistersCount, details.MarriedBrothersCount, details.MarriedSistersCount, details.FamilyIncomeRange, details.NativePlace, details.Description);

    public static CareerSection MapToSection(this CareerDetails details) =>
        new(details.HighestEducation, details.EducationField, details.Occupation, details.Employer, details.AnnualIncomeRange, details.EmploymentType, details.JobTitle, details.Industry, details.WorkCity, details.WorkCountry, details.IncomeDisclosure?.ToString(), details.IncomeCurrency, details.IncomeMinimum, details.IncomeMaximum);

    public static LifestyleSection MapToSection(this LifestyleDetails details) =>
        new(details.Religion, details.Community, details.Caste, details.Diet, details.Smoking, details.Drinking, details.AboutMe, details.BirthStar, details.HasHoroscopeOptIn, details.SubCommunity, details.Gotra, details.ReligiousPractice, details.FitnessLevel, details.Hobbies, details.Interests);

    public static HoroscopeSection MapToSection(this HoroscopeDetails details) =>
        new(details.IsAvailable, details.BirthTime?.ToString("HH:mm"), details.BirthTimeAccuracy?.ToString(), details.BirthPlace, details.Rashi, details.Pada, details.ManglikStatus?.ToString(), details.Notes);

    public static ContactSection MapToSection(this ContactDetails details) =>
        new(details.ContactEmail, details.AlternatePhone, details.IncomeVisibility);

    public static EducationResponse MapToResponse(this ProfileEducation education) =>
        new(education.Id, education.Level, education.Qualification, education.Specialization, education.Institution, education.University, education.Country, education.CompletionYear, education.IsCurrentlyStudying, education.IsPrimary, education.DisplayOrder);

    public static IReadOnlyList<EducationResponse> MapToResponses(this IEnumerable<ProfileEducation> educations) =>
        educations.OrderBy(education => education.DisplayOrder).Select(education => education.MapToResponse()).ToList();
}
