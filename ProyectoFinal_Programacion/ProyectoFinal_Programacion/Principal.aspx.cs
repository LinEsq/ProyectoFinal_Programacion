using System;
using System.Web.UI;
using ProyectoFinal_Programacion.CapaDatos;

namespace ProyectoFinal_Programacion
{
    public partial class Principal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CD_Usuarios usuario = new CD_Usuarios();

                // ⚠️ EJEMPLO: aquí deberías traer el usuario logueado
                lbNombre.Text = "Bienvenid@";
            }
        }
    }
}