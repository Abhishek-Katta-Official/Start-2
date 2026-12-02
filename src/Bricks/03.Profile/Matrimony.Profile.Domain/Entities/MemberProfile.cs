using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Sections;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.History;

namespace Matrimony.Profile.Domain.Entities;

public sealed class MemberProfile : AuditableEntity, IChangeTracked
{
    private readonly List<ProfileEducation> educations = [];

    private MemberProfile()
    {
    }

    public Guid OwnerUserId { get; private set; }

    Guid IChangeTracked.HistorySubjectUserId => OwnerUserId;

    public string ProfileNumber { get; private set; } = string.Empty;

    public ProfileFor ProfileFor { get; private set; }

    public ProfileManagedBy ManagedBy { get; private set; }

    public MemberProfileStatus Status { get; private set; }

    public int VersionNumber { get; private set; }

    public int? PublishedVersionNumber { get; private set; }

    public int CompletionPercent { get; private set; }

    public decimal QualityScore { get; private set; }

    public int ApprovedPhotoCount { get; private set; }

    public bool IsReviewRequired { get; private set; }

    public BasicDetails Basic { get; private set; } = BasicDetails.Empty;

    public PersonalDetails Personal { get; private set; } = PersonalDetails.Empty;

    public FamilyDetails Family { get; private set; } = FamilyDetails.Empty;

    public CareerDetails Career { get; private set; } = CareerDetails.Empty;

    public LifestyleDetails Lifestyle { get; private set; } = LifestyleDetails.Empty;

    public HoroscopeDetails Horoscope { get; private set; } = HoroscopeDetails.Empty;

    public ContactDetails Contact { get; private set; } = ContactDetails.Empty;

    public IReadOnlyList<ProfileEducation> Educations => educations;

    public DateTimeOffset? SubmittedOn { get; private set; }

    public DateTimeOffset? ReviewedOn { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }

    public string? RejectionReason { get; private set; }

    public DateTimeOffset? PublishedOn { get; private set; }

    public DateTimeOffset? UnpublishedOn { get; private set; }

    public string? UnpublishReason { get; private set; }

    public DateTimeOffset? ArchivedOn { get; private set; }

    public bool IsDiscoverable => Status == MemberProfileStatus.Published;

    public static MemberProfile Create(Guid ownerUserId, string profileNumber, ProfileFor profileFor, ProfileManagedBy managedBy) =>
        new() { OwnerUserId = ownerUserId, ProfileNumber = profileNumber, ProfileFor = profileFor, ManagedBy = managedBy, Status = MemberProfileStatus.Draft, VersionNumber = 1 };

    public void UpdateBasic(BasicDetails details, ProfileChange change) => Edit(change, () => ApplyBasic(details.Normalized().EnsureValid(change.Today), change));

    public void UpdatePersonal(PersonalDetails details, ProfileChange change) => Edit(change, () => Personal = details.Normalized().EnsureValid());

    public void UpdateFamily(FamilyDetails details, ProfileChange change) => Edit(change, () => Family = details.Normalized().EnsureValid());

    public void UpdateCareer(CareerDetails details, ProfileChange change) => Edit(change, () => Career = details.Normalized().EnsureValid());

    public void UpdateLifestyle(LifestyleDetails details, ProfileChange change) => Edit(change, () => Lifestyle = details.Normalized());

    public void UpdateHoroscope(HoroscopeDetails details, ProfileChange change) => Edit(change, () => Horoscope = details.Normalized().EnsureValid());

    public void UpdateContact(ContactDetails details, ProfileChange change) => Edit(change, () => Contact = details.Normalized());

    public ProfileEducation AddEducation(EducationDetails details, ProfileChange change)
    {
        ProfileEducationLimits.EnsureCapacity(educations.Count);
        var education = ProfileEducation.Create(Id, details.Normalized().EnsureValid(change.Today));
        Edit(change, () => educations.Add(education));
        EducationPrimaryRule.Apply(educations, education);
        return education;
    }

    public void UpdateEducation(Guid educationId, EducationDetails details, ProfileChange change)
    {
        var education = FindEducation(educationId);
        Edit(change, () => education.Change(details.Normalized().EnsureValid(change.Today)));
        EducationPrimaryRule.Apply(educations, education);
    }

    public void RemoveEducation(Guid educationId, ProfileChange change)
    {
        var education = FindEducation(educationId);
        Edit(change, () => educations.Remove(education));
        EducationPrimaryRule.Apply(educations, null);
    }

    public void RestoreFrom(ProfileSnapshot snapshot, ProfileChange change) => Edit(change, () => ApplySnapshot(snapshot, change));

    public ProfileSnapshot Capture() =>
        new(Basic, Personal, Family, Career, Lifestyle, Horoscope, Contact, educations.OrderBy(education => education.DisplayOrder).Select(education => education.ToDetails()).ToList());

    public int? CalculateAge(DateOnly today) => Basic.DateOfBirth?.CalculateAgeOn(today);

    public void EnsureVersion(int? expectedVersion)
    {
        if (expectedVersion is { } version && version != VersionNumber) throw ProfileErrors.ConcurrentChange();
    }

    public void RecordMetrics(int completionPercent, decimal qualityScore) => (CompletionPercent, QualityScore) = (completionPercent, qualityScore);

    public void RecordApprovedPhotos(int approvedPhotoCount) => ApprovedPhotoCount = approvedPhotoCount;

    public void Submit(IReadOnlyList<string> missingFields, DateTimeOffset now)
    {
        ProfileSubmissionRules.EnsureSubmittable(this, missingFields, now.ToDateOnly());
        (Status, SubmittedOn, RejectionReason) = (MemberProfileStatus.Submitted, now, null);
    }

    public void Approve(Guid reviewerUserId, DateTimeOffset now)
    {
        RecordReview(MemberProfileStatus.Published, reviewerUserId, now, null);
        MarkPublished(now);
    }

    public void Reject(Guid reviewerUserId, string reason, DateTimeOffset now) =>
        RecordReview(MemberProfileStatus.Rejected, reviewerUserId, now, ProfileReviewRules.RequireReason(reason));

    public void Publish(IReadOnlyList<string> missingFields, DateTimeOffset now)
    {
        ProfileLifecycle.EnsureCanRepublish(this, missingFields);
        Status = MemberProfileStatus.Published;
        MarkPublished(now);
    }

    public void Unpublish(string? reason, DateTimeOffset now)
    {
        ProfileLifecycle.EnsureCanUnpublish(Status);
        (Status, UnpublishedOn, UnpublishReason) = (MemberProfileStatus.Unpublished, now, reason.TrimToNull());
    }

    public void Archive(DateTimeOffset now)
    {
        ProfileLifecycle.EnsureCanArchive(Status);
        (Status, ArchivedOn) = (MemberProfileStatus.Archived, now);
    }

    public void Restore()
    {
        ProfileLifecycle.EnsureCanRestore(Status);
        (Status, ArchivedOn) = (PublishedOn is null ? MemberProfileStatus.Draft : MemberProfileStatus.Unpublished, null);
    }

    private void Edit(ProfileChange change, Action apply)
    {
        ProfileReviewRules.EnsureEditable(Status, change.Actor.Editor);
        apply();
        VersionNumber++;
    }

    private void ApplyBasic(BasicDetails details, ProfileChange change)
    {
        if (!change.Actor.IsStaff && Basic.DiffersInHighImpactFields(details)) RequireReview(change.Now);
        Basic = details;
    }

    private void ApplySnapshot(ProfileSnapshot snapshot, ProfileChange change)
    {
        ApplyBasic(snapshot.Basic, change);
        (Personal, Family, Career, Lifestyle, Horoscope, Contact) = (snapshot.Personal, snapshot.Family, snapshot.Career, snapshot.Lifestyle, snapshot.Horoscope, snapshot.Contact);
        educations.Clear();
        educations.AddRange(snapshot.Educations.Select(details => ProfileEducation.Create(Id, details)));
        EducationPrimaryRule.Apply(educations, null);
    }

    private void RequireReview(DateTimeOffset now)
    {
        if (PublishedOn is null) return;
        IsReviewRequired = true;
        if (Status == MemberProfileStatus.Published) (Status, SubmittedOn) = (MemberProfileStatus.Submitted, now);
    }

    private void MarkPublished(DateTimeOffset now) =>
        (PublishedOn, PublishedVersionNumber, IsReviewRequired, UnpublishedOn, UnpublishReason) = (now, VersionNumber, false, null, null);

    private ProfileEducation FindEducation(Guid educationId) =>
        educations.FirstOrDefault(education => education.Id == educationId) ?? throw ProfileErrors.InvalidField("education.id", "That education record does not exist.");

    private void RecordReview(MemberProfileStatus status, Guid reviewerUserId, DateTimeOffset now, string? reason)
    {
        ProfileReviewRules.EnsureInReview(Status);
        (Status, ReviewedOn, ReviewedByUserId, RejectionReason) = (status, now, reviewerUserId, reason);
    }
}
