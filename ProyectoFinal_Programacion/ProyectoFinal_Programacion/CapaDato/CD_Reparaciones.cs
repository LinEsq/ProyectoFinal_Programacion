using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoFinal_Programacion.CapaDatos
{
    public class CD_Reparaciones
    {
        public int ReparacionID { get; set; }
        public int EquipoID { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }

        private string conexion =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

// LISTAR TODAS LAS REPARACIONES
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_Reparaciones_Listar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    tabla.Load(dr);
                }
            }

            return tabla;
        }

// INSERTAR NUEVA REPARACION
        public void Insertar()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_Reparaciones_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EquipoID", EquipoID);
                cmd.Parameters.AddWithValue("@FechaSolicitud", FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", Estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ACTUALIZAR REPARACION 
        public void Actualizar()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_Reparaciones_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ReparacionID", ReparacionID);
                cmd.Parameters.AddWithValue("@EquipoID", EquipoID);
                cmd.Parameters.AddWithValue("@FechaSolicitud", FechaSolicitud);
                cmd.Parameters.AddWithValue("@Estado", Estado);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ELIMINAR REPARACION
        public void Eliminar(int reparacionID)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_Reparaciones_Eliminar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReparacionID", reparacionID);

                cn.Open();

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {

                    if (ex.Number == 547)
                    {
                        throw new Exception("No se puede eliminar la reparación porque tiene detalles asociados.");
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }
    }
}