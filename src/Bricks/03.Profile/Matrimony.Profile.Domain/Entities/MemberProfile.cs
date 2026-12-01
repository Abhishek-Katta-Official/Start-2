using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Sections;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Entities;

public sealed class MemberProfile : AuditableEntity
{
    private MemberProfile()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public MemberProfileStatus Status { get; private set; }

    public BasicDetails Basic { get; private set; } = BasicDetails.Empty;

    public PersonalDetails Personal { get; private set; } = PersonalDetails.Empty;

    public FamilyDetails Family { get; private set; } = FamilyDetails.Empty;

    public CareerDetails Career { get; private set; } = CareerDetails.Empty;

    public LifestyleDetails Lifestyle { get; private set; } = LifestyleDetails.Empty;

    public ContactDetails Contact { get; private set; } = ContactDetails.Empty;

    public DateTimeOffset? SubmittedOn { get; private set; }

    public DateTimeOffset? ReviewedOn { get; private set; }

    public Guid? ReviewedByUserId { get; private set; }

    public string? RejectionReason { get; private set; }

    public static MemberProfile Create(Guid ownerUserId) => new() { OwnerUserId = ownerUserId, Status = MemberProfileStatus.Draft };

    public void UpdateBasic(BasicDetails details) => Edit(() => Basic = details.Normalized());

    public void UpdatePersonal(PersonalDetails details) => Edit(() => Personal = details.Normalized().EnsureValid());

    public void UpdateFamily(FamilyDetails details) => Edit(() => Family = details.Normalized());

    public void UpdateCareer(CareerDetails details) => Edit(() => Career = details.Normalized());

    public void UpdateLifestyle(LifestyleDetails details) => Edit(() => Lifestyle = details.Normalized());

    public void UpdateContact(ContactDetails details) => Edit(() => Contact = details.Normalized());

    public int? CalculateAge(DateOnly today) => Basic.DateOfBirth?.CalculateAgeOn(today);

    public void Submit(DateTimeOffset now)
    {
        ProfileSubmissionRules.EnsureSubmittable(this, now.ToDateOnly());
        Status = MemberProfileStatus.Submitted;
        SubmittedOn = now;
        RejectionReason = null;
    }

    public void Approve(Guid reviewerUserId, DateTimeOffset now) =>
        RecordReview(MemberProfileStatus.Published, reviewerUserId, now, null);

    public void Reject(Guid reviewerUserId, string reason, DateTimeOffset now) =>
        RecordReview(MemberProfileStatus.Rejected, reviewerUserId, now, ProfileReviewRules.RequireReason(reason));

    private void Edit(Action apply)
    {
        ProfileReviewRules.EnsureEditable(Status);
        apply();
    }

    private void RecordReview(MemberProfileStatus status, Guid reviewerUserId, DateTimeOffset now, string? reason)
    {
        ProfileReviewRules.EnsureInReview(Status);
        Status = status;
        ReviewedOn = now;
        ReviewedByUserId = reviewerUserId;
        RejectionReason = reason;
    }
}
