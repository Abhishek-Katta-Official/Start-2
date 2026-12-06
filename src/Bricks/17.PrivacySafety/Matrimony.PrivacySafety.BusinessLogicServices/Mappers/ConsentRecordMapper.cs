using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class ConsentRecordMapper
{
    public static ConsentRecordResponse MapToResponse(this ConsentRecord record, DateTimeOffset now) =>
        new(record.Id, record.PurposeCode, record.Channel.ToString(), record.ReadStatusOn(now).ToString(), record.TextVersion, record.CapturedOn, record.ExpiresOn, record.WithdrawnOn);
}
