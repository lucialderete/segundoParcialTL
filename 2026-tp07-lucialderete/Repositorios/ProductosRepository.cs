using Microsoft.Data.Sqlite;
using Tienda.Models;

namespace Tienda.Repositorios
{
    public class ProductosRepository{
        private readonly string _connectionString = "Data Source = tienda.db;";
        public void Alta(Productos producto)
        {
            const string query = "INSERT INTO Productos (Descripcion, Precio) VALUES (@Descripcion, @Precio)";
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
            command.Parameters.AddWithValue("@Precio", producto.Precio);
            command.ExecuteNonQuery();

        }

        public bool Modificar(int id, Productos producto)
        {
            const string query = "UPDATE Productos SET Descripcion = @Descripcion, Precio = @Precio WHERE idProducto = @Id";
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Descripcion", producto.Descripcion);
            command.Parameters.AddWithValue("@Precio", producto.Precio);
            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public List<Productos> GetAll()
        {
            var productos = new List <Productos>();
            const string query = "SELECT idProducto, Descripcion, Precio FROM Productos";

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                productos.Add(new Productos
                {
                    IdProducto = Convert.ToInt32(reader["idProducto"]),
                    Descripcion = reader["Descripcion"].ToString()?? string.Empty,
                    Precio = Convert.ToSingle(reader["Precio"])
                }
                );
            }
            return productos;
        }

        public Productos ? GetById(int id)
        {
            const string query = "SELECT idProducto, Descripcion, Precio FROM Productos WHERE idProductos = @Id";
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                return new Productos
                {
                    IdProducto =  Convert.ToInt32(reader["idProducto"]),
                    Descripcion = reader["Descripcion"].ToString() ?? string.Empty,
                    Precio = Convert.ToSingle(reader["Precio"])
                };
            }
            return null;
        }

        public bool Eliminar(int id)
        {
            const string query = "DELETE FROM Productos WHERE idProducto = @Id";
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            return command.ExecuteNonQuery() > 0;
        }
    }
    
}