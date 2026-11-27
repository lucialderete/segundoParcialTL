using Microsoft.Data.Sqlite;

public class AeropuertoRepository(ConexionDb conexionDb) : IAeropuertoRepository
{
    private readonly string cadenaConexion = conexionDb.Cadena;

    public List<Aeropuerto> Listar()
    {
        var aeropuertos = new List<Aeropuerto>();

        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        using var comando = new SqliteCommand("SELECT Id, Codigo, Ciudad, Nombre FROM Aeropuerto ORDER BY Ciudad", conexion);
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            aeropuertos.Add(new Aeropuerto
            {
                Id = lector.GetInt32(0),
                Codigo = lector.GetString(1),
                Ciudad = lector.GetString(2),
                Nombre = lector.GetString(3)
            });
        }
        return aeropuertos;
    }

    public Aeropuerto? Obtener(int id)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        using var comando = new SqliteCommand("SELECT Id, Codigo, Ciudad, Nombre FROM Aeropuerto WHERE Id = @id", conexion);
        comando.Parameters.AddWithValue("@id", id);

        using var lector = comando.ExecuteReader();
        if (!lector.Read()) return null;

        return new Aeropuerto
        {
            Id = lector.GetInt32(0),
            Codigo = lector.GetString(1),
            Ciudad = lector.GetString(2),
            Nombre = lector.GetString(3)
        };
    }
}