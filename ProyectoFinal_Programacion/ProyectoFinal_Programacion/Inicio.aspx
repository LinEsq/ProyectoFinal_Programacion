<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ProyectoFinal_Programacion.Inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <label>Usuario</label>
            <br />
            <asp:TextBox ID="txtUsuario" runat="server"></asp:TextBox>
            <br />
            <label>Contrasena</label>
            <br />
            <asp:TextBox ID="txtContrasena" runat="server" TextMode="Password" ></asp:TextBox>
            <br />
            <asp:Button text="Ingresar" ID="btIngresar" runat="server" OnClick="btIngresar_Click" />
            <br />
            <asp:Label ID="lbMensaje" runat="server" Text=""></asp:Label>

        </div>
    </form>
</body>
</html>
