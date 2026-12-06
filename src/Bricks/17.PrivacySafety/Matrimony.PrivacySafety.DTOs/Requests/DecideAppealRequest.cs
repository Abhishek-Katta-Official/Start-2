namespace Matrimony.PrivacySafety.DTOs.Requests;

public sealed record DecideAppealRequest(bool IsOverturned, string Reason);
