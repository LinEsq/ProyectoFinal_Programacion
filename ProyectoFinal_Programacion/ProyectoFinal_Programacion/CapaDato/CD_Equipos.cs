using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ProyectoFinal_Programacion.CapaDatos
{
    public class CD_Equipos
    {
        public int EquipoID { get; set; }
        public string TipoEquipo { get; set; }
        public string Modelo { get; set; }
        public int UsuarioID { get; set; }

        private string conexion =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

// LISTAR
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_Equipos_Listar", cn))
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
// INSERTAR
        public void Insertar()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_Equipos_Insertar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoEquipo", TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", UsuarioID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ACTUALIZAR
        public void Actualizar()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_Equipos_Actualizar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EquipoID", EquipoID);
                cmd.Parameters.AddWithValue("@TipoEquipo", TipoEquipo);
                cmd.Parameters.AddWithValue("@Modelo", Modelo);
                cmd.Parameters.AddWithValue("@UsuarioID", UsuarioID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ELIMINAR
        public void Eliminar(int equipoID)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            using (SqlCommand cmd = new SqlCommand("sp_Equipos_Eliminar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", equipoID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}