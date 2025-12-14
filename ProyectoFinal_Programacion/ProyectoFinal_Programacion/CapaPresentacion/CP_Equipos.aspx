<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="CP_Equipos.aspx.cs"
    Inherits="ProyectoFinal_Programacion.CapaPresentacion.CP_Equipos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Mantenimiento de Equipos</title>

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
        .btn-azul:hover {
            background-color: #1d8fe8;
        }

        .btn-rojo {
            background-color: #ff4d4d;
            color: white;
            border: none;
            padding: 7px 14px;
            border-radius: 5px;
            cursor: pointer;
            margin-right: 5px;
        }
        .btn-rojo:hover {
            background-color: #cc0000;
        }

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

        .tabla-azul tr:nth-child(even) {
            background-color: #eef7ff;
        }

        .tabla-azul tr:hover {
            background-color: #d4ecff;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width:800px; margin:20px auto;">

            <h2>Mantenimiento de Equipos</h2>

            <asp:Button ID="btnVolver" runat="server" Text="Volver al menú"
                CssClass="btn-azul" OnClick="btnVolver_Click" />
            <br /><br />
            <hr />

            <asp:HiddenField ID="hfEquipoID" runat="server" />

            <table>
                <tr>
                    <td>Tipo de equipo:</td>
                    <td>
                        <asp:TextBox ID="txtTipoEquipo" runat="server" Width="250" />
                    </td>
                </tr>
                <tr>
                    <td>Modelo:</td>
                    <td>
                        <asp:TextBox ID="txtModelo" runat="server" Width="250" />
                    </td>
                </tr>
                <tr>
                    <td>Usuario:</td>
                    <td>
                        <asp:DropDownList ID="ddlUsuarios" runat="server" Width="260" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="padding-top:10px;">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo"
                            CssClass="btn-azul" OnClick="btnNuevo_Click" />
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar"
                            CssClass="btn-azul" OnClick="btnGuardar_Click" />
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar"
                            CssClass="btn-rojo" OnClick="btnEliminar_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="padding-top:10px;">
                        <asp:Label ID="lblMensaje" runat="server" ForeColor="Red" />
                    </td>
                </tr>
            </table>

            <hr />

            <asp:GridView ID="gvEquipos" runat="server"
                CssClass="tabla-azul"
                AutoGenerateColumns="False"
                OnSelectedIndexChanged="gvEquipos_SelectedIndexChanged"
                DataKeyNames="EquipoID,UsuarioID">
                <Columns>
                    <asp:BoundField DataField="EquipoID" HeaderText="ID" />
                    <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo de equipo" />
                    <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
                    <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                </Columns>
            </asp:GridView>

        </div>
    </form>
</body>
</html>
