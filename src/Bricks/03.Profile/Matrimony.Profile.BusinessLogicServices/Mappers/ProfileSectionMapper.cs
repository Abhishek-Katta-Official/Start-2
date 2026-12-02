using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Sections;
using Matrimony.Profile.DTOs.Sections;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileSectionMapper
{
    public static BasicDetails MapToDomain(this BasicSection section) =>
        new(section.FirstName, section.LastName, EnumReader.ReadOptional<Gender>(section.Gender, "Gender"), section.DateOfBirth, EnumReader.ReadOptional<MaritalStatus>(section.MaritalStatus, "Marital status"), section.MiddleName, section.DisplayName, section.NumberOfChildren, EnumReader.ReadOptional<ChildrenLivingWith>(section.ChildrenLivingWith, "Children living with"));

    public static PersonalDetails MapToDomain(this PersonalSection section) =>
        new(section.HeightCm, section.MotherTongue, section.Country, section.State, section.City, section.PhysicalStatus, section.Headline);

    public static FamilyDetails MapToDomain(this FamilySection section) =>
        new(section.FatherName, section.FatherOccupation, section.MotherName, section.MotherOccupation, section.SiblingCount, section.FamilyType, section.FamilyValues, section.FamilyStatus, section.BrothersCount, section.SistersCount, section.MarriedBrothersCount, section.MarriedSistersCount, section.FamilyIncomeRange, section.NativePlace, section.Description);

    public static CareerDetails MapToDomain(this CareerSection section) =>
        new(section.HighestEducation, section.EducationField, section.Occupation, section.Employer, section.AnnualIncomeRange, section.EmploymentType, section.JobTitle, section.Industry, section.WorkCity, section.WorkCountry, EnumReader.ReadOptional<IncomeDisclosure>(section.IncomeDisclosure, "Income disclosure"), section.IncomeCurrency, section.IncomeMinimum, section.IncomeMaximum);

    public static LifestyleDetails MapToDomain(this LifestyleSection section) =>
        new(section.Religion, section.Community, section.Caste, section.Diet, section.Smoking, section.Drinking, section.AboutMe, section.BirthStar, section.HasHoroscopeOptIn, section.SubCommunity, section.Gotra, section.ReligiousPractice, section.FitnessLevel, section.Hobbies, section.Interests);

    public static HoroscopeDetails MapToDomain(this HoroscopeSection section) =>
        new(section.IsAvailable, BirthTimeReader.Read(section.BirthTime), EnumReader.ReadOptional<BirthTimeAccuracy>(section.BirthTimeAccuracy, "Birth time accuracy"), section.BirthPlace, section.Rashi, section.Pada, EnumReader.ReadOptional<ManglikStatus>(section.ManglikStatus, "Manglik status"), section.Notes);

    public static ContactDetails MapToDomain(this ContactSection section) =>
        new(section.ContactEmail, section.AlternatePhone, section.IncomeVisibility);

    public static EducationDetails MapToDomain(this EducationSection section) =>
        new(section.Level, section.Qualification, section.Specialization, section.Institution, section.University, section.Country, section.CompletionYear, section.IsCurrentlyStudying, section.IsPrimary, section.DisplayOrder);
}
