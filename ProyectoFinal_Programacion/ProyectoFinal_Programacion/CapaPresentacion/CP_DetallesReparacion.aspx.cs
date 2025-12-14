using ProyectoFinal_Programacion.CapaLogica;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFinal_Programacion.CapaPresentacion
{
    public partial class CP_DetallesReparacion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarReparaciones();
                CargarDetalles();
                btnEliminar.Enabled = false;
            }
        }

        private void CargarReparaciones()
        {
            DataTable tabla = CL_Reparaciones.Listar();

            ddlReparacion.DataSource = tabla;
            ddlReparacion.DataTextField = "ReparacionID";  
            ddlReparacion.DataValueField = "ReparacionID";
            ddlReparacion.DataBind();

            ddlReparacion.Items.Insert(0, new ListItem("-- Seleccione --", ""));
        }

        private void CargarDetalles()
        {
            lblMensaje.Text = "";

            if (!int.TryParse(ddlReparacion.SelectedValue, out int reparacionID))
            {
                gvDetalles.DataSource = null;
                gvDetalles.DataBind();
                return;
            }

            DataTable tabla = CL_DetallesReparacion.Listar(reparacionID);
            gvDetalles.DataSource = tabla;
            gvDetalles.DataBind();
        }

        private void LimpiarFormulario()
        {
            hfDetalleID.Value = "";
            txtDescripcion.Text = "";
            txtFechaInicio.Text = "";
            txtFechaFin.Text = "";
            btnEliminar.Enabled = false;
        }

        protected void ddlReparacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarDetalles();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (!int.TryParse(ddlReparacion.SelectedValue, out int reparacionID))
            {
                lblMensaje.Text = "Debe seleccionar una reparacion.";
                return;
            }

            string descripcion = txtDescripcion.Text.Trim();
            if (string.IsNullOrEmpty(descripcion))
            {
                lblMensaje.Text = "La descripcion es obligatoria.";
                return;
            }

            DateTime? fechaInicio = null;
            DateTime? fechaFin = null;

            if (DateTime.TryParse(txtFechaInicio.Text, out DateTime fi))
                fechaInicio = fi;

            if (DateTime.TryParse(txtFechaFin.Text, out DateTime ff))
                fechaFin = ff;

            // Insertar o actualizar
            if (string.IsNullOrEmpty(hfDetalleID.Value))
            {
                CL_DetallesReparacion.Insertar(reparacionID, descripcion, fechaInicio, fechaFin);
            }
            else
            {
                int detalleID = int.Parse(hfDetalleID.Value);
                CL_DetallesReparacion.Actualizar(detalleID, reparacionID, descripcion, fechaInicio, fechaFin);
            }

            LimpiarFormulario();
            CargarDetalles();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (!string.IsNullOrEmpty(hfDetalleID.Value) &&
                int.TryParse(hfDetalleID.Value, out int detalleID))
            {
                try
                {
                    CL_DetallesReparacion.Eliminar(detalleID);
                    LimpiarFormulario();
                    CargarDetalles();
                    lblMensaje.Text = "Detalle eliminado correctamente.";
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("REFERENCE constraint"))
                        lblMensaje.Text = "No se puede eliminar el detalle porque está relacionado con otros registros.";
                    else
                        lblMensaje.Text = "Error al eliminar el detalle: " + ex.Message;
                }
            }
            else
            {
                lblMensaje.Text = "Seleccione un detalle valido para eliminar.";
            }
        }

        protected void gvDetalles_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvDetalles.SelectedRow;

            hfDetalleID.Value = fila.Cells[0].Text;
            txtDescripcion.Text = HttpUtility.HtmlDecode(fila.Cells[1].Text);
            txtFechaInicio.Text = fila.Cells[2].Text == "&nbsp;" ? "" : fila.Cells[2].Text;
            txtFechaFin.Text = fila.Cells[3].Text == "&nbsp;" ? "" : fila.Cells[3].Text;

            btnEliminar.Enabled = true;
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MenuWeb/Menu.aspx");
        }
    }
}
