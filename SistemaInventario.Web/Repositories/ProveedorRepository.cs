using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class ProveedorRepository : IProveedorRepository
    {
        private readonly DbConnection _dbConnection;

        public ProveedorRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<Proveedor> ListarTodos()
        {
            var lista = new List<Proveedor>();

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ListarProveedores", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Proveedor
                {
                    IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                    CodigoProveedor = dr["CodigoProveedor"].ToString()!,
                    TipoProveedor = dr["TipoProveedor"].ToString()!,
                    RUC = dr["RUC"] == DBNull.Value
                        ? null : dr["RUC"].ToString(),
                    IdentificacionFiscal = dr["IdentificacionFiscal"] == DBNull.Value
                        ? null : dr["IdentificacionFiscal"].ToString(),
                    RazonSocial = dr["RazonSocial"].ToString()!,
                    Pais = dr["Pais"].ToString()!,
                    Direccion = dr["Direccion"] == DBNull.Value
                        ? null : dr["Direccion"].ToString(),
                    Telefono = dr["Telefono"] == DBNull.Value
                        ? null : dr["Telefono"].ToString(),
                    Correo = dr["Correo"] == DBNull.Value
                        ? null : dr["Correo"].ToString(),
                    Estado = Convert.ToBoolean(dr["Estado"]),
                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                });
            }

            return lista;
        }

        public Proveedor? ObtenerPorId(int id)
        {
            Proveedor? proveedor = null;

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ObtenerProveedorPorId", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = id;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                proveedor = new Proveedor
                {
                    IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                    CodigoProveedor = dr["CodigoProveedor"].ToString()!,
                    TipoProveedor = dr["TipoProveedor"].ToString()!,
                    RUC = dr["RUC"] == DBNull.Value
                        ? null : dr["RUC"].ToString(),
                    IdentificacionFiscal = dr["IdentificacionFiscal"] == DBNull.Value
                        ? null : dr["IdentificacionFiscal"].ToString(),
                    RazonSocial = dr["RazonSocial"].ToString()!,
                    Pais = dr["Pais"].ToString()!,
                    Direccion = dr["Direccion"] == DBNull.Value
                        ? null : dr["Direccion"].ToString(),
                    Telefono = dr["Telefono"] == DBNull.Value
                        ? null : dr["Telefono"].ToString(),
                    Correo = dr["Correo"] == DBNull.Value
                        ? null : dr["Correo"].ToString(),
                    Estado = Convert.ToBoolean(dr["Estado"]),
                    FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                };
            }

            return proveedor;
        }

        public bool Registrar(Proveedor proveedor)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_RegistrarProveedor", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@TipoProveedor", SqlDbType.NVarChar, 15)
                .Value = proveedor.TipoProveedor;

            cmd.Parameters.Add("@RazonSocial", SqlDbType.NVarChar, 200)
                .Value = proveedor.RazonSocial.Trim();

            cmd.Parameters.Add("@Pais", SqlDbType.NVarChar, 80)
                .Value = proveedor.Pais.Trim();

            cmd.Parameters.Add("@RUC", SqlDbType.VarChar, 11)
                .Value = string.IsNullOrWhiteSpace(proveedor.RUC)
                    ? DBNull.Value : proveedor.RUC.Trim();

            cmd.Parameters.Add("@IdentificacionFiscal", SqlDbType.NVarChar, 30)
                .Value = string.IsNullOrWhiteSpace(proveedor.IdentificacionFiscal)
                    ? DBNull.Value : proveedor.IdentificacionFiscal.Trim();

            cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar, 200)
                .Value = string.IsNullOrWhiteSpace(proveedor.Direccion)
                    ? DBNull.Value : proveedor.Direccion.Trim();

            cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20)
                .Value = string.IsNullOrWhiteSpace(proveedor.Telefono)
                    ? DBNull.Value : proveedor.Telefono.Trim();

            cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 120)
                .Value = string.IsNullOrWhiteSpace(proveedor.Correo)
                    ? DBNull.Value : proveedor.Correo.Trim();

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            return dr.Read();
        }

        public bool Actualizar(Proveedor proveedor)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ActualizarProveedor", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdProveedor", SqlDbType.Int)
                .Value = proveedor.IdProveedor;

            cmd.Parameters.Add("@TipoProveedor", SqlDbType.NVarChar, 15)
                .Value = proveedor.TipoProveedor;

            cmd.Parameters.Add("@RazonSocial", SqlDbType.NVarChar, 200)
                .Value = proveedor.RazonSocial.Trim();

            cmd.Parameters.Add("@Pais", SqlDbType.NVarChar, 80)
                .Value = proveedor.Pais.Trim();

            cmd.Parameters.Add("@RUC", SqlDbType.VarChar, 11)
                .Value = string.IsNullOrWhiteSpace(proveedor.RUC)
                    ? DBNull.Value : proveedor.RUC.Trim();

            cmd.Parameters.Add("@IdentificacionFiscal", SqlDbType.NVarChar, 30)
                .Value = string.IsNullOrWhiteSpace(proveedor.IdentificacionFiscal)
                    ? DBNull.Value : proveedor.IdentificacionFiscal.Trim();

            cmd.Parameters.Add("@Direccion", SqlDbType.NVarChar, 200)
                .Value = string.IsNullOrWhiteSpace(proveedor.Direccion)
                    ? DBNull.Value : proveedor.Direccion.Trim();

            cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20)
                .Value = string.IsNullOrWhiteSpace(proveedor.Telefono)
                    ? DBNull.Value : proveedor.Telefono.Trim();

            cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 120)
                .Value = string.IsNullOrWhiteSpace(proveedor.Correo)
                    ? DBNull.Value : proveedor.Correo.Trim();

            cn.Open();

            int filasAfectadas = cmd.ExecuteNonQuery();

            return filasAfectadas > 0;
        }

        public bool CambiarEstado(int id, bool estado)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_CambiarEstadoProveedor", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdProveedor", SqlDbType.Int)
                .Value = id;

            cmd.Parameters.Add("@Estado", SqlDbType.Bit)
                .Value = estado;

            cn.Open();

            int filasAfectadas = cmd.ExecuteNonQuery();

            return filasAfectadas > 0;
        }
    }
}