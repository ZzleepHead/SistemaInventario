
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly DbConnection _dbConnection;

        public InventarioRepository(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<InventarioSaldo> Listar(
            string? codigo,
            string? descripcion,
            int? idUbicacion,
            int? idEstado)
        {
            List<InventarioSaldo> lista = new();

            using SqlConnection cn = _dbConnection.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_ConsultarInventario", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                var saldo = new InventarioSaldo
                {
                    IdArticulo = Convert.ToInt32(dr["IdArticulo"]),
                    Codigo = dr["Codigo"].ToString()!,
                    Descripcion = dr["Descripcion"].ToString()!,
                    Categoria = dr["Categoria"].ToString()!,
                    Subcategoria = dr["Subcategoria"] == DBNull.Value
                        ? null : dr["Subcategoria"].ToString(),
                    CodigoEstado = dr["CodigoEstado"].ToString()!,
                    EstadoInventario = dr["EstadoInventario"].ToString()!,
                    Ubicacion = dr["Ubicacion"].ToString()!,
                    Cantidad = Convert.ToInt32(dr["Cantidad"]),
                    UnidadMedida = dr["UnidadMedida"].ToString()!,
                    StockMinimo = Convert.ToInt32(dr["StockMinimo"]),
                    StockEquivalente = Convert.ToInt64(dr["StockEquivalente"]),
                    SituacionStock = dr["SituacionStock"].ToString()!
                };

                if (!string.IsNullOrWhiteSpace(codigo) &&
                    !saldo.Codigo.Contains(codigo,
                        StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.IsNullOrWhiteSpace(descripcion) &&
                    !saldo.Descripcion.Contains(descripcion,
                        StringComparison.OrdinalIgnoreCase))
                    continue;

                if (idUbicacion.HasValue &&
                    Convert.ToInt32(dr["IdUbicacion"]) != idUbicacion.Value)
                    continue;

                if (idEstado.HasValue &&
                    Convert.ToInt32(dr["IdEstado"]) != idEstado.Value)
                    continue;

                lista.Add(saldo);
            }

            return lista;
        }
    }
}
