using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileQuality
{
    public const int MinimumAboutMeLength = 50;

    public static decimal Calculate(MemberProfile profile, ProfileCompletionResult completion)
    {
        var requiredScore = 40m * completion.RequiredFilledRatio;
        var consistencyScore = Math.Max(0m, 20m - (5m * ProfileConsistency.ListIssues(profile).Count));
        var photoScore = profile.ApprovedPhotoCount > 0 ? 20m : 0m;
        var aboutScore = (profile.Lifestyle.AboutMe?.Length ?? 0) >= MinimumAboutMeLength ? 10m : 0m;
        var careerScore = (profile.Educations.Count > 0 || !profile.Career.HighestEducation.IsBlank()) && !profile.Career.Occupation.IsBlank() ? 10m : 0m;
        return Math.Round(requiredScore + consistencyScore + photoScore + aboutScore + careerScore, 2);
    }
}
