using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;

namespace ProyectoAnalisisyModelado.Services;

// Consultas SQL parametrizadas contra tablas ya existentes en WellnessHub_Dev.
public sealed class Sprint3Db
{
    private readonly string _connectionString;
    public Sprint3Db(AppDbContext context) => _connectionString = context.Database.GetDbConnection().ConnectionString;

    public async Task<List<T>> List<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
    {
        await using var db = new SqlConnection(_connectionString);
        await db.OpenAsync();
        await using var cmd = new SqlCommand(sql, db);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        var result = new List<T>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) result.Add(map(reader));
        return result;
    }

    public async Task<int> Run(string sql, params SqlParameter[] parameters)
    {
        await using var db = new SqlConnection(_connectionString);
        await db.OpenAsync();
        await using var cmd = new SqlCommand(sql, db);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        return await cmd.ExecuteNonQueryAsync();
    }

    public async Task<T?> Scalar<T>(string sql, params SqlParameter[] parameters)
    {
        await using var db = new SqlConnection(_connectionString);
        await db.OpenAsync();
        await using var cmd = new SqlCommand(sql, db);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        var value = await cmd.ExecuteScalarAsync();
        if (value == null || value == DBNull.Value) return default;
        return (T)Convert.ChangeType(value, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T), System.Globalization.CultureInfo.InvariantCulture);
    }

    public static SqlParameter P(string name, object? value) => new(name, value ?? DBNull.Value);
    public static string S(SqlDataReader r, string name) => r[name] == DBNull.Value ? "" : Convert.ToString(r[name]) ?? "";
    public static int I(SqlDataReader r, string name) => Convert.ToInt32(r[name]);
    public static long L(SqlDataReader r, string name) => Convert.ToInt64(r[name]);
    public static decimal D(SqlDataReader r, string name) => Convert.ToDecimal(r[name]);
    public static DateTime Dt(SqlDataReader r, string name) => Convert.ToDateTime(r[name]);
}
