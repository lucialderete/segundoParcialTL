using Microsoft.Data.Sqlite;
using SistemaPresupuestos.Datos;
using SistemaPresupuestos.Interfaces;
using SistemaPresupuestos.Models;

namespace SistemaPresupuestos.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly string _connectionString;

    public UsuarioRepository(ConexionDb conexionDb)
    {
        _connectionString = conexionDb.Cadena;
    }

    public Usuario? ValidarUsuario(string nombreUsuario, string clave)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = "SELECT Id, NombreUsuario, Clave, Rol FROM Usuarios WHERE NombreUsuario = @user AND Clave = @pass;";
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("@user", nombreUsuario);
        command.Parameters.AddWithValue("@pass", clave);

        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;

        return new Usuario
        {
            Id = Convert.ToInt32(reader["Id"]),
            NombreUsuario = reader["NombreUsuario"].ToString()!,
            Clave = reader["Clave"].ToString()!,
            Rol = reader["Rol"].ToString()!
        };
    }
}