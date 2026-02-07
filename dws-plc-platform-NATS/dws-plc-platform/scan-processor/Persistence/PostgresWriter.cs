using Npgsql;
using Models;

namespace Persistence;

public class PostgresWriter
{
    private readonly NpgsqlConnection _conn;

    public PostgresWriter(string conn)
    {
        _conn = new NpgsqlConnection(conn);
        _conn.Open();
    }

    public void Save(ScanEvent s)
    {
        var cmd = new NpgsqlCommand(
            @"INSERT INTO scans VALUES
              (@i,@st,@l,@w,@h,@wt,@src,@dt)", _conn);

        cmd.Parameters.AddWithValue("i", s.Id);
        cmd.Parameters.AddWithValue("st", s.StationId);
        cmd.Parameters.AddWithValue("l", s.Length);
        cmd.Parameters.AddWithValue("w", s.Width);
        cmd.Parameters.AddWithValue("h", s.Height);
        cmd.Parameters.AddWithValue("wt", s.Weight);
        cmd.Parameters.AddWithValue("src", s.Source);
        cmd.Parameters.AddWithValue("dt", s.CreatedAt);

        cmd.ExecuteNonQuery();
    }
}
