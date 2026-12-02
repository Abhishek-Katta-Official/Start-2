using Matrimony.Profile.Domain.Sections;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class ProfileEducation : AuditableEntity
{
    private ProfileEducation()
    {
    }

    public Guid ProfileId { get; private set; }

    public string Level { get; private set; } = string.Empty;

    public string? Qualification { get; private set; }

    public string? Specialization { get; private set; }

    public string? Institution { get; private set; }

    public string? University { get; private set; }

    public string? Country { get; private set; }

    public int? CompletionYear { get; private set; }

    public bool IsCurrentlyStudying { get; private set; }

    public bool IsPrimary { get; private set; }

    public int DisplayOrder { get; private set; }

    public static ProfileEducation Create(Guid profileId, EducationDetails details)
    {
        var education = new ProfileEducation { ProfileId = profileId };
        education.Change(details);
        return education;
    }

    public void Change(EducationDetails details) =>
        (Level, Qualification, Specialization, Institution, University, Country, CompletionYear, IsCurrentlyStudying, IsPrimary, DisplayOrder) =
        (details.Level ?? string.Empty, details.Qualification, details.Specialization, details.Institution, details.University, details.Country, details.CompletionYear, details.IsCurrentlyStudying, details.IsPrimary, details.DisplayOrder);

    public void MarkPrimary(bool isPrimary) => IsPrimary = isPrimary;

    public EducationDetails ToDetails() =>
        new(Level, Qualification, Specialization, Institution, University, Country, CompletionYear, IsCurrentlyStudying, IsPrimary, DisplayOrder);
}
