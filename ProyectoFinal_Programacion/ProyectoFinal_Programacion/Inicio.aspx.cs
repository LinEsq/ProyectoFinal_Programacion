using ProyectoFinal_Programacion.CapaPresentacion;
using System;
using System.Web.UI;

namespace ProyectoFinal_Programacion
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Si alguien entra a Inicio.aspx, lo mandamos al Login nuevo
            Response.Redirect("~/Login.aspx");
        }

        // Lo dejamos porque lo usas en otras partes como Inicio.JavaScriptHelper
        public static class JavaScriptHelper
        {
            public static void MostrarAlerta(Page page, string message)
            {
                string script = $"<script type='text/javascript'>alert('{message}');</script>";
                ClientScriptManager cs = page.ClientScript;
                cs.RegisterStartupScript(page.GetType(), "AlertScript", script);
            }
        }

        // Este botón ya no hace nada de login, por si sigue en el .aspx
        protected void btIngresar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login.aspx");
        }
    }
}
