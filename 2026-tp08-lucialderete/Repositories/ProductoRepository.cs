using Microsoft.Data.Sqlite;
using SistemaPresupuestos.Datos;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly string _connectionString;

    public ProductoRepository(ConexionDb conexionDB)
    {
        _connectionString = conexionDB.Cadena;
    }

    public List<Producto> GetAll()
    {
        var lista = new List<Producto>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = new SqliteCommand("SELECT idProducto, Descripcion, Precio FROM Productos", connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(new Producto
            {
                IdProducto = Convert.ToInt32(reader["idProducto"]),
                Descripcion = reader["Descripcion"].ToString() ?? string.Empty,
                Precio = Convert.ToSingle(reader["Precio"])
            });
        }
        return lista;
    }

    public Producto? GetById(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = new SqliteCommand("SELECT idProducto, Descripcion, Precio FROM Productos WHERE idProducto = @Id", connection);
        cmd.Parameters.AddWithValue("@Id", id);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Producto
            {
                IdProducto = Convert.ToInt32(reader["idProducto"]),
                Descripcion = reader["Descripcion"].ToString() ?? string.Empty,
                Precio = Convert.ToSingle(reader["Precio"])
            };
        }
        return null;
    }

    // 1. Corregido el parámetro a Producto y 2. Corregido INSERT INTO
    public void Create(Producto producto)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = new SqliteCommand("INSERT INTO Productos (Descripcion, Precio) VALUES (@Descripcion, @Precio)", connection);
        cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
        cmd.Parameters.AddWithValue("@Precio", producto.Precio);
        cmd.ExecuteNonQuery();
    }

    // 3. Quitado el paréntesis suelto antes de = @Precio
    public void Update(int id, Producto producto)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = new SqliteCommand("UPDATE Productos SET Descripcion = @Descripcion, Precio = @Precio WHERE idProducto = @Id", connection);
        cmd.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
        cmd.Parameters.AddWithValue("@Precio", producto.Precio);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = new SqliteCommand("DELETE FROM Productos WHERE idProducto = @Id", connection);
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }
}