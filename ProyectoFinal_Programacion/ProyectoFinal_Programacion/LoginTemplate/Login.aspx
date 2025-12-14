<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoFinal_Programacion.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login V18</title>

    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="icon" type="image/png" href="images/icons/favicon.ico" />

    <link rel="stylesheet" type="text/css" href="vendor/bootstrap/css/bootstrap.min.css" />
    <link rel="stylesheet" type="text/css" href="fonts/font-awesome-4.7.0/css/font-awesome.min.css" />
    <link rel="stylesheet" type="text/css" href="fonts/Linearicons-Free-v1.0.0/icon-font.min.css" />
    <link rel="stylesheet" type="text/css" href="vendor/animate/animate.css" />
    <link rel="stylesheet" type="text/css" href="vendor/css-hamburgers/hamburgers.min.css" />
    <link rel="stylesheet" type="text/css" href="vendor/animsition/css/animsition.min.css" />
    <link rel="stylesheet" type="text/css" href="vendor/select2/select2.min.css" />
    <link rel="stylesheet" type="text/css" href="vendor/daterangepicker/daterangepicker.css" />
    <link rel="stylesheet" type="text/css" href="css/util.css" />
    <link rel="stylesheet" type="text/css" href="css/main.css" />

    <!-- 🌊 OVERRIDES FINALES SIN ANIMACIÓN -->
    <style>
        /* bajar un poco el bloque del login */
        .container-login100 {
            padding-top: 60px !important;
            padding-bottom: 40px !important;
        }

        .login100-form {
            padding-top: 180px !important;
        }

        /* imagen con más brillo y contraste */
        .login100-more {
            filter: brightness(1.15) contrast(1.05) !important;
        }

        /* inputs */
        .input100 {
            background: #F7F7F7 !important;
            border-radius: 10px !important;
        }

        .focus-input100 {
            border-color: #4DBEFF !important;
        }

        /* 🌊 Título color mar */
        .login100-form-title {
            color: #0096FF !important; /* celeste profundo */
            font-weight: 600;
        }

        /* 🌊 BOTÓN CELESTE MAR SIN ANIMACIÓN */
        .login100-form-btn {
            background: #4DBEFF !important;
            box-shadow: 0 8px 20px rgba(77, 190, 255, 0.35) !important;
            color: #ffffff !important;
            border: none;
        }

        .login100-form-btn:hover {
            background: #2196F3 !important;
            box-shadow: 0 10px 24px rgba(33, 150, 243, 0.45) !important;
            transform: translateY(-1px);
        }
    </style>
</head>

<body style="background-color:#666666;">
    <div class="limiter">
        <div class="container-login100">
            <div class="wrap-login100">

                <!-- 📝 FORMULARIO ASP.NET -->
                <form id="form1" class="login100-form" runat="server">
                    <span class="login100-form-title p-b-43">
                        Login to continue
                    </span>

                    <!-- USUARIO -->
                    <div class="wrap-input100 validate-input" data-validate="Valid email is required">
                        <asp:TextBox ID="txtUsuario" CssClass="input100" runat="server"></asp:TextBox>
                        <span class="focus-input100"></span>
                        <span class="label-input100">Email</span>
                    </div>

                    <!-- CONTRASEÑA -->
                    <div class="wrap-input100 validate-input" data-validate="Password is required">
                        <asp:TextBox ID="txtClave" CssClass="input100" runat="server" TextMode="Password"></asp:TextBox>
                        <span class="focus-input100"></span>
                        <span class="label-input100">Password</span>
                    </div>

                    <!-- BOTÓN LOGIN ASP.NET -->
                    <div class="container-login100-form-btn m-t-20">
                        <asp:Button ID="btnLogin"
                            runat="server"
                            Text="Login"
                            CssClass="login100-form-btn"
                            OnClick="btnLogin_Click" />
                    </div>

                </form>

                <!-- 📸 IMAGEN LATERAL -->
                <div class="login100-more"></div>

            </div>
        </div>
    </div>

    <script src="vendor/jquery/jquery-3.2.1.min.js"></script>
    <script src="vendor/animsition/js/animsition.min.js"></script>
    <script src="vendor/bootstrap/js/popper.js"></script>
    <script src="vendor/bootstrap/js/bootstrap.min.js"></script>
    <script src="vendor/select2/select2.min.js"></script>
    <script src="vendor/daterangepicker/moment.min.js"></script>
    <script src="vendor/daterangepicker/daterangepicker.js"></script>
    <script src="vendor/countdowntime/countdowntime.js"></script>
    <script src="js/main.js"></script>
</body>
</html>
