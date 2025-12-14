<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="CP_DetallesReparacion.aspx.cs"
    Inherits="ProyectoFinal_Programacion.CapaPresentacion.CP_DetallesReparacion" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Detalles de Reparación</title>

    <style>
        body {
            font-family: Arial;
            margin: 25px;
        }

        h2 {
            color: #3ba9ff;
            font-weight: bold;
        }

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
            width: 160px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="width:850px; margin:20px auto;">

            <h2>Detalles de Reparación</h2>

            <!-- BOTON VOLVER -->
            <asp:Button ID="btnVolver" runat="server" Text="Volver al menú"
                CssClass="btn-azul" OnClick="btnVolver_Click" />
            <br /><br />
            <hr />

            <asp:HiddenField ID="hfDetalleID" runat="server" />

            <!-- CAMPOS -->
            <div class="campo">
                <label>Reparación:</label>
                <asp:DropDownList ID="ddlReparacion" runat="server"
                    Width="260" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlReparacion_SelectedIndexChanged" />
            </div>

            <div class="campo">
                <label>Descripción:</label>
                <asp:TextBox ID="txtDescripcion" runat="server"
                    Width="400" TextMode="MultiLine" Rows="3" />
            </div>

            <div class="campo">
                <label>Fecha inicio:</label>
                <asp:TextBox ID="txtFechaInicio" runat="server" TextMode="Date" />
            </div>

            <div class="campo">
                <label>Fecha fin:</label>
                <asp:TextBox ID="txtFechaFin" runat="server" TextMode="Date" />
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
            <asp:GridView ID="gvDetalles" runat="server"
                CssClass="tabla-azul"
                AutoGenerateColumns="False"
                DataKeyNames="DetalleID"
                OnSelectedIndexChanged="gvDetalles_SelectedIndexChanged">

                <Columns>
                    <asp:BoundField DataField="DetalleID" HeaderText="ID Detalle" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:BoundField DataField="FechaInicio" HeaderText="Fecha inicio"
                        DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="FechaFin" HeaderText="Fecha fin"
                        DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                </Columns>

            </asp:GridView>

        </div>
    </form>
</body>
</html>
