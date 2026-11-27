using Microsoft.Data.Sqlite;
using TP_repaso2025.Models;
namespace TP_repaso2025.Repository
{
    public class UserRepository : IUserRepository
    {
       
        private readonly string _connectionString;
        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public Usuario GetUser(string usuario, string contrasena)
        {
            Usuario user = null;
            const string sql = @"SELECT Id, Nombre, User, Pass, Rol 
            FROM Usuarios 
            WHERE User = @user AND Pass = @pass";
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@user", usuario);
            command.Parameters.AddWithValue("@pass", contrasena);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                string rolString = Convert.ToString(reader["Rol"]);
                // convertir string a enum
                AccesLevel rolEnum = Enum.Parse<AccesLevel>(rolString);

                user = new Usuario(Convert.ToInt32(reader["Id"]), Convert.ToString(reader["User"]), Convert.ToString(reader["Pass"]), Convert.ToString(reader["Nombre"]), rolEnum);
                connection.Close();
            }
            return user;
        }
    }
}
