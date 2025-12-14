using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ProyectoFinal_Programacion.CapaDatos
{
    public class CD_Usuarios
    {

        private static string cadena =
            ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;


        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }

// LISTAR
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuarios_Listar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                tabla.Load(dr);
            }

            return tabla;
        }

// INSERTAR
        public void Insertar()
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuarios_Insertar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@CorreoElectronico", CorreoElectronico);
                cmd.Parameters.AddWithValue("@Telefono", Telefono);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ACTUALIZAR
        public void Actualizar()
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuarios_Actualizar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UsuarioID", UsuarioID);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@CorreoElectronico", CorreoElectronico);
                cmd.Parameters.AddWithValue("@Telefono", Telefono);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

// ELIMINAR
        public void Eliminar(int usuarioID)
        {
            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuarios_Eliminar", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UsuarioID", usuarioID);

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
