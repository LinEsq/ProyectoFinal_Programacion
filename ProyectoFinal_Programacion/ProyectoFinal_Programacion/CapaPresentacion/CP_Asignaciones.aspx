<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="CP_Asignaciones.aspx.cs"
    Inherits="ProyectoFinal_Programacion.CapaPresentacion.CP_Asignaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Mantenimiento de Asignaciones</title>

    <style>
        body {
            font-family: Arial;
            margin: 25px;
        }

        h2 {
            color: #3ba9ff;
            font-weight: bold;
        }

        /*Botones */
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

            <h2>Asignaciones</h2>

 <!-- BOTON VOLVER -->
            <asp:Button ID="btnVolver" runat="server" Text="Volver al menú"
                CssClass="btn-azul" OnClick="btnVolver_Click" />
            <br /><br />
            <hr />

            <asp:HiddenField ID="hfAsignacionID" runat="server" />

 <!-- CAMPOS -->
            <div class="campo">
                <label>Reparación:</label>
                <asp:DropDownList ID="ddlReparacion" runat="server" Width="260" />
            </div>

            <div class="campo">
                <label>Técnico:</label>
                <asp:DropDownList ID="ddlTecnico" runat="server" Width="260" />
            </div>

            <div class="campo">
                <label>Fecha asignación:</label>
                <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" />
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
            <asp:GridView ID="gvAsignaciones" runat="server"
                CssClass="tabla-azul"
                AutoGenerateColumns="False"
                DataKeyNames="AsignacionID"
                OnSelectedIndexChanged="gvAsignaciones_SelectedIndexChanged">

                <Columns>
                    <asp:BoundField DataField="AsignacionID" HeaderText="ID" />
                    <asp:BoundField DataField="ReparacionID" HeaderText="Reparación" />
                    <asp:BoundField DataField="TecnicoID" HeaderText="ID Técnico" />
                    <asp:BoundField DataField="FechaAsignacion" HeaderText="Fecha"
                        DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="NombreTecnico" HeaderText="Nombre técnico" />
                    <asp:BoundField DataField="EstadoReparacion" HeaderText="Estado reparación" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                </Columns>

            </asp:GridView>

        </div>
    </form>
</body>
</html>
