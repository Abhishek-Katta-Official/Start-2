using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class ConsentPurposeMapper
{
    public static ConsentPurposeResponse MapToResponse(this ConsentPurpose purpose, IReadOnlyList<ConsentText> texts) =>
        new(
            purpose.Code,
            purpose.Name,
            purpose.Description,
            purpose.Category.ToString(),
            purpose.IsRequired,
            purpose.CurrentTextVersion,
            texts.FirstOrDefault(text => text.PurposeCode == purpose.Code && text.Version == purpose.CurrentTextVersion)?.Wording,
            purpose.ListAllowedChannels().Select(channel => channel.ToString()).ToList(),
            purpose.ValidityDays);
}
