using ProyectoFinal_Programacion.CapaDatos;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoFinal_Programacion.CapaLogica
{

    public static class CL_Usuarios
    {
// LISTAR TODOS LOS USUARIOS
        public static DataTable Listar()
        {
            CD_Usuarios datos = new CD_Usuarios();
            return datos.Listar();
        }

// INSERTAR NUEVO USUARIO
        public static void Insertar(string nombre, string correo, string telefono)
        {
            CD_Usuarios datos = new CD_Usuarios
            {
                Nombre = nombre,
                CorreoElectronico = correo,
                Telefono = telefono
            };

            datos.Insertar();
        }
// ACTUALIZAR USUARIO 
        public static void Actualizar(int usuarioID, string nombre, string correo, string telefono)
        {
            CD_Usuarios datos = new CD_Usuarios
            {
                UsuarioID = usuarioID,
                Nombre = nombre,
                CorreoElectronico = correo,
                Telefono = telefono
            };

            datos.Actualizar();
        }

// ELIMINAR USUARIO
        public static void Eliminar(int usuarioID)
        {
            CD_Usuarios datos = new CD_Usuarios();
            datos.Eliminar(usuarioID);
        }
    }

    public static class CL_Usuario
    {
        public static int ValidarUsuario(string usuario, string contrasena)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "SELECT correo, contrasena " +
                "FROM dbo.usuario " +
                "WHERE correo = @correo AND contrasena = @contrasena",
                conexion))
            {
                comando.Parameters.AddWithValue("@correo", usuario);
                comando.Parameters.AddWithValue("@contrasena", contrasena);

                conexion.Open();
                using (SqlDataReader registro = comando.ExecuteReader())
                {
                    // Si hay al menos un registro, el usuario existe
                    return registro.Read() ? 1 : 0;
                }
            }
        }
    }
}
