namespace Matrimony.Matchmaker.Domain.Rules;

public static class CapacityRules
{
    public const int Default = 100;
    public const int Minimum = 1;
    public const int Maximum = 500;

    public static int Require(int limit) =>
        limit is >= Minimum and <= Maximum ? limit : throw MatchmakerErrors.Invalid("capacity_invalid", $"Set a limit between {Minimum} and {Maximum}.");

    public static bool HasRoom(int activeCount, int limit) => activeCount < limit;
}
