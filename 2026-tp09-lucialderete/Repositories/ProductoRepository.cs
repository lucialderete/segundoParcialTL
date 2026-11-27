using Microsoft.Data.Sqlite;
using SistemaPresupuestos.Datos;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly string _connectionString;

    // TP8 Punto 2.C: Inyección de ConexionDb
    public ProductoRepository(ConexionDb conexionDb)
    {
        _connectionString = conexionDb.Cadena;
    }

    public List<Producto> GetAll()
    {
        var lista = new List<Producto>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "SELECT idProducto, Descripcion, Precio FROM Productos;";
        using var command = new SqliteCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Producto
            {
                IdProducto = Convert.ToInt32(reader["idProducto"]),
                Descripcion = reader["Descripcion"].ToString()!,
                Precio = Convert.ToInt32(reader["Precio"])
            });
        }
        return lista;
    }

    public Producto GetById(int id)
    {
        Producto? producto = null;
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "SELECT idProducto, Descripcion, Precio FROM Productos WHERE idProducto = @id;";
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            producto = new Producto
            {
                IdProducto = Convert.ToInt32(reader["idProducto"]),
                Descripcion = reader["Descripcion"].ToString()!,
                Precio = Convert.ToInt32(reader["Precio"])
            };
        }

        // TP9 Punto 2.b: Lanzar excepción si la consulta resulta vacía
        if (producto == null)
            throw new Exception($"Producto inexistente (Id: {id}).");

        return producto;
    }

    public void Create(Producto producto)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "INSERT INTO Productos (Descripcion, Precio) VALUES (@desc, @precio);";
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@desc", producto.Descripcion);
        command.Parameters.AddWithValue("@precio", producto.Precio);

        if (command.ExecuteNonQuery() == 0)
            throw new Exception("No se pudo crear el producto.");
    }

    public void Update(int id, Producto producto)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "UPDATE Productos SET Descripcion = @desc, Precio = @precio WHERE idProducto = @id;";
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@desc", producto.Descripcion);
        command.Parameters.AddWithValue("@precio", producto.Precio);
        command.Parameters.AddWithValue("@id", id);

        // TP9 Punto 2.b: Lanzar excepción si no existía el ID a actualizar
        if (command.ExecuteNonQuery() == 0)
            throw new Exception($"No existe el producto con Id {id} para modificar.");
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "DELETE FROM Productos WHERE idProducto = @id;";
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);

        // TP9 Punto 2.b: Lanzar excepción si no se eliminó ningún registro
        if (command.ExecuteNonQuery() == 0)
            throw new Exception($"No existe el producto con Id {id} para eliminar.");
    }
}

