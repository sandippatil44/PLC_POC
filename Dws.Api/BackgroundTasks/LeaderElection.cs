using Dapper;
using Npgsql;

namespace Dws.Api.BackgroundTasks;

/// <summary>
/// Handles leader election logic to ensure only one instance acts as the leader at a time.
/// </summary>
public class LeaderElection
{
    private readonly string _cs;
    private readonly string _instanceId = Guid.NewGuid().ToString();

    public LeaderElection(IConfiguration cfg)
    {
        _cs = cfg.GetConnectionString("Postgres");
    }

    public async Task<bool> TryAcquireAsync()
    {
        const string sql = """
        UPDATE dws_leader_lock
        SET locked_by = @id, locked_at = now()
        WHERE id = 1
            AND (locked_at IS NULL OR locked_at < now() - interval '10 seconds' OR locked_by = @id);
        """;

        await using var conn = new NpgsqlConnection(_cs);
        var rows = await conn.ExecuteAsync(sql, new { id = _instanceId });
        return rows == 1;
    }
}
