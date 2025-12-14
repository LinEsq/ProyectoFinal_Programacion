using System;
using System.Data;
using ProyectoFinal_Programacion.CapaLogica;

namespace ProyectoFinal_Programacion.CapaPresentacion
{
    public partial class CP_Equipos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUsuarios();
                CargarEquipos();
                btnEliminar.Enabled = false;
            }
        }

        private void CargarUsuarios()
        {
            DataTable dt = CL_Usuarios.Listar();

            ddlUsuarios.DataSource = dt;
            ddlUsuarios.DataTextField = "Nombre";      
            ddlUsuarios.DataValueField = "UsuarioID";  
            ddlUsuarios.DataBind();

            ddlUsuarios.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Seleccione --", "0"));
        }

        private void CargarEquipos()
        {
            DataTable dt = CL_Equipos.Listar(); // debe devolver EquipoID, TipoEquipo, Modelo, UsuarioID, NombreUsuario
            gvEquipos.DataSource = dt;
            gvEquipos.DataBind();
        }

        private void Limpiar()
        {
            hfEquipoID.Value = "";
            txtTipoEquipo.Text = "";
            txtModelo.Text = "";
            ddlUsuarios.SelectedIndex = 0;
            gvEquipos.SelectedIndex = -1;

            btnEliminar.Enabled = false;
            lblMensaje.Text = "";
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MenuWeb/Menu.aspx");
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTipoEquipo.Text) ||
                    string.IsNullOrWhiteSpace(txtModelo.Text) ||
                    ddlUsuarios.SelectedValue == "0")
                {
                    lblMensaje.Text = "Complete Tipo de equipo, Modelo y seleccione un Usuario.";
                    return;
                }

                int usuarioID = int.Parse(ddlUsuarios.SelectedValue);

         
                if (string.IsNullOrEmpty(hfEquipoID.Value))
                {
                    CL_Equipos.Insertar(txtTipoEquipo.Text.Trim(), txtModelo.Text.Trim(), usuarioID);
                    lblMensaje.Text = "Equipo agregado correctamente.";
                }
                else
                {
                    int equipoID = int.Parse(hfEquipoID.Value);
                    CL_Equipos.Actualizar(equipoID, txtTipoEquipo.Text.Trim(), txtModelo.Text.Trim(), usuarioID);
                    lblMensaje.Text = "Equipo actualizado correctamente.";
                }

                CargarEquipos();
                Limpiar();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(hfEquipoID.Value))
                {
                    lblMensaje.Text = "Seleccione un equipo para eliminar.";
                    return;
                }

                int equipoID = int.Parse(hfEquipoID.Value);
                CL_Equipos.Eliminar(equipoID);

                lblMensaje.Text = "Equipo eliminado correctamente.";
                CargarEquipos();
                Limpiar();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("REFERENCE constraint"))
                    lblMensaje.Text = "No se puede eliminar el equipo porque tiene reparaciones asociadas.";
                else
                    lblMensaje.Text = "Error al eliminar el equipo: " + ex.Message;
            }
        }

        protected void gvEquipos_SelectedIndexChanged(object sender, EventArgs e)
        {

            int equipoID = Convert.ToInt32(gvEquipos.SelectedDataKey.Values["EquipoID"]);
            int usuarioID = Convert.ToInt32(gvEquipos.SelectedDataKey.Values["UsuarioID"]);

            hfEquipoID.Value = equipoID.ToString();

            txtTipoEquipo.Text = gvEquipos.SelectedRow.Cells[1].Text;
            txtModelo.Text = gvEquipos.SelectedRow.Cells[2].Text;

            ddlUsuarios.SelectedValue = usuarioID.ToString();

            btnEliminar.Enabled = true;
            lblMensaje.Text = "";
        }
    }
}
