using ProyectoFinal_Programacion.CapaDatos;
using ProyectoFinal_Programacion.CapaLogica;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFinal_Programacion.CapaPresentacion
{
    public partial class CP_Reparaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEquipos();
                CargarReparaciones();
                btnEliminar.Enabled = false;
            }
        }

        private void CargarEquipos()
        {
            // Usa tu CL_Equipos.Listar()
            DataTable tabla = CL_Equipos.Listar();


            if (!tabla.Columns.Contains("Descripcion"))
            {
                tabla.Columns.Add("Descripcion", typeof(string),
                    "TipoEquipo + ' - ' + Modelo + ' (' + NombreUsuario + ')'");
            }

            ddlEquipos.DataSource = tabla;
            ddlEquipos.DataTextField = "Descripcion"; 
            ddlEquipos.DataValueField = "EquipoID";  
            ddlEquipos.DataBind();

            ddlEquipos.Items.Insert(0, new ListItem("-- Seleccione --", ""));
        }

        private void CargarReparaciones()
        {
            DataTable tabla = CL_Reparaciones.Listar();
            gvReparaciones.DataSource = tabla;
            gvReparaciones.DataBind();
        }

        private void LimpiarFormulario()
        {
            hfReparacionID.Value = string.Empty;
            ddlEquipos.SelectedIndex = 0;
            txtFechaSolicitud.Text = string.Empty;
            ddlEstado.SelectedIndex = 0;
            lblMensaje.Text = string.Empty;
            btnEliminar.Enabled = false;
        }

        //BOTONES 

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;

            // Validar equipo
            if (!int.TryParse(ddlEquipos.SelectedValue, out int equipoID))
            {
                lblMensaje.Text = "Debe seleccionar un equipo.";
                return;
            }

            // Validar fecha
            if (!DateTime.TryParse(txtFechaSolicitud.Text, out DateTime fechaSolicitud))
            {
                lblMensaje.Text = "La fecha de solicitud no es válida.";
                return;
            }

            // Validar estado
            string estado = ddlEstado.SelectedValue;
            if (string.IsNullOrEmpty(estado))
            {
                lblMensaje.Text = "Debe seleccionar un estado.";
                return;
            }

            // Insertar o actualizar
            if (string.IsNullOrEmpty(hfReparacionID.Value))
            {
                // INSERT
                CL_Reparaciones.Insertar(equipoID, fechaSolicitud, estado);
            }
            else
            {
                // UPDATE
                int reparacionID = int.Parse(hfReparacionID.Value);
                CL_Reparaciones.Actualizar(reparacionID, equipoID, fechaSolicitud, estado);
            }

            LimpiarFormulario();
            CargarReparaciones();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (string.IsNullOrEmpty(hfReparacionID.Value) ||
                !int.TryParse(hfReparacionID.Value, out int reparacionID))
            {
                lblMensaje.Text = "Seleccione una reparación válida para eliminar.";
                return;
            }

            try
            {
                CL_Reparaciones.Eliminar(reparacionID);

                lblMensaje.Text = "Reparación eliminada correctamente.";
                LimpiarFormulario(); 
                CargarReparaciones();
            }
            catch (Exception ex)
            {

                if (ex.Message.Contains("REFERENCE constraint"))
                    lblMensaje.Text = "No se puede eliminar la reparación porque tiene detalles y/o asignaciones asociadas.";
                else
                    lblMensaje.Text = "Error al eliminar la reparacion: " + ex.Message;
            }
        }

        // GRIDVIEW

        protected void gvReparaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvReparaciones.SelectedRow;


            hfReparacionID.Value = fila.Cells[0].Text;

            string equipoID = fila.Cells[1].Text;
            if (ddlEquipos.Items.FindByValue(equipoID) != null)
                ddlEquipos.SelectedValue = equipoID;

            txtFechaSolicitud.Text = fila.Cells[2].Text;
            ddlEstado.SelectedValue = fila.Cells[3].Text;

            btnEliminar.Enabled = true;
        }

        protected void btnVolver_Click(object sender, EventArgs e)
{
    Response.Redirect("~/MenuWeb/Menu.aspx");
}
    }
}