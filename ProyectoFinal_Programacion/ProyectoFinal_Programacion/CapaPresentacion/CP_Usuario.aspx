<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="CP_Usuario.aspx.cs"
    Inherits="ProyectoFinal_Programacion.CapaPresentacion.CP_Usuario" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Mantenimiento de Usuarios</title>

    <style>
        body {
            font-family: Arial;
            margin: 25px;
        }

        h2 {
            color: #3ba9ff;
            font-weight: bold;
        }

        /* Botones */
        .btn-azul {
            background-color: #3ba9ff;
            color: white;
            border: none;
            padding: 7px 14px;
            border-radius: 5px;
            cursor: pointer;
            margin-right: 5px;
        }
        .btn-azul:hover { background-color: #1d8fe8; }

        .btn-rojo {
            background-color: #ff4d4d;
            color: white;
            border: none;
            padding: 7px 14px;
            border-radius: 5px;
            cursor: pointer;
            margin-right: 5px;
        }
        .btn-rojo:hover { background-color: #cc0000; }

        /* Tabla */
        .tabla-azul {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }
        .tabla-azul th {
            background-color: #3ba9ff;
            color: white;
            padding: 10px;
            border: 1px solid #ddd;
        }
        .tabla-azul td {
            padding: 8px;
            border: 1px solid #ddd;
        }
        .tabla-azul tr:nth-child(even) { background-color: #eef7ff; }
        .tabla-azul tr:hover { background-color: #d4ecff; }

        .campo {
            margin-bottom: 10px;
            display: block;
        }

        label {
            display: inline-block;
            width: 140px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width:800px; margin:20px auto;">

            <h2>Usuarios</h2>

            <!-- BOTÓN VOLVER -->
            <asp:Button ID="btnVolver" runat="server" Text="Volver al menú"
                CssClass="btn-azul" OnClick="btnVolver_Click" />
            <br /><br />
            <hr />

            <asp:HiddenField ID="hfUsuarioID" runat="server" />

            <!-- CAMPOS -->
            <div class="campo">
                <label>Nombre:</label>
                <asp:TextBox ID="txtNombre" runat="server" Width="260" />
            </div>

            <div class="campo">
                <label>Correo:</label>
                <asp:TextBox ID="txtCorreo" runat="server" Width="260" />
            </div>

            <div class="campo">
                <label>Teléfono:</label>
                <asp:TextBox ID="txtTelefono" runat="server" Width="260" />
            </div>

            <!-- BOTONES CRUD -->
            <asp:Button ID="btnNuevo" runat="server" Text="Nuevo"
                CssClass="btn-azul" OnClick="btnNuevo_Click" />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar"
                CssClass="btn-azul" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar"
                CssClass="btn-rojo" OnClick="btnEliminar_Click" />

            <br /><br />

            <!-- MENSAJE -->
            <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" />
            <br /><br />

            <!-- TABLA -->
            <asp:GridView ID="gvUsuarios" runat="server"
                CssClass="tabla-azul"
                AutoGenerateColumns="False"
                DataKeyNames="UsuarioID"
                OnSelectedIndexChanged="gvUsuarios_SelectedIndexChanged">

                <Columns>
                    <asp:BoundField DataField="UsuarioID" HeaderText="ID" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <asp:BoundField DataField="CorreoElectronico" HeaderText="Correo" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                </Columns>

            </asp:GridView>

        </div>
    </form>
</body>
</html>
