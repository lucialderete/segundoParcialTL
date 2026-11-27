using Microsoft.Data.Sqlite;

namespace AeroTaller.Datos;

public static class InicializadorDb
{
    public static void CrearBaseSiNoExiste(string connectionString)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString);
        var rutaDb = builder.DataSource;

        if (!string.IsNullOrEmpty(rutaDb) && rutaDb != ":memory:" && !File.Exists(rutaDb))
        {
            var rutaSql = Path.Combine(AppContext.BaseDirectory, "aerotaller.sql");
            if (!File.Exists(rutaSql))
                rutaSql = "aerotaller.sql";

            var script = File.ReadAllText(rutaSql);
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = script;
            cmd.ExecuteNonQuery();
        }
    }
}