using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;

namespace SistemaInventario.Web.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DbConnection _dbConnection;

        public UsuarioRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public Usuario? ValidarUsuario(string usuario)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                @"SELECT IdUsuario, Usuario, PasswordHash,
                         NombreCompleto, Estado
                  FROM dbo.Usuarios
                  WHERE Usuario = @Usuario
                    AND Estado = 1", cn);

            cmd.Parameters.AddWithValue("@Usuario", usuario);

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                return new Usuario
                {
                    IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                    UsuarioLogin = dr["Usuario"].ToString()!,
                    PasswordHash = dr["PasswordHash"].ToString()!,
                    NombreCompleto = dr["NombreCompleto"].ToString()!,
                    Estado = Convert.ToBoolean(dr["Estado"])
                };
            }

            return null;
        }


        public bool Registrar(Usuario usuario)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                @"INSERT INTO dbo.Usuarios
          (Usuario, PasswordHash, NombreCompleto, Estado)
          VALUES
          (@Usuario, @PasswordHash, @NombreCompleto, 1)", cn);

            cmd.Parameters.AddWithValue("@Usuario", usuario.UsuarioLogin);
            cmd.Parameters.AddWithValue("@PasswordHash", usuario.PasswordHash);
            cmd.Parameters.AddWithValue("@NombreCompleto", usuario.NombreCompleto);

            cn.Open();

            return cmd.ExecuteNonQuery() > 0;
        }

    }
}
