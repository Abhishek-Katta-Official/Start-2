namespace Matrimony.SharedKernel.Matching;

public static class MustHaveCriteria
{
    public const string Age = "Age";

    public const string Height = "Height";

    public const string Religion = "Religion";

    public const string MotherTongue = "MotherTongue";

    public const string City = "City";

    public const string Education = "Education";

    public const string MaritalStatus = "MaritalStatus";

    public static readonly IReadOnlyList<string> All = [Age, Height, Religion, MotherTongue, City, Education, MaritalStatus];

    public static readonly IReadOnlyList<string> Defaults = [Age, MaritalStatus];
}
