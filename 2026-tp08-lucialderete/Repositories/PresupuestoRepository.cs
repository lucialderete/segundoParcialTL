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
        using var cmd = new SqliteCommand("SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos", connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Presupuesto
            {
                IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                NombreDestinatario = reader["NombreDestinatario"].ToString() ?? string.Empty,
                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"])
            });
        }
        return lista;
    }

    public Presupuesto? GetById(int id)
    {
        Presupuesto? presupuesto = null;
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using (var cmd = new SqliteCommand("SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos WHERE idPresupuesto = @Id", connection))
        {
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                presupuesto = new Presupuesto
                {
                    IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                    NombreDestinatario = reader["NombreDestinatario"].ToString() ?? string.Empty,
                    FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"])
                };
            }
        }

        if (presupuesto == null) return null;

        const string sqlDetalle = @"
            SELECT pd.Cantidad, p.idProducto, p.Descripcion, p.Precio
            FROM PresupuestosDetalle pd
            INNER JOIN Productos p ON pd.idProducto = p.idProducto
            WHERE pd.idPresupuesto = @Id";

        using (var cmdDet = new SqliteCommand(sqlDetalle, connection))
        {
            cmdDet.Parameters.AddWithValue("@Id", id);
            using var reader = cmdDet.ExecuteReader();
            while (reader.Read())
            {
                presupuesto.Detalle.Add(new PresupuestosDetalle
                {
                    Cantidad = Convert.ToInt32(reader["Cantidad"]),
                    Producto = new Producto
                    {
                        IdProducto = Convert.ToInt32(reader["idProducto"]),
                        Descripcion = reader["Descripcion"].ToString() ?? string.Empty,
                        Precio = Convert.ToSingle(reader["Precio"])
                    }
                });
            }
        }

        return presupuesto;
    }

    public void Create(Presupuesto presupuesto)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = new SqliteCommand("INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@Nombre, @Fecha)", connection);
        cmd.Parameters.AddWithValue("@Nombre", presupuesto.NombreDestinatario);
        cmd.Parameters.AddWithValue("@Fecha", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));
        cmd.ExecuteNonQuery();
    }

    public void Update(int id, Presupuesto presupuesto)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = new SqliteCommand("UPDATE Presupuestos SET NombreDestinatario = @Nombre, FechaCreacion = @Fecha WHERE idPresupuesto = @Id", connection);
        cmd.Parameters.AddWithValue("@Nombre", presupuesto.NombreDestinatario);
        cmd.Parameters.AddWithValue("@Fecha", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using (var cmdDet = new SqliteCommand("DELETE FROM PresupuestosDetalle WHERE idPresupuesto = @Id", connection))
        {
            cmdDet.Parameters.AddWithValue("@Id", id);
            cmdDet.ExecuteNonQuery();
        }

        using (var cmdPres = new SqliteCommand("DELETE FROM Presupuestos WHERE idPresupuesto = @Id", connection))
        {
            cmdPres.Parameters.AddWithValue("@Id", id);
            cmdPres.ExecuteNonQuery();
        }
    }

    public void AgregarProducto(int idPresupuesto, int idProducto, int cantidad)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = new SqliteCommand("INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@IdPresupuesto, @IdProducto, @Cantidad)", connection);
        cmd.Parameters.AddWithValue("@IdPresupuesto", idPresupuesto);
        cmd.Parameters.AddWithValue("@IdProducto", idProducto);
        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
        cmd.ExecuteNonQuery();
    }
}