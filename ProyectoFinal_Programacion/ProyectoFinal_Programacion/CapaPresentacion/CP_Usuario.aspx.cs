using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoFinal_Programacion.CapaLogica;

namespace ProyectoFinal_Programacion.CapaPresentacion
{
    public partial class CP_Usuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUsuarios();
                btnEliminar.Enabled = false;
                lblMensaje.Text = string.Empty;
            }
        }

        // ================== CARGA DE USUARIOS ==================

        private void CargarUsuarios()
        {
            DataTable tabla = CL_Usuarios.Listar();
            gvUsuarios.DataSource = tabla;
            gvUsuarios.DataBind();
        }

        // ================== LIMPIAR FORMULARIO ==================

        private void LimpiarFormulario()
        {
            hfUsuarioID.Value = string.Empty;
            txtNombre.Text = string.Empty;
            txtCorreo.Text = string.Empty;
            txtTelefono.Text = string.Empty;

            lblMensaje.Text = string.Empty;
            btnEliminar.Enabled = false;
        }

        // ================== BOTONES ==================

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;

            string nombre = txtNombre.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            // Validaciones básicas
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(correo))
            {
                lblMensaje.Text = "El nombre y el correo son obligatorios.";
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(hfUsuarioID.Value))
                {
                    // INSERTAR
                    CL_Usuarios.Insertar(nombre, correo, telefono);
                    lblMensaje.Text = "Usuario registrado correctamente.";
                }
                else
                {
                    // ACTUALIZAR
                    int usuarioID = int.Parse(hfUsuarioID.Value);
                    CL_Usuarios.Actualizar(usuarioID, nombre, correo, telefono);
                    lblMensaje.Text = "Usuario actualizado correctamente.";
                }

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = string.Empty;

            if (!string.IsNullOrEmpty(hfUsuarioID.Value) &&
                int.TryParse(hfUsuarioID.Value, out int usuarioID))
            {
                try
                {
                    CL_Usuarios.Eliminar(usuarioID);
                    LimpiarFormulario();
                    CargarUsuarios();
                    lblMensaje.Text = "Usuario eliminado correctamente.";
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "Error: " + ex.Message;
                }
            }
                else
                {
                    lblMensaje.Text = "Debes seleccionar un usuario.";
                }
        }

        // ================== GRIDVIEW ==================

        protected void gvUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvUsuarios.SelectedRow;

            // 0: UsuarioID
            // 1: Nombre
            // 2: CorreoElectronico
            // 3: Telefono

            hfUsuarioID.Value = fila.Cells[0].Text;

            txtNombre.Text = HttpUtility.HtmlDecode(fila.Cells[1].Text);
            txtCorreo.Text = HttpUtility.HtmlDecode(fila.Cells[2].Text);
            txtTelefono.Text = HttpUtility.HtmlDecode(fila.Cells[3].Text);

            btnEliminar.Enabled = true;
            lblMensaje.Text = string.Empty;
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/MenuWeb/Menu.aspx");
        }
    }
}
