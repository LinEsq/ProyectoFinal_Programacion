using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFinal_Programacion.MenuWeb
{
    public partial class Menu : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["NombreUsuario"] != null)
                {
                    lblNombre.Text = Session["NombreUsuario"].ToString();
                }
                else
                {
                    // Si entran sin login, los devolvemos
                    Response.Redirect("~/Login.aspx");
                }
            }
        }
    }
}