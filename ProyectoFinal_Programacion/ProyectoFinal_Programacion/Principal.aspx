<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Principal.aspx.cs" Inherits="ProyectoFinal_Programacion.Principal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Bienvenido a la pagina principal</h2>
            <asp:Label ID="lbMensaje" runat="server" Text="Aqui va el contenido principal"></asp:Label>
            <br />

            <asp:Label ID="lbNombre" runat="server"></asp:Label>  
            <br />

        </div>
    </form>
</body>
</html>
