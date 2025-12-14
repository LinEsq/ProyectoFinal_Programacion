using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ProyectoFinal_Programacion.CapaDatos
{
    public class CD_Tecnicos
    {
        private static string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

// LISTAR
        public static DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Tecnicos_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                tabla.Load(dr);
            }

            return tabla;
        }

// INSERTAR
        public static void Insertar(string nombre, string especialidad)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Tecnicos_Insertar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Especialidad", especialidad);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ACTUALIZAR
        public static void Actualizar(int tecnicoId, string nombre, string especialidad)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Tecnicos_Actualizar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoId);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Especialidad", especialidad);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
// ELIMINAR
        public static void Eliminar(int tecnicoId)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Tecnicos_Eliminar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TecnicoID", tecnicoId);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
