namespace Matrimony.MemberOnboarding.DTOs.Responses;

public sealed record OnboardingIssueResponse(string StepCode, string Message, DateTimeOffset RaisedOn);
