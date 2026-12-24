using System.Runtime.ExceptionServices;
using Matrimony.DataLayer.Conventions;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Matrimony.Identity.Infrastructure.Helpers;

public static class SignInConflictResolver
{
    private const int MaximumAttempts = 20;

    public static async Task ResolveAsync(DbUpdateConcurrencyException conflict, int attempt, CancellationToken cancellationToken)
    {
        if (conflict.Entries.Any(entry => entry.Entity is OtpChallenge)) throw IdentityErrors.OtpExpired();
        if (!CanResolve(conflict, attempt)) ExceptionDispatchInfo.Throw(conflict);
        foreach (var entry in conflict.Entries) await TakeLatestVersionAsync(entry, conflict, cancellationToken);
    }

    private static bool CanResolve(DbUpdateConcurrencyException conflict, int attempt) =>
        attempt < MaximumAttempts && conflict.Entries.All(entry => entry.Entity is UserAccount or UserContact or UserSession or RefreshToken);

    private static async Task TakeLatestVersionAsync(EntityEntry entry, DbUpdateConcurrencyException conflict, CancellationToken cancellationToken)
    {
        var stored = await entry.GetDatabaseValuesAsync(cancellationToken) ?? throw conflict;
        entry.Property(EntityConventions.RowVersionColumn).OriginalValue = stored[EntityConventions.RowVersionColumn];
    }
}
