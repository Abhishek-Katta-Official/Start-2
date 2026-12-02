namespace Matrimony.Member.DTOs.Requests;

public sealed record ConsentDecisionRequest(string ConsentType, bool IsGranted);
