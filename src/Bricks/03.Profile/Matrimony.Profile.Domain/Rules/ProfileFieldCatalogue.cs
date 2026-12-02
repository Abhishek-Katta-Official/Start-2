using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using static Matrimony.Profile.Domain.Enums.ProfileFieldKind;
using static Matrimony.Profile.Domain.Enums.ProfileSection;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileFieldCatalogue
{
    public static readonly IReadOnlyList<ProfileFieldDefinition> Defaults =
    [
        new("basic.firstName", Basic, "First name", Text, profile => profile.Basic.FirstName, 1, Required: true, MaxLength: 100, Searchable: true),
        new("basic.middleName", Basic, "Middle name", Text, profile => profile.Basic.MiddleName, 2, PubliclyVisible: false, MaxLength: 100),
        new("basic.lastName", Basic, "Last name", Text, profile => profile.Basic.LastName, 3, Required: true, PubliclyVisible: false, MaxLength: 100),
        new("basic.displayName", Basic, "Display name", Text, profile => profile.Basic.DisplayName, 4, MaxLength: 150),
        new("basic.gender", Basic, "Gender", Choice, profile => profile.Basic.Gender, 5, Required: true, IsProtected: true, Searchable: true, OptionsSource: "genders"),
        new("basic.dateOfBirth", Basic, "Date of birth", Date, profile => profile.Basic.DateOfBirth, 6, Required: true, PubliclyVisible: false, AllowsPublic: false, IsSensitive: true, IsProtected: true),
        new("basic.maritalStatus", Basic, "Marital status", Choice, profile => profile.Basic.MaritalStatus, 7, Required: true, IsProtected: true, Searchable: true, OptionsSource: "marital-statuses"),
        new("basic.numberOfChildren", Basic, "Number of children", Number, profile => profile.Basic.NumberOfChildren, 8, MinValue: 0, MaxValue: PersonalDetailRules.MaximumChildren),
        new("basic.childrenLivingWith", Basic, "Children living with", Choice, profile => profile.Basic.ChildrenLivingWith, 9, OptionsSource: "children-living-with"),
        new("personal.heightCm", Personal, "Height (cm)", Number, profile => profile.Personal.HeightCm, 10, Required: true, Searchable: true, MinValue: 120, MaxValue: 230),
        new("personal.motherTongue", Personal, "Mother tongue", Text, profile => profile.Personal.MotherTongue, 11, Required: true, Searchable: true, MaxLength: 60),
        new("personal.country", Personal, "Country", Text, profile => profile.Personal.Country, 12, Required: true, MaxLength: 60),
        new("personal.state", Personal, "State", Text, profile => profile.Personal.State, 13, Required: true, MaxLength: 60),
        new("personal.city", Personal, "City", Text, profile => profile.Personal.City, 14, Required: true, Searchable: true, MaxLength: 60),
        new("personal.physicalStatus", Personal, "Physical status", Text, profile => profile.Personal.PhysicalStatus, 15, PubliclyVisible: false, IsSensitive: true, MaxLength: 60),
        new("personal.headline", Personal, "Profile headline", Text, profile => profile.Personal.Headline, 16, MaxLength: 160),
        new("family.fatherName", Family, "Father's name", Text, profile => profile.Family.FatherName, 20, PubliclyVisible: false, MaxLength: 150),
        new("family.fatherOccupation", Family, "Father's occupation", Text, profile => profile.Family.FatherOccupation, 21, MaxLength: 100),
        new("family.motherName", Family, "Mother's name", Text, profile => profile.Family.MotherName, 22, PubliclyVisible: false, MaxLength: 150),
        new("family.motherOccupation", Family, "Mother's occupation", Text, profile => profile.Family.MotherOccupation, 23, MaxLength: 100),
        new("family.familyType", Family, "Family type", Text, profile => profile.Family.FamilyType, 24, MaxLength: 60),
        new("family.familyValues", Family, "Family values", Text, profile => profile.Family.FamilyValues, 25, MaxLength: 60),
        new("family.familyStatus", Family, "Family status", Text, profile => profile.Family.FamilyStatus, 26, MaxLength: 60),
        new("family.brothersCount", Family, "Brothers", Number, profile => profile.Family.BrothersCount, 27, MinValue: 0, MaxValue: FamilyDetailRules.MaximumSiblings),
        new("family.marriedBrothersCount", Family, "Married brothers", Number, profile => profile.Family.MarriedBrothersCount, 28, MinValue: 0, MaxValue: FamilyDetailRules.MaximumSiblings),
        new("family.sistersCount", Family, "Sisters", Number, profile => profile.Family.SistersCount, 29, MinValue: 0, MaxValue: FamilyDetailRules.MaximumSiblings),
        new("family.marriedSistersCount", Family, "Married sisters", Number, profile => profile.Family.MarriedSistersCount, 30, MinValue: 0, MaxValue: FamilyDetailRules.MaximumSiblings),
        new("family.familyIncomeRange", Family, "Family income", Text, profile => profile.Family.FamilyIncomeRange, 31, PubliclyVisible: false, MaxLength: 60),
        new("family.nativePlace", Family, "Native place", Text, profile => profile.Family.NativePlace, 32, MaxLength: 100),
        new("family.description", Family, "About the family", LongText, profile => profile.Family.Description, 33, MaxLength: 2000),
        new("education.records", Education, "Qualifications", Records, profile => profile.Educations.Count, 40),
        new("career.highestEducation", Career, "Highest education", Text, profile => profile.Career.HighestEducation, 50, Searchable: true, MaxLength: 100),
        new("career.educationField", Career, "Field of study", Text, profile => profile.Career.EducationField, 51, MaxLength: 100),
        new("career.employmentType", Career, "Employment type", Text, profile => profile.Career.EmploymentType, 52, MaxLength: 60),
        new("career.occupation", Career, "Occupation", Text, profile => profile.Career.Occupation, 53, MaxLength: 100),
        new("career.jobTitle", Career, "Job title", Text, profile => profile.Career.JobTitle, 54, MaxLength: 150),
        new("career.industry", Career, "Industry", Text, profile => profile.Career.Industry, 55, MaxLength: 100),
        new("career.employer", Career, "Employer", Text, profile => profile.Career.Employer, 56, PubliclyVisible: false, AllowsPublic: false, IsSensitive: true, MaxLength: 200),
        new("career.workCity", Career, "Work city", Text, profile => profile.Career.WorkCity, 57, MaxLength: 60),
        new("career.workCountry", Career, "Work country", Text, profile => profile.Career.WorkCountry, 58, MaxLength: 60),
        new("career.incomeDisclosure", Career, "Income disclosure", Choice, profile => profile.Career.IncomeDisclosure, 59, PubliclyVisible: false, OptionsSource: "income-disclosures"),
        new("career.annualIncomeRange", Career, "Income range", Text, profile => profile.Career.AnnualIncomeRange, 60, MaxLength: 60),
        new("career.incomeCurrency", Career, "Income currency", Text, profile => profile.Career.IncomeCurrency, 61, PubliclyVisible: false, MaxLength: 3),
        new("career.incomeMinimum", Career, "Minimum income", ProfileFieldKind.Decimal, profile => profile.Career.IncomeMinimum, 62, PubliclyVisible: false, AllowsPublic: false, IsSensitive: true, MinValue: 0),
        new("career.incomeMaximum", Career, "Maximum income", ProfileFieldKind.Decimal, profile => profile.Career.IncomeMaximum, 63, PubliclyVisible: false, AllowsPublic: false, IsSensitive: true, MinValue: 0),
        new("lifestyle.religion", Lifestyle, "Religion", Text, profile => profile.Lifestyle.Religion, 70, Required: true, IsSensitive: true, Searchable: true, MaxLength: 60),
        new("lifestyle.community", Lifestyle, "Community", Text, profile => profile.Lifestyle.Community, 71, IsSensitive: true, MaxLength: 60),
        new("lifestyle.subCommunity", Lifestyle, "Sub-community", Text, profile => profile.Lifestyle.SubCommunity, 72, PubliclyVisible: false, IsSensitive: true, MaxLength: 60),
        new("lifestyle.caste", Lifestyle, "Caste", Text, profile => profile.Lifestyle.Caste, 73, PubliclyVisible: false, IsSensitive: true, MaxLength: 60),
        new("lifestyle.gotra", Lifestyle, "Gotra", Text, profile => profile.Lifestyle.Gotra, 74, PubliclyVisible: false, IsSensitive: true, MaxLength: 100),
        new("lifestyle.religiousPractice", Lifestyle, "Religious practice", Text, profile => profile.Lifestyle.ReligiousPractice, 75, PubliclyVisible: false, IsSensitive: true, MaxLength: 60),
        new("lifestyle.diet", Lifestyle, "Diet", Text, profile => profile.Lifestyle.Diet, 76, MaxLength: 60),
        new("lifestyle.smoking", Lifestyle, "Smoking", Text, profile => profile.Lifestyle.Smoking, 77, MaxLength: 60),
        new("lifestyle.drinking", Lifestyle, "Drinking", Text, profile => profile.Lifestyle.Drinking, 78, MaxLength: 60),
        new("lifestyle.fitnessLevel", Lifestyle, "Fitness", Text, profile => profile.Lifestyle.FitnessLevel, 79, MaxLength: 60),
        new("lifestyle.hobbies", Lifestyle, "Hobbies", LongText, profile => profile.Lifestyle.Hobbies, 80, MaxLength: 1000),
        new("lifestyle.interests", Lifestyle, "Interests", LongText, profile => profile.Lifestyle.Interests, 81, MaxLength: 1000),
        new("lifestyle.aboutMe", Lifestyle, "About me", LongText, profile => profile.Lifestyle.AboutMe, 82, MaxLength: 3000),
        new("lifestyle.birthStar", Lifestyle, "Birth star (nakshatra)", Text, profile => profile.Lifestyle.BirthStar, 83, MaxLength: 60),
        new("lifestyle.hasHoroscopeOptIn", Lifestyle, "Use horoscope in matching", ProfileFieldKind.Boolean, profile => profile.Lifestyle.HasHoroscopeOptIn, 84),
        new("horoscope.isAvailable", Horoscope, "Horoscope available", ProfileFieldKind.Boolean, profile => profile.Horoscope.IsAvailable, 90),
        new("horoscope.birthTime", Horoscope, "Birth time", Time, profile => profile.Horoscope.BirthTime, 91, PubliclyVisible: false, IsSensitive: true),
        new("horoscope.birthTimeAccuracy", Horoscope, "Birth time accuracy", Choice, profile => profile.Horoscope.BirthTimeAccuracy, 92, PubliclyVisible: false, OptionsSource: "birth-time-accuracies"),
        new("horoscope.birthPlace", Horoscope, "Birth place", Text, profile => profile.Horoscope.BirthPlace, 93, PubliclyVisible: false, IsSensitive: true, MaxLength: 100),
        new("horoscope.rashi", Horoscope, "Rashi", Text, profile => profile.Horoscope.Rashi, 94, MaxLength: 60),
        new("horoscope.pada", Horoscope, "Pada", Number, profile => profile.Horoscope.Pada, 95, MinValue: 1, MaxValue: 4),
        new("horoscope.manglikStatus", Horoscope, "Manglik", Choice, profile => profile.Horoscope.ManglikStatus, 96, OptionsSource: "manglik-statuses"),
        new("horoscope.notes", Horoscope, "Horoscope notes", LongText, profile => profile.Horoscope.Notes, 97, PubliclyVisible: false, MaxLength: 1000),
        new("photos.approved", Photos, "Approved photos", Records, profile => profile.ApprovedPhotoCount, 100),
        new("contact.contactEmail", Contact, "Contact email", Text, profile => profile.Contact.ContactEmail, 110, PubliclyVisible: false, AllowsPublic: false, IsSensitive: true, MaxLength: 256),
        new("contact.alternatePhone", Contact, "Alternate phone", Text, profile => profile.Contact.AlternatePhone, 111, PubliclyVisible: false, AllowsPublic: false, IsSensitive: true, MaxLength: 20),
        new("contact.incomeVisibility", Contact, "Who sees my income", Text, profile => profile.Contact.IncomeVisibility, 112, PubliclyVisible: false, AllowsPublic: false, MaxLength: 30),
    ];

    public static readonly IReadOnlyDictionary<ProfileSection, int> SectionWeights = new Dictionary<ProfileSection, int>
    {
        [Basic] = 15,
        [Personal] = 15,
        [Family] = 10,
        [Education] = 10,
        [Career] = 15,
        [Lifestyle] = 15,
        [Horoscope] = 5,
        [Photos] = 10,
        [Contact] = 5,
    };

    public static ProfileFieldDefinition Require(string code) =>
        Defaults.FirstOrDefault(field => field.Code == code) ?? throw ProfileErrors.ConfigurationRejected($"Unknown profile field '{code}'.");
}
