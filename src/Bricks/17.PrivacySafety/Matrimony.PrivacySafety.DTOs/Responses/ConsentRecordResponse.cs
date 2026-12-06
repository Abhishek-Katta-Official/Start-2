namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record ConsentRecordResponse(Guid Id, string PurposeCode, string Channel, string Status, int TextVersion, DateTimeOffset CapturedOn, DateTimeOffset? ExpiresOn, DateTimeOffset? WithdrawnOn);
