using Matrimony.PrivacySafety.Domain.Entities;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public static class ConsentRecordExtensions
{
    public static IReadOnlyList<string> ListActivePurposeCodes(this IEnumerable<ConsentRecord> records, DateTimeOffset now) =>
        records
            .GroupBy(record => record.PurposeCode)
            .Select(group => group.MaxBy(record => record.CapturedOn)!)
            .Where(record => record.IsActiveOn(now))
            .Select(record => record.PurposeCode)
            .ToList();
}
