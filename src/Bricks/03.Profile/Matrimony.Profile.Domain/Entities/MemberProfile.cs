using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class MemberProfile : AuditableEntity
{
    private MemberProfile()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public MemberProfileStatus Status { get; private set; }

    public string? FirstName { get; private set; }

    public string? LastName { get; private set; }

    public Gender? Gender { get; private set; }

    public DateOnly? DateOfBirth { get; private set; }

    public MaritalStatus? MaritalStatus { get; private set; }

    public int? HeightCm { get; private set; }

    public string? MotherTongue { get; private set; }

    public string? Country { get; private set; }

    public string? State { get; private set; }

    public string? City { get; private set; }

    public string? FatherName { get; private set; }

    public string? FatherOccupation { get; private set; }

    public string? MotherName { get; private set; }

    public string? MotherOccupation { get; private set; }

    public int? SiblingCount { get; private set; }

    public string? FamilyType { get; private set; }

    public string? FamilyValues { get; private set; }

    public string? HighestEducation { get; private set; }

    public string? EducationField { get; private set; }

    public string? Occupation { get; private set; }

    public string? Employer { get; private set; }

    public string? AnnualIncomeRange { get; private set; }

    public string? Religion { get; private set; }

    public string? Community { get; private set; }

    public string? Caste { get; private set; }

    public string? Diet { get; private set; }

    public string? Smoking { get; private set; }

    public string? Drinking { get; private set; }

    public string? AboutMe { get; private set; }

    public string? ContactEmail { get; private set; }

    public string? AlternatePhone { get; private set; }

    public string? IncomeVisibility { get; private set; }

    public DateTimeOffset? SubmittedOn { get; private set; }

    public DateTimeOffset? ReviewedOn { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }

    public string? RejectionReason { get; private set; }

    public static MemberProfile Create(Guid ownerUserId) => new()
    {
        OwnerUserId = ownerUserId,
        Status = MemberProfileStatus.Draft
    };

    public void UpdateBasic(string? firstName, string? lastName, Gender? gender, DateOnly? dateOfBirth, MaritalStatus? maritalStatus)
    {
        EnsureEditable();
        FirstName = Clean(firstName);
        LastName = Clean(lastName);
        Gender = gender;
        DateOfBirth = dateOfBirth;
        MaritalStatus = maritalStatus;
    }

    public void UpdatePersonal(int? heightCm, string? motherTongue, string? country, string? state, string? city)
    {
        EnsureEditable();
        if (heightCm is < 120 or > 230)
        {
            throw new BusinessRuleException("profile.invalid_height", "Height must be between 120 cm and 230 cm.");
        }

        HeightCm = heightCm;
        MotherTongue = Clean(motherTongue);
        Country = Clean(country);
        State = Clean(state);
        City = Clean(city);
    }

    public void UpdateFamily(string? fatherName, string? fatherOccupation, string? motherName, string? motherOccupation, int? siblingCount, string? familyType, string? familyValues)
    {
        EnsureEditable();
        FatherName = Clean(fatherName);
        FatherOccupation = Clean(fatherOccupation);
        MotherName = Clean(motherName);
        MotherOccupation = Clean(motherOccupation);
        SiblingCount = siblingCount is < 0 ? 0 : siblingCount;
        FamilyType = Clean(familyType);
        FamilyValues = Clean(familyValues);
    }

    public void UpdateCareer(string? highestEducation, string? educationField, string? occupation, string? employer, string? annualIncomeRange)
    {
        EnsureEditable();
        HighestEducation = Clean(highestEducation);
        EducationField = Clean(educationField);
        Occupation = Clean(occupation);
        Employer = Clean(employer);
        AnnualIncomeRange = Clean(annualIncomeRange);
    }

    public void UpdateLifestyle(string? religion, string? community, string? caste, string? diet, string? smoking, string? drinking, string? aboutMe)
    {
        EnsureEditable();
        Religion = Clean(religion);
        Community = Clean(community);
        Caste = Clean(caste);
        Diet = Clean(diet);
        Smoking = Clean(smoking);
        Drinking = Clean(drinking);
        AboutMe = Clean(aboutMe);
    }

    public void UpdateContact(string? contactEmail, string? alternatePhone, string? incomeVisibility)
    {
        EnsureEditable();
        ContactEmail = Clean(contactEmail);
        AlternatePhone = Clean(alternatePhone);
        IncomeVisibility = Clean(incomeVisibility);
    }

    public IReadOnlyList<ProfileSection> ListCompletedSections()
    {
        var completed = new List<ProfileSection>();
        if (HasValues(FirstName, LastName) && Gender.HasValue && DateOfBirth.HasValue && MaritalStatus.HasValue)
        {
            completed.Add(ProfileSection.Basic);
        }
        if (HeightCm.HasValue && HasValues(MotherTongue, Country, State, City))
        {
            completed.Add(ProfileSection.Personal);
        }
        if ((HasValues(FatherName) || HasValues(MotherName)) && HasValues(FamilyType))
        {
            completed.Add(ProfileSection.Family);
        }
        if (HasValues(HighestEducation, Occupation))
        {
            completed.Add(ProfileSection.Career);
        }
        if (HasValues(Religion, Diet))
        {
            completed.Add(ProfileSection.Lifestyle);
        }
        if (HasValues(ContactEmail))
        {
            completed.Add(ProfileSection.Contact);
        }
        return completed;
    }

    public int CalculateCompletionPercent() =>
        (int)Math.Round(ListCompletedSections().Count * 100.0 / Enum.GetValues<ProfileSection>().Length);

    public IReadOnlyList<string> ListMissingMandatoryFields()
    {
        var missing = new List<string>();
        AddWhenMissing(missing, FirstName, "First name");
        AddWhenMissing(missing, LastName, "Last name");
        AddWhenMissing(missing, Gender, "Gender");
        AddWhenMissing(missing, DateOfBirth, "Date of birth");
        AddWhenMissing(missing, MaritalStatus, "Marital status");
        AddWhenMissing(missing, HeightCm, "Height");
        AddWhenMissing(missing, MotherTongue, "Mother tongue");
        AddWhenMissing(missing, Country, "Country");
        AddWhenMissing(missing, State, "State");
        AddWhenMissing(missing, City, "City");
        AddWhenMissing(missing, Religion, "Religion");
        return missing;
    }

    public int? CalculateAge(DateOnly today)
    {
        if (DateOfBirth is not { } birthDate)
        {
            return null;
        }

        var age = today.Year - birthDate.Year;
        return birthDate > today.AddYears(-age) ? age - 1 : age;
    }

    public void Submit(DateTimeOffset now)
    {
        if (Status is not (MemberProfileStatus.Draft or MemberProfileStatus.Rejected))
        {
            throw new BusinessRuleException("profile.not_submittable", $"A {Status} profile cannot be submitted.");
        }

        var missing = ListMissingMandatoryFields();
        if (missing.Count > 0)
        {
            throw new BusinessRuleException("profile.incomplete", "Complete the mandatory fields before submitting.", missing);
        }

        var minimumAge = Gender == Enums.Gender.Male ? 21 : 18;
        if (CalculateAge(DateOnly.FromDateTime(now.UtcDateTime)) < minimumAge)
        {
            throw new BusinessRuleException("profile.under_age", $"The candidate must be at least {minimumAge} years old.");
        }

        Status = MemberProfileStatus.Submitted;
        SubmittedOn = now;
        RejectionReason = null;
    }

    public void Approve(Guid reviewerUserId, DateTimeOffset now)
    {
        EnsureSubmitted();
        Status = MemberProfileStatus.Published;
        ReviewedOn = now;
        ReviewedByUserId = reviewerUserId;
        RejectionReason = null;
    }

    public void Reject(Guid reviewerUserId, string reason, DateTimeOffset now)
    {
        EnsureSubmitted();
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new BusinessRuleException("profile.reason_required", "Give the member a reason for the rejection.");
        }

        Status = MemberProfileStatus.Rejected;
        ReviewedOn = now;
        ReviewedByUserId = reviewerUserId;
        RejectionReason = reason.Trim();
    }

    private void EnsureEditable()
    {
        if (Status is MemberProfileStatus.Submitted or MemberProfileStatus.Suspended)
        {
            throw new BusinessRuleException("profile.locked", $"The profile is {Status} and cannot be edited right now.");
        }
    }

    private void EnsureSubmitted()
    {
        if (Status != MemberProfileStatus.Submitted)
        {
            throw new BusinessRuleException("profile.not_in_review", $"Only submitted profiles can be reviewed; this one is {Status}.");
        }
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool HasValues(params string?[] values) => values.All(value => !string.IsNullOrWhiteSpace(value));

    private static void AddWhenMissing(List<string> missing, object? value, string label)
    {
        if (value is null || value is string text && string.IsNullOrWhiteSpace(text))
        {
            missing.Add(label);
        }
    }
}
