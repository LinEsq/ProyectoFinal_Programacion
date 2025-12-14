<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="ProyectoFinal_Programacion.MenuWeb.Menu" %>

<!doctype html>
<html lang="en">
  <head>
  	<title>Sistema de Reparaciones</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">

	<link href='https://fonts.googleapis.com/css?family=Roboto:400,100,300,700' rel='stylesheet' type='text/css'>
	<link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css">
	<link rel="stylesheet" href="css/style.css">
  </head>

  <body>
	<section class="ftco-section">
		<div class="container">
			<div class="row justify-content-center">
				<div class="col-md-6 text-center mb-5">
					<h2 class="heading-section" style="color:#4db8ff; font-weight:bold;">
						Sistema de Reparaciones
					</h2>
				</div>
			</div>
		</div>

		<div class="container">
			<nav class="navbar navbar-expand-lg ftco_navbar ftco-navbar-light" id="ftco-navbar">
				<div class="container">

					<a class="navbar-brand" href="#">
						Bienvenid@, <asp:Label ID="lblNombre" runat="server" />
					</a>

					<button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#ftco-nav"
							aria-controls="ftco-nav" aria-expanded="false" aria-label="Toggle navigation">
						<span class="fa fa-bars"></span> Menu
					</button>

					<div class="collapse navbar-collapse" id="ftco-nav">
						<ul class="navbar-nav ml-auto">
							<li class="nav-item">
								<asp:HyperLink ID="hlEquipos" runat="server"
									NavigateUrl="~/CapaPresentacion/CP_Equipos.aspx"
									CssClass="nav-link">Equipos</asp:HyperLink>
							</li>

							<li class="nav-item">
								<asp:HyperLink ID="hlUsuarios" runat="server"
									NavigateUrl="~/CapaPresentacion/CP_Usuario.aspx"
									CssClass="nav-link">Usuarios</asp:HyperLink>
							</li>

							<li class="nav-item">
								<asp:HyperLink ID="hlReparaciones" runat="server"
									NavigateUrl="~/CapaPresentacion/CP_Reparaciones.aspx"
									CssClass="nav-link">Reparaciones</asp:HyperLink>
							</li>

							<li class="nav-item">
								<asp:HyperLink ID="hlDetReparaciones" runat="server"
									NavigateUrl="~/CapaPresentacion/CP_DetallesReparacion.aspx"
									CssClass="nav-link">Detalles reparaciones</asp:HyperLink>
							</li>

							<!-- NUEVO: Técnicos -->
							<li class="nav-item">
								<asp:HyperLink ID="hlTecnicos" runat="server"
									NavigateUrl="~/CapaPresentacion/CP_Tecnicos.aspx"
									CssClass="nav-link">Técnicos</asp:HyperLink>
							</li>

							<!-- NUEVO: Asignaciones -->
							<li class="nav-item">
								<asp:HyperLink ID="hlAsignaciones" runat="server"
									NavigateUrl="~/CapaPresentacion/CP_Asignaciones.aspx"
									CssClass="nav-link">Asignaciones</asp:HyperLink>
							</li>
						</ul>
					</div>

				</div>
			</nav>
		</div>
	</section>

	<script src="js/jquery.min.js"></script>
	<script src="js/popper.js"></script>
	<script src="js/bootstrap.min.js"></script>
	<script src="js/main.js"></script>

  </body>
</html>
