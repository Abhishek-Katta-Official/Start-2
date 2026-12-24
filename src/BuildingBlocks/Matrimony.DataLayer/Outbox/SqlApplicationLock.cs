using System.Data;
using Microsoft.Data.SqlClient;

namespace Matrimony.DataLayer.Outbox;

public sealed class SqlApplicationLock(string connectionString) : IApplicationLock
{
    private const int WaitMilliseconds = 30_000;

    private const int CommandTimeoutSeconds = 40;

    public async Task<IAsyncDisposable> AcquireAsync(string resource, CancellationToken cancellationToken)
    {
        var connection = new SqlConnection(connectionString);
        try
        {
            return await LockAsync(connection, resource, cancellationToken);
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    private static async Task<IAsyncDisposable> LockAsync(SqlConnection connection, string resource, CancellationToken cancellationToken)
    {
        await connection.OpenAsync(cancellationToken);
        await RequireLockAsync(connection, resource, cancellationToken);
        return new SqlApplicationLockHandle(connection, resource);
    }

    private static async Task RequireLockAsync(SqlConnection connection, string resource, CancellationToken cancellationToken)
    {
        await using var command = CreateCommand(connection, resource);
        var result = command.Parameters.Add(new SqlParameter("@Result", SqlDbType.Int) { Direction = ParameterDirection.ReturnValue });
        await command.ExecuteNonQueryAsync(cancellationToken);
        if ((int)result.Value < 0) throw new TimeoutException($"Another process kept the lock on {resource}.");
    }

    private static SqlCommand CreateCommand(SqlConnection connection, string resource) => new("sp_getapplock", connection)
    {
        CommandType = CommandType.StoredProcedure,
        CommandTimeout = CommandTimeoutSeconds,
        Parameters = { new("@Resource", resource), new("@LockMode", "Exclusive"), new("@LockOwner", "Session"), new("@LockTimeout", WaitMilliseconds) },
    };
}
