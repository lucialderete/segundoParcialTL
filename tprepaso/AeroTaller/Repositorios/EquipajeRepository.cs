using Microsoft.Data.Sqlite;

public class EquipajeRepository(ConexionDb conexionDb) : IEquipajeRepository
{
    private readonly string cadenaConexion = conexionDb.Cadena;

    public List<Equipaje> ListarPorReserva(int reservaId)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        using var comando = new SqliteCommand(
            "SELECT Id, ReservaId, Tipo, PesoKg FROM Equipaje WHERE ReservaId = @reservaId ORDER BY Id", conexion);
        comando.Parameters.AddWithValue("@reservaId", reservaId);

        var lista = new List<Equipaje>();
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            lista.Add(new Equipaje
            {
                Id = lector.GetInt32(0),
                ReservaId = lector.GetInt32(1),
                Tipo = Enum.Parse<TipoEquipaje>(lector.GetString(2)),
                PesoKg = lector.GetDecimal(3)
            });
        }
        return lista;
    }

    public int Insertar(Equipaje equipaje)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        var sql = """
            INSERT INTO Equipaje (ReservaId, Tipo, PesoKg)
            VALUES (@reservaId, @tipo, @pesoKg)
            RETURNING Id
            """;
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@reservaId", equipaje.ReservaId);
        comando.Parameters.AddWithValue("@tipo", equipaje.Tipo.ToString());
        comando.Parameters.AddWithValue("@pesoKg", equipaje.PesoKg);

        return Convert.ToInt32(comando.ExecuteScalar());
    }

    public decimal KilosEnBodegaPorVuelo(int vueloId)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();

        var sql = """
            SELECT COALESCE(SUM(e.PesoKg), 0)
            FROM Equipaje e
            INNER JOIN Reserva r ON e.ReservaId = r.Id
            WHERE r.VueloId = @vueloId
              AND r.Estado = 'Confirmada'
              AND e.Tipo = 'Bodega'
            """;
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.AddWithValue("@vueloId", vueloId);

        return Convert.ToDecimal(comando.ExecuteScalar());
    }
}