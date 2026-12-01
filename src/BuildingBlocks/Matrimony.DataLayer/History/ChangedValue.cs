namespace Matrimony.DataLayer.History;

public sealed record ChangedValue(string Field, string? OldValue, string? NewValue);
