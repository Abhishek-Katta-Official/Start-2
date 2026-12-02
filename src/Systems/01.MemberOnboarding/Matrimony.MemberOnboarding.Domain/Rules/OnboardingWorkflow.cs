using Matrimony.MemberOnboarding.Domain.Values;

namespace Matrimony.MemberOnboarding.Domain.Rules;

public static class OnboardingWorkflow
{
    public const string Version = "v1";
    public const string Account = "account";
    public const string Member = "member";
    public const string ProfileDetails = "profile-details";
    public const string EducationCareer = "education-career";
    public const string Preferences = "preferences";
    public const string Photos = "photos";
    public const string Consent = "consent";
    public const string Submission = "submission";
    public const string Verification = "verification";
    public const string Approval = "approval";
    public const string Publication = "publication";
    public const string Subscription = "subscription";

    public static readonly IReadOnlyList<OnboardingStepDefinition> Steps =
    [
        new(Account, "Account registration", 1, true, false, "Sign in with your mobile number."),
        new(Member, "Member details", 2, true, false, "Say who the profile is for and register the membership."),
        new(ProfileDetails, "Personal profile", 3, true, false, "Complete the mandatory basic, personal and religion fields."),
        new(EducationCareer, "Education and career", 4, true, true, "Add your highest education and occupation, or a qualification."),
        new(Preferences, "Partner preferences", 5, true, true, "Set the age, location and other partner preferences."),
        new(Photos, "Photos and documents", 6, true, true, "Upload at least one photo."),
        new(Consent, "Consent and privacy", 7, true, true, "Accept the terms and privacy policy for this membership."),
        new(Submission, "Submit for review", 8, true, false, "Submit the profile for verification."),
        new(Verification, "Verification", 9, true, true, "The bureau approves at least one photo."),
        new(Approval, "Approval", 10, true, false, "A matchmaker reviews and approves the profile."),
        new(Publication, "Publication", 11, true, false, "The profile is published for matchmaking."),
        new(Subscription, "Membership plan", 12, false, true, "Choose a plan to unlock paid features."),
    ];

    public static OnboardingStepDefinition Require(string code) =>
        Steps.FirstOrDefault(step => step.Code == code) ?? throw OnboardingErrors.UnknownStep(code);
}
