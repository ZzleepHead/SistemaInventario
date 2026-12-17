
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class DetalleOrdenCompraRepository : IDetalleOrdenCompraRepository
    {
        private readonly DbConnection _dbConnection;

        public DetalleOrdenCompraRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<DetalleOrdenCompra> ListarPorOrden(int idOrdenCompra)
        {
            var lista = new List<DetalleOrdenCompra>();

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ListarDetalleOrdenCompra", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdOrdenCompra", SqlDbType.Int)
                .Value = idOrdenCompra;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                var detalle = new DetalleOrdenCompra
                {
                    IdDetalleOrden = Convert.ToInt32(dr["IdDetalleOrden"]),
                    IdOrdenCompra = Convert.ToInt32(dr["IdOrdenCompra"]),
                    IdArticulo = Convert.ToInt32(dr["IdArticulo"]),
                    CodigoArticulo = dr["CodigoArticulo"].ToString(),
                    DescripcionArticulo = dr["DescripcionArticulo"].ToString(),
                    IdUM = Convert.ToInt32(dr["IdUM"]),
                    NombreUM = dr["NombreUM"].ToString(),
                    CantidadSolicitada = Convert.ToInt32(dr["CantidadSolicitada"]),
                    FactorConversionSolicitada = Convert.ToInt32(dr["FactorConversionSolicitada"]),
                    PrecioUnitario = dr["PrecioUnitario"] == DBNull.Value
                        ? null
                        : Convert.ToDecimal(dr["PrecioUnitario"]),
                    Observacion = dr["Observacion"] == DBNull.Value
                        ? null
                        : dr["Observacion"].ToString()
                };

                lista.Add(detalle);
            }

            return lista;
        }

        public void Agregar(DetalleOrdenCompra detalle)
        {
            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_AgregarDetalleOrdenCompra", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdOrdenCompra", SqlDbType.Int)
                .Value = detalle.IdOrdenCompra;

            cmd.Parameters.Add("@IdArticulo", SqlDbType.Int)
                .Value = detalle.IdArticulo;

            cmd.Parameters.Add("@IdUM", SqlDbType.Int)
                .Value = detalle.IdUM;

            cmd.Parameters.Add("@CantidadSolicitada", SqlDbType.Int)
                .Value = detalle.CantidadSolicitada;

            SqlParameter precio = cmd.Parameters.Add(
                "@PrecioUnitario", SqlDbType.Decimal);

            precio.Precision = 12;
            precio.Scale = 2;
            precio.Value = detalle.PrecioUnitario ?? 0;

            cmd.Parameters.Add("@Observacion", SqlDbType.NVarChar, 200)
                .Value = (object?)detalle.Observacion ?? DBNull.Value;

            cn.Open();
            cmd.ExecuteNonQuery();
        }

    }
}
