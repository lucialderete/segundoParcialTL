using Microsoft.Data.Sqlite;
using SistemaPresupuestos.Datos;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Repositories;

public class PresupuestoRepository : IPresupuestoRepository
{
    private readonly string _connectionString;

    public PresupuestoRepository(ConexionDb conexionDb)
    {
        _connectionString = conexionDb.Cadena;
    }

    public List<Presupuesto> GetAll()
    {
        var lista = new List<Presupuesto>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos;";
        using var command = new SqliteCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Presupuesto
            {
                IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                NombreDestinatario = reader["NombreDestinatario"].ToString()!,
                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"])
            });
        }
        return lista;
    }

    public Presupuesto GetById(int id)
    {
        Presupuesto? presupuesto = null;
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = """
            SELECT p.idPresupuesto, p.NombreDestinatario, p.FechaCreacion,
                   d.Cantidad, pr.idProducto, pr.Descripcion, pr.Precio
            FROM Presupuestos p
            LEFT JOIN PresupuestosDetalle d ON p.idPresupuesto = d.idPresupuesto
            LEFT JOIN Productos pr ON d.idProducto = pr.idProducto
            WHERE p.idPresupuesto = @id;
            """;
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            presupuesto ??= new Presupuesto
            {
                IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                NombreDestinatario = reader["NombreDestinatario"].ToString()!,
                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"])
            };

            if (reader["idProducto"] != DBNull.Value)
            {
                presupuesto.Detalle.Add(new PresupuestoDetalle
                {
                    Cantidad = Convert.ToInt32(reader["Cantidad"]),
                    Producto = new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["idProducto"]),
                        Descripcion = reader["Descripcion"].ToString()!,
                        Precio = Convert.ToInt32(reader["Precio"])
                    }
                });
            }
        }

        // TP9 Punto 2.b: Lanzar excepción si el presupuesto no existe
        if (presupuesto == null)
            throw new Exception($"Presupuesto inexistente (Id: {id}).");

        return presupuesto;
    }

    public void Create(Presupuesto presupuesto)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@dest, @fecha);";
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@dest", presupuesto.NombreDestinatario);
        command.Parameters.AddWithValue("@fecha", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));

        if (command.ExecuteNonQuery() == 0)
            throw new Exception("No se pudo crear el presupuesto.");
    }

    public void Update(int id, Presupuesto presupuesto)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "UPDATE Presupuestos SET NombreDestinatario = @dest, FechaCreacion = @fecha WHERE idPresupuesto = @id;";
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@dest", presupuesto.NombreDestinatario);
        command.Parameters.AddWithValue("@fecha", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("@id", id);

        if (command.ExecuteNonQuery() == 0)
            throw new Exception($"No existe el presupuesto con Id {id} para actualizar.");
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        // Primero eliminamos el detalle asociado por clave foránea
        using var cmdDetalle = new SqliteCommand("DELETE FROM PresupuestosDetalle WHERE idPresupuesto = @id;", connection);
        cmdDetalle.Parameters.AddWithValue("@id", id);
        cmdDetalle.ExecuteNonQuery();

        using var cmdPres = new SqliteCommand("DELETE FROM Presupuestos WHERE idPresupuesto = @id;", connection);
        cmdPres.Parameters.AddWithValue("@id", id);

        if (cmdPres.ExecuteNonQuery() == 0)
            throw new Exception($"No existe el presupuesto con Id {id} para eliminar.");
    }

    public void AgregarProducto(int idPresupuesto, int idProducto, int cantidad)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@idPres, @idProd, @cant);";
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@idPres", idPresupuesto);
        command.Parameters.AddWithValue("@idProd", idProducto);
        command.Parameters.AddWithValue("@cant", cantidad);

        if (command.ExecuteNonQuery() == 0)
            throw new Exception("No se pudo agregar el producto al presupuesto.");
    }
}