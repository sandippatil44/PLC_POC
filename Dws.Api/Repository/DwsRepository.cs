using Dapper;
using Npgsql;

namespace Dws.Api.Repository;

/// <summary>
/// Repository for handling database operations related to DWS scans.
/// </summary>
public class DwsRepository
{
    private readonly string _cs;

    public DwsRepository(IConfiguration cfg)
    {
        _cs = cfg.GetConnectionString("Postgres");
    }

    public async Task SaveAsync(DwsScan scan)
    {
        const string sql = """
        INSERT INTO dws_scans
        (scan_id, weight, length, width, height, read_time, image_path, image_status)
        VALUES (@ScanId, @Weight, @Length, @Width, @Height, @ReadTime, @ImagePath, @ImageStatus)
        ON CONFLICT (scan_id) DO UPDATE SET
            weight = EXCLUDED.weight,
            length = EXCLUDED.length,
            width = EXCLUDED.width,
            height = EXCLUDED.height,
            read_time = EXCLUDED.read_time,
            image_path = EXCLUDED.image_path,
            image_status = EXCLUDED.image_status;
        """;

        await using var conn = new NpgsqlConnection(_cs);
        await conn.ExecuteAsync(sql, scan);
    }

    public async Task<IEnumerable<DwsScan>> GetAllAsync()
    {
        const string sql = "SELECT scan_id AS ScanId, weight, length, width, height, read_time AS ReadTime, image_path AS ImagePath, image_status AS ImageStatus, NULL AS Error FROM dws_scans ORDER BY scan_id DESC;";
        await using var conn = new NpgsqlConnection(_cs);
        return await conn.QueryAsync<DwsScan>(sql);
    }
}
