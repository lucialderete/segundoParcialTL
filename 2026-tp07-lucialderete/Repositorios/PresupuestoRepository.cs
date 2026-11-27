using Microsoft.Data.Sqlite;
using Tienda.Models;

namespace Tienda.Repositorios
{
    public class PresupuestosRepository
    {
        private readonly string _connectionString = "Data Source=tienda.db;";

        public void Alta(Presupuestos presupuesto)
        {
            const string query = "INSERT INTO Presupuestos (NombreDestinatario, FechaCreacion) VALUES (@Nombre, @Fecha)";
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Nombre", presupuesto.NombreDestinatario);
            command.Parameters.AddWithValue("@Fecha", presupuesto.FechaCreacion.ToString("yyyy-MM-dd"));
            command.ExecuteNonQuery();
        }

        public List<Presupuestos> GetAll()
        {
            var presupuestos = new List<Presupuestos>();
            const string query = "SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos";

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                presupuestos.Add(new Presupuestos
                {
                    IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                    NombreDestinatario = reader["NombreDestinatario"].ToString() ?? string.Empty,
                    FechaCreacion = DateOnly.Parse(reader["FechaCreacion"].ToString()!)
                });
            }
            return presupuestos;
        }

        public Presupuestos? GetById(int id)
        {
            Presupuestos? presupuesto = null;
            const string queryPresupuesto = "SELECT idPresupuesto, NombreDestinatario, FechaCreacion FROM Presupuestos WHERE idPresupuesto = @Id";
            const string queryDetalle = @"
                SELECT pd.Cantidad, p.idProducto, p.Descripcion, p.Precio
                FROM PresupuestosDetalle pd
                INNER JOIN Productos p ON pd.idProducto = p.idProducto
                WHERE pd.idPresupuesto = @Id";

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // 1. Obtener cabecera del presupuesto
            using (var cmdPres = new SqliteCommand(queryPresupuesto, connection))
            {
                cmdPres.Parameters.AddWithValue("@Id", id);
                using var reader = cmdPres.ExecuteReader();
                if (reader.Read())
                {
                    presupuesto = new Presupuestos
                    {
                        IdPresupuesto = Convert.ToInt32(reader["idPresupuesto"]),
                        NombreDestinatario = reader["NombreDestinatario"].ToString() ?? string.Empty,
                        FechaCreacion = DateOnly.Parse(reader["FechaCreacion"].ToString()!)
                    };
                }
            }

            if (presupuesto == null) return null;

            // 2. Obtener los productos y cantidades asociados
            using (var cmdDet = new SqliteCommand(queryDetalle, connection))
            {
                cmdDet.Parameters.AddWithValue("@Id", id);
                using var reader = cmdDet.ExecuteReader();
                while (reader.Read())
                {
                    presupuesto.Detalle.Add(new PresupuestosDetalle
                    {
                        Cantidad = Convert.ToInt32(reader["Cantidad"]),
                        Producto = new Productos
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

        public void AgregarProductoDetalle(int idPresupuesto, int idProducto, int cantidad)
        {
            const string query = "INSERT INTO PresupuestosDetalle (idPresupuesto, idProducto, Cantidad) VALUES (@IdPresupuesto, @IdProducto, @Cantidad)";
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@IdPresupuesto", idPresupuesto);
            command.Parameters.AddWithValue("@IdProducto", idProducto);
            command.Parameters.AddWithValue("@Cantidad", cantidad);
            command.ExecuteNonQuery();
        }

        public bool Eliminar(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            // Primero borramos el detalle para evitar errores de clave foránea (Foreign Key)
            const string queryDetalle = "DELETE FROM PresupuestosDetalle WHERE idPresupuesto = @Id";
            using (var cmdDet = new SqliteCommand(queryDetalle, connection))
            {
                cmdDet.Parameters.AddWithValue("@Id", id);
                cmdDet.ExecuteNonQuery();
            }

            // Luego borramos el presupuesto
            const string queryPresupuesto = "DELETE FROM Presupuestos WHERE idPresupuesto = @Id";
            using var cmdPres = new SqliteCommand(queryPresupuesto, connection);
            cmdPres.Parameters.AddWithValue("@Id", id);

            return cmdPres.ExecuteNonQuery() > 0;
        }
    }
}