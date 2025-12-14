using ProyectoFinal_Programacion.CapaLogica;
using System;
using System.Data;
using System.Web.UI;

namespace ProyectoFinal_Programacion.CapaPresentacion
{
    public partial class CP_Tecnicos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarTecnicos();
                btnEliminar.Enabled = false;
            }
        }

        private void CargarTecnicos()
        {
            gvTecnicos.DataSource = CL_Tecnicos.Listar();
            gvTecnicos.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            hfTecnicoID.Value = string.Empty;
            txtNombre.Text = string.Empty;
            txtEspecialidad.Text = string.Empty;
            lblMensaje.Text = string.Empty;
            btnEliminar.Enabled = false;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string especialidad = txtEspecialidad.Text.Trim();

                if (string.IsNullOrEmpty(nombre))
                {
                    lblMensaje.Text = "El nombre es obligatorio.";
                    return;
                }

                if (string.IsNullOrEmpty(hfTecnicoID.Value))
                {
                    // INSERTAR
                    CL_Tecnicos.Insertar(nombre, especialidad);
                    lblMensaje.Text = "Técnico registrado correctamente.";
                }
                else
                {
                    // ACTUALIZAR
                    int tecnicoId = int.Parse(hfTecnicoID.Value);
                    CL_Tecnicos.Actualizar(tecnicoId, nombre, especialidad);
                    lblMensaje.Text = "Técnico actualizado correctamente.";
                }

                CargarTecnicos();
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
                if (!string.IsNullOrEmpty(hfTecnicoID.Value))
                {
                    int tecnicoId = int.Parse(hfTecnicoID.Value);
                    CL_Tecnicos.Eliminar(tecnicoId);

                    lblMensaje.Text = "Técnico eliminado correctamente.";

                    hfTecnicoID.Value = string.Empty;
                    txtNombre.Text = string.Empty;
                    txtEspecialidad.Text = string.Empty;

                    CargarTecnicos();
                    btnEliminar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("REFERENCE constraint"))
                    lblMensaje.Text = "No se puede eliminar el técnico porque tiene asignaciones asociadas.";
                else
                    lblMensaje.Text = "Error al eliminar el técnico: " + ex.Message;
            }
        }

        protected void gvTecnicos_SelectedIndexChanged(object sender, EventArgs e)
        {
            var fila = gvTecnicos.SelectedRow;

            int id = Convert.ToInt32(gvTecnicos.DataKeys[fila.RowIndex].Value);
            hfTecnicoID.Value = id.ToString();

            txtNombre.Text = fila.Cells[1].Text;
            txtEspecialidad.Text = fila.Cells[2].Text;

            btnEliminar.Enabled = true;
            lblMensaje.Text = string.Empty;
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MenuWeb/Menu.aspx");
        }
    }
}
