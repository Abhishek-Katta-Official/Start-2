using System.Data;
using Microsoft.Data.SqlClient;

namespace Matrimony.DataLayer.Outbox;

internal sealed class SqlApplicationLockHandle(SqlConnection connection, string resource) : IAsyncDisposable
{
    public async ValueTask DisposeAsync()
    {
        await using (connection)
        {
            await using var command = new SqlCommand("sp_releaseapplock", connection) { CommandType = CommandType.StoredProcedure };
            command.Parameters.AddRange([new SqlParameter("@Resource", resource), new SqlParameter("@LockOwner", "Session")]);
            await command.ExecuteNonQueryAsync();
        }
    }
}
