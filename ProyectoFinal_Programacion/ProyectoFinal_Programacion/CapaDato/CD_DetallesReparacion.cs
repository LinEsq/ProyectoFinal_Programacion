using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoFinal_Programacion.CapaDatos
{
    public class CD_DetallesReparacion
    {
        public int DetalleID { get; set; }
        public int ReparacionID { get; set; }
        public string Descripcion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        private string conexion =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;


        public DataTable Listar(int reparacionID)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_DetallesReparacion_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionID);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    tabla.Load(dr);
                }
            }

            return tabla;
        }

// INSERTAR
        public void Insertar()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_DetallesReparacion_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", ReparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", Descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", (object)FechaInicio ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", (object)FechaFin ?? DBNull.Value);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ACTUALIZAR
        public void Actualizar()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_DetallesReparacion_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", DetalleID);
                cmd.Parameters.AddWithValue("@ReparacionID", ReparacionID);
                cmd.Parameters.AddWithValue("@Descripcion", Descripcion);
                cmd.Parameters.AddWithValue("@FechaInicio", (object)FechaInicio ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FechaFin", (object)FechaFin ?? DBNull.Value);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ELIMINAR
        public void Eliminar(int detalleID)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_DetallesReparacion_Eliminar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", detalleID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}