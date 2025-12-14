using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ProyectoFinal_Programacion.CapaDatos
{
    public class CD_Asignaciones
    {
        private static string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        public static DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Asignaciones_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                tabla.Load(dr);
            }

            return tabla;
        }

        public static void Insertar(int reparacionId, int tecnicoId, DateTime fechaAsignacion)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Asignaciones_Insertar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReparacionID", reparacionId);
                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoId);
                cmd.Parameters.AddWithValue("@FechaAsignacion", fechaAsignacion);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void Actualizar(int asignacionId, int reparacionId, int tecnicoId, DateTime fechaAsignacion)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Asignaciones_Actualizar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AsignacionID", asignacionId);
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionId);
                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoId);
                cmd.Parameters.AddWithValue("@FechaAsignacion", fechaAsignacion);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void Eliminar(int asignacionId)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Asignaciones_Eliminar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AsignacionID", asignacionId);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
