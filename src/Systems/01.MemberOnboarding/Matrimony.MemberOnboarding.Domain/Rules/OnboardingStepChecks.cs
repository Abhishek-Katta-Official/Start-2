using Matrimony.MemberOnboarding.Domain.Values;

namespace Matrimony.MemberOnboarding.Domain.Rules;

public static class OnboardingStepChecks
{
    private static readonly string[] SubmittedStatuses = ["Submitted", "Published", "Unpublished", "Suspended", "Archived"];

    public static IReadOnlyList<StepEvaluation> Evaluate(OnboardingFacts facts) =>
    [
        Check(OnboardingWorkflow.Account, true, null),
        Check(OnboardingWorkflow.Member, facts.HasMember, "Register the membership first."),
        Check(OnboardingWorkflow.ProfileDetails, facts.HasProfile && facts.ProfileMissingFields.Count == 0, facts.HasProfile ? $"Missing: {string.Join(", ", facts.ProfileMissingFields)}." : "Start the profile."),
        Check(OnboardingWorkflow.EducationCareer, facts.IsCareerComplete, "Add education and occupation."),
        Check(OnboardingWorkflow.Preferences, facts.HasPreferences, "Partner preferences are not set."),
        Check(OnboardingWorkflow.Photos, facts.PhotoCount > 0, "No photo uploaded yet."),
        Check(OnboardingWorkflow.Consent, facts.ActiveConsents.Contains("Terms") && facts.ActiveConsents.Contains("Privacy"), "Terms and privacy consent are not recorded for this membership."),
        Check(OnboardingWorkflow.Submission, facts.WasPublished || SubmittedStatuses.Contains(facts.ProfileStatus), "The profile has not been submitted."),
        Check(OnboardingWorkflow.Verification, facts.ApprovedPhotoCount > 0, "No photo has been approved yet."),
        Check(OnboardingWorkflow.Approval, facts.WasPublished, facts.RejectionReason is { } reason ? $"Rejected: {reason}" : "Waiting for review."),
        Check(OnboardingWorkflow.Publication, facts.ProfileStatus == "Published", "The profile is not published."),
        Check(OnboardingWorkflow.Subscription, facts.HasPaidPlan, "No paid plan yet."),
    ];

    private static StepEvaluation Check(string code, bool isComplete, string? issue) => new(code, isComplete, isComplete ? null : issue);
}
