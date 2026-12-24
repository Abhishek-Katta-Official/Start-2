namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed record InterestAlertRoute(string TypeCode, bool ToSender, string? GroupKey = null, IReadOnlyDictionary<string, string>? Placeholders = null);
