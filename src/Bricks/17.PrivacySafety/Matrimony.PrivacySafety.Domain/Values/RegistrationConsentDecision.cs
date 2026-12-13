namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record RegistrationConsentDecision(string PurposeCode, bool IsGranted);
