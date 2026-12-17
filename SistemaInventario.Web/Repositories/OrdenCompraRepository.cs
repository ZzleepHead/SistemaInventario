
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class OrdenCompraRepository : IOrdenCompraRepository
    {
        private readonly DbConnection _conexion;

        public OrdenCompraRepository(DbConnection conexion)
        {
            _conexion = conexion;
        }

        public int Registrar(OrdenCompra ordenCompra)
        {
            using (SqlConnection cn = _conexion.CreateConnection())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_RegistrarOrdenCompra", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@IdProveedor", ordenCompra.IdProveedor);

                    cmd.Parameters.AddWithValue(
                        "@FechaOrden", ordenCompra.FechaOrden);

                    cmd.Parameters.AddWithValue(
                        "@FechaEntregaEstimada",
                        ordenCompra.FechaEntregaEstimada.HasValue
                            ? ordenCompra.FechaEntregaEstimada.Value
                            : DBNull.Value);

                    cmd.Parameters.AddWithValue(
                        "@Observacion",
                        string.IsNullOrWhiteSpace(ordenCompra.Observacion)
                            ? DBNull.Value
                            : ordenCompra.Observacion);

                    cn.Open();

                    object? resultado = cmd.ExecuteScalar();

                    return Convert.ToInt32(resultado);
                }
            }
        }
        public OrdenCompraPaginado ListarFiltrado(OrdenCompraFiltro filtro)
        {
            var resultado = new OrdenCompraPaginado
            {
                PaginaActual = filtro.Pagina,
                RegistrosPorPagina = filtro.RegistrosPorPagina
            };

            using (SqlConnection cn = _conexion.CreateConnection())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SP_ListarOrdenesCompra", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@NumeroOrden", SqlDbType.NVarChar, 20).Value =
                        string.IsNullOrWhiteSpace(filtro.NumeroOrden)
                            ? DBNull.Value : filtro.NumeroOrden.Trim();

                    cmd.Parameters.Add("@IdProveedor", SqlDbType.Int).Value =
                        filtro.IdProveedor.HasValue
                            ? filtro.IdProveedor.Value : DBNull.Value;

                    cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value =
                        string.IsNullOrWhiteSpace(filtro.Estado)
                            ? DBNull.Value : filtro.Estado;

                    cmd.Parameters.Add("@FechaDesde", SqlDbType.Date).Value =
                        filtro.FechaDesde.HasValue
                            ? filtro.FechaDesde.Value.Date : DBNull.Value;

                    cmd.Parameters.Add("@FechaHasta", SqlDbType.Date).Value =
                        filtro.FechaHasta.HasValue
                            ? filtro.FechaHasta.Value.Date : DBNull.Value;

                    cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value =
                        filtro.Pagina;

                    cmd.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value =
                        filtro.RegistrosPorPagina;

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            resultado.Ordenes.Add(new OrdenCompra
                            {
                                IdOrdenCompra = Convert.ToInt32(dr["IdOrdenCompra"]),
                                NumeroOrden = dr["NumeroOrden"].ToString(),
                                IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                                CodigoProveedor = dr["CodigoProveedor"].ToString(),
                                RazonSocialProveedor = dr["RazonSocial"].ToString(),
                                FechaOrden = Convert.ToDateTime(dr["FechaOrden"]),
                                FechaEntregaEstimada =
                                    dr["FechaEntregaEstimada"] == DBNull.Value
                                        ? null
                                        : Convert.ToDateTime(dr["FechaEntregaEstimada"]),
                                Estado = dr["Estado"].ToString()!,
                                Observacion = dr["Observacion"] == DBNull.Value
                                    ? null
                                    : dr["Observacion"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            });

                            resultado.TotalRegistros =
                                Convert.ToInt32(dr["TotalRegistros"]);
                        }
                    }
                }
            }

            return resultado;
        }


        public List<OrdenCompra> ListarDisponiblesParaRecepcion()
        {
            var lista = new List<OrdenCompra>();

            using (SqlConnection cn = _conexion.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SP_ListarOrdenesCompra", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@NumeroOrden", SqlDbType.NVarChar, 20).Value = DBNull.Value;
                cmd.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = DBNull.Value;
                cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = DBNull.Value;
                cmd.Parameters.Add("@FechaDesde", SqlDbType.Date).Value = DBNull.Value;
                cmd.Parameters.Add("@FechaHasta", SqlDbType.Date).Value = DBNull.Value;
                cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = 1000;

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        string estado = dr["Estado"].ToString()!;

                        if (estado != "PENDIENTE" && estado != "PARCIAL")
                            continue;

                        lista.Add(new OrdenCompra
                        {
                            IdOrdenCompra = Convert.ToInt32(dr["IdOrdenCompra"]),
                            NumeroOrden = dr["NumeroOrden"].ToString(),
                            IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                            CodigoProveedor = dr["CodigoProveedor"].ToString(),
                            RazonSocialProveedor = dr["RazonSocial"].ToString(),
                            FechaOrden = Convert.ToDateTime(dr["FechaOrden"]),
                            FechaEntregaEstimada =
                                dr["FechaEntregaEstimada"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(dr["FechaEntregaEstimada"]),
                            Estado = estado,
                            Observacion = dr["Observacion"] == DBNull.Value
                                ? null
                                : dr["Observacion"].ToString(),
                            FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                        });
                    }
                }
            }

            return lista;
        }


    }
}
