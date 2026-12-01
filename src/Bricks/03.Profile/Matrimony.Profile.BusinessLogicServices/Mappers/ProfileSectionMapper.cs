using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Sections;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileSectionMapper
{
    public static BasicDetails MapToDomain(this BasicSection section) =>
        new(section.FirstName, section.LastName, EnumReader.ReadOptional<Gender>(section.Gender, "Gender"), section.DateOfBirth, EnumReader.ReadOptional<MaritalStatus>(section.MaritalStatus, "Marital status"));

    public static PersonalDetails MapToDomain(this PersonalSection section) =>
        new(section.HeightCm, section.MotherTongue, section.Country, section.State, section.City);

    public static FamilyDetails MapToDomain(this FamilySection section) =>
        new(section.FatherName, section.FatherOccupation, section.MotherName, section.MotherOccupation, section.SiblingCount, section.FamilyType, section.FamilyValues);

    public static CareerDetails MapToDomain(this CareerSection section) =>
        new(section.HighestEducation, section.EducationField, section.Occupation, section.Employer, section.AnnualIncomeRange);

    public static LifestyleDetails MapToDomain(this LifestyleSection section) =>
        new(section.Religion, section.Community, section.Caste, section.Diet, section.Smoking, section.Drinking, section.AboutMe, section.BirthStar, section.HasHoroscopeOptIn);

    public static ContactDetails MapToDomain(this ContactSection section) =>
        new(section.ContactEmail, section.AlternatePhone, section.IncomeVisibility);

    public static BasicSection MapToSection(this BasicDetails details) =>
        new(details.FirstName, details.LastName, details.Gender?.ToString(), details.DateOfBirth, details.MaritalStatus?.ToString());

    public static PersonalSection MapToSection(this PersonalDetails details) =>
        new(details.HeightCm, details.MotherTongue, details.Country, details.State, details.City);

    public static FamilySection MapToSection(this FamilyDetails details) =>
        new(details.FatherName, details.FatherOccupation, details.MotherName, details.MotherOccupation, details.SiblingCount, details.FamilyType, details.FamilyValues);

    public static CareerSection MapToSection(this CareerDetails details) =>
        new(details.HighestEducation, details.EducationField, details.Occupation, details.Employer, details.AnnualIncomeRange);

    public static LifestyleSection MapToSection(this LifestyleDetails details) =>
        new(details.Religion, details.Community, details.Caste, details.Diet, details.Smoking, details.Drinking, details.AboutMe, details.BirthStar, details.HasHoroscopeOptIn);

    public static ContactSection MapToSection(this ContactDetails details) =>
        new(details.ContactEmail, details.AlternatePhone, details.IncomeVisibility);
}
