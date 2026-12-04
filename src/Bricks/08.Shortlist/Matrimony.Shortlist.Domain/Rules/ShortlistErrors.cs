using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistErrors
{
    public const string NotFoundCode = "shortlist.not_found";

    public const string ItemNotFoundCode = "shortlist.item_not_found";

    public const string DuplicateNameCode = "shortlist.duplicate_name";

    public static BusinessRuleException NotFound() => new(NotFoundCode, "This shortlist does not exist.");

    public static BusinessRuleException ItemNotFound() => new(ItemNotFoundCode, "This saved profile does not exist.");
}
