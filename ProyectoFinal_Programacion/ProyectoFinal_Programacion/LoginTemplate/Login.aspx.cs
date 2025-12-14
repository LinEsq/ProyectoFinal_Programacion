using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoFinal_Programacion.CapaLogica;

namespace ProyectoFinal_Programacion
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();   // correo
            string contrasena = txtClave.Text.Trim();

            int existe = CL_Usuario.ValidarUsuario(usuario, contrasena);

            if (existe == 1)
            {
                // Guardamos el correo (o usuario) en sesión
                Session["NombreUsuario"] = usuario;

                Response.Redirect("~/MenuWeb/Menu.aspx");
            }
            else
            {
                Inicio.JavaScriptHelper.MostrarAlerta(
                    this,
                    "Usuario o contrasena incorrecta"
                );
            }
        }
    }
}
