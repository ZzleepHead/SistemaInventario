
using Microsoft.Data.SqlClient;
using SistemaInventario.Web.Data;
using SistemaInventario.Web.Interfaces;
using SistemaInventario.Web.Models;
using System.Data;

namespace SistemaInventario.Web.Repositories
{
    public class RecepcionRepository : IRecepcionRepository
    {
        private readonly DbConnection _conexion;

        public RecepcionRepository(DbConnection conexion)
        {
            _conexion = conexion;
        }

        public int Registrar(Recepcion recepcion)
        {
            using SqlConnection cn = _conexion.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_RegistrarRecepcion", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdOrdenCompra", SqlDbType.Int)
                .Value = recepcion.IdOrdenCompra;

            cmd.Parameters.Add("@IdProveedor", SqlDbType.Int)
                .Value = recepcion.IdProveedor!.Value;

            cmd.Parameters.Add("@TipoRecepcion", SqlDbType.NVarChar, 30)
                .Value = recepcion.TipoRecepcion;

            cmd.Parameters.Add("@NumeroEntrega", SqlDbType.VarChar, 9)
                .Value = string.IsNullOrWhiteSpace(recepcion.NumeroEntrega)
                    ? DBNull.Value
                    : recepcion.NumeroEntrega;

            cmd.Parameters.Add("@IdUbicacionRecepcion", SqlDbType.Int)
                .Value = recepcion.IdUbicacionRecepcion;

            cmd.Parameters.Add("@Observacion", SqlDbType.NVarChar, 300).Value =
                (object?)recepcion.Observacion ?? DBNull.Value;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
                return Convert.ToInt32(dr["IdRecepcion"]);

            throw new Exception(
                "No se pudo obtener el identificador de la recepción registrada.");
        }


        public int RegistrarCompleta(RegistrarRecepcion modelo)
        {
            using SqlConnection cn = _conexion.CreateConnection();

            using SqlCommand cmd = new SqlCommand(
                "SP_RegistrarRecepcionCompleta", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            // Datos generales de la recepción
            cmd.Parameters.Add("@IdOrdenCompra", SqlDbType.Int)
                .Value = modelo.Recepcion.IdOrdenCompra;

            cmd.Parameters.Add("@IdProveedor", SqlDbType.Int)
                .Value = modelo.Recepcion.IdProveedor!.Value;

            cmd.Parameters.Add("@TipoRecepcion", SqlDbType.NVarChar, 30)
                .Value = modelo.Recepcion.TipoRecepcion;

            cmd.Parameters.Add("@NumeroEntrega", SqlDbType.VarChar, 9)
                .Value = string.IsNullOrWhiteSpace(modelo.Recepcion.NumeroEntrega)
                    ? DBNull.Value
                    : modelo.Recepcion.NumeroEntrega;

            cmd.Parameters.Add("@IdUbicacionRecepcion", SqlDbType.Int)
                .Value = modelo.Recepcion.IdUbicacionRecepcion;

            cmd.Parameters.Add("@Observacion", SqlDbType.NVarChar, 300)
                .Value = (object?)modelo.Recepcion.Observacion ?? DBNull.Value;

            // Preparar tabla de detalles
            DataTable tablaDetalles = new DataTable();

            tablaDetalles.Columns.Add("IdDetalleOrden", typeof(int));
            tablaDetalles.Columns.Add("IdUM", typeof(int));
            tablaDetalles.Columns.Add("CantidadRecibida", typeof(int));
            tablaDetalles.Columns.Add("Observacion", typeof(string));

            foreach (var detalle in modelo.Detalles)
            {
                tablaDetalles.Rows.Add(
                    detalle.IdDetalleOrden,
                    detalle.IdUM,
                    detalle.CantidadRecibida,
                    (object?)detalle.Observacion ?? DBNull.Value
                );
            }

            // Enviar TVP a SQL Server
            SqlParameter parametroDetalles =
                cmd.Parameters.Add("@Detalles", SqlDbType.Structured);

            parametroDetalles.TypeName = "dbo.TVP_DetalleRecepcion";
            parametroDetalles.Value = tablaDetalles;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
                return Convert.ToInt32(dr["IdRecepcion"]);

            throw new Exception(
                "No se pudo obtener el identificador de la recepción registrada.");
        }


        public void AgregarDetalle(DetalleRecepcion detalle)
        {
            using SqlConnection cn = _conexion.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_AgregarDetalleRecepcion", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdRecepcion", SqlDbType.Int)
                .Value = detalle.IdRecepcion;

            cmd.Parameters.Add("@IdDetalleOrden", SqlDbType.Int)
                .Value = detalle.IdDetalleOrden;

            cmd.Parameters.Add("@IdUM", SqlDbType.Int)
                .Value = detalle.IdUM;

            cmd.Parameters.Add("@CantidadRecibida", SqlDbType.Int)
                .Value = detalle.CantidadRecibida;

            cmd.Parameters.Add("@Observacion", SqlDbType.NVarChar, 200).Value =
                (object?)detalle.Observacion ?? DBNull.Value;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
        }

        public void Anular(int idRecepcion)
        {
            using SqlConnection cn = _conexion.CreateConnection();
            using SqlCommand cmd = new SqlCommand("SP_AnularRecepcion", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@IdRecepcion", SqlDbType.Int)
                .Value = idRecepcion;

            cn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
        }
    }
}
