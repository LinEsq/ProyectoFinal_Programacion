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
    public partial class CP_Asignaciones : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarReparaciones();
                CargarTecnicos();
                CargarAsignaciones();

                txtFecha.Text = DateTime.Today.ToString("yyyy-MM-dd");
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
        }

        private void CargarTecnicos()
        {
            DataTable tabla = CL_Tecnicos.Listar();

            ddlTecnico.DataSource = tabla;
            ddlTecnico.DataTextField = "Nombre";
            ddlTecnico.DataValueField = "TecnicoID";
            ddlTecnico.DataBind();
        }

        private void CargarAsignaciones()
        {
            gvAsignaciones.DataSource = CL_Asignaciones.Listar();
            gvAsignaciones.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            hfAsignacionID.Value = string.Empty;
            txtFecha.Text = DateTime.Today.ToString("yyyy-MM-dd");
            lblMensaje.Text = string.Empty;
            btnEliminar.Enabled = false;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                int reparacionId = int.Parse(ddlReparacion.SelectedValue);
                int tecnicoId = int.Parse(ddlTecnico.SelectedValue);
                DateTime fecha = DateTime.Parse(txtFecha.Text);

                if (string.IsNullOrEmpty(hfAsignacionID.Value))
                {
                    // INSERTAR
                    CL_Asignaciones.Insertar(reparacionId, tecnicoId, fecha);
                    lblMensaje.Text = "Asignación registrada correctamente.";
                }
                else
                {
                    // ACTUALIZAR
                    int asignacionId = int.Parse(hfAsignacionID.Value);
                    CL_Asignaciones.Actualizar(asignacionId, reparacionId, tecnicoId, fecha);
                    lblMensaje.Text = "Asignación actualizada correctamente.";
                }

                CargarAsignaciones();
                btnEliminar.Enabled = false;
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
                if (!string.IsNullOrEmpty(hfAsignacionID.Value))
                {
                    int asignacionId = int.Parse(hfAsignacionID.Value);
                    CL_Asignaciones.Eliminar(asignacionId);

                    lblMensaje.Text = "Asignacion eliminada correctamente.";
                    hfAsignacionID.Value = string.Empty;

                    CargarAsignaciones();
                    btnEliminar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("REFERENCE constraint"))
                    lblMensaje.Text = "No se puede eliminar la asignacion porque esta relacionada con otros registros.";
                else
                    lblMensaje.Text = "Error al eliminar la asignacion: " + ex.Message;
            }
        }

        protected void gvAsignaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            var fila = gvAsignaciones.SelectedRow;

            int id = Convert.ToInt32(gvAsignaciones.DataKeys[fila.RowIndex].Value);
            hfAsignacionID.Value = id.ToString();

            ddlReparacion.SelectedValue = fila.Cells[1].Text;
            ddlTecnico.SelectedValue = fila.Cells[2].Text;

            DateTime fecha;
            if (DateTime.TryParse(fila.Cells[3].Text, out fecha))
            {
                txtFecha.Text = fecha.ToString("yyyy-MM-dd");
            }

            btnEliminar.Enabled = true;
            lblMensaje.Text = string.Empty;
        }
        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MenuWeb/Menu.aspx");
        }
    }
}