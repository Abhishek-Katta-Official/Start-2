namespace Matrimony.Admin.Domain.Queries;

public sealed record FieldChangeQuery(Guid? SubjectUserId, string? ChangedBy, DateTimeOffset? Since, int Take);
