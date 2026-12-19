
<%@ Page Language="C#"
    AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="SchoolManagementSystem.Account.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>School Management - Login</title>

    <meta name="viewport"
          content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <style>
        body {
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            background: linear-gradient(135deg, #172554, #2563eb);
            font-family: Arial, sans-serif;
        }

        .login-card {
            width: 100%;
            max-width: 420px;
            padding: 35px;
            border-radius: 20px;
            background: white;
            box-shadow: 0 15px 45px rgba(0,0,0,.2);
        }

        .login-icon {
            width: 75px;
            height: 75px;
            border-radius: 50%;
            background: #dbeafe;
            color: #1d4ed8;
            display: flex;
            justify-content: center;
            align-items: center;
            margin: auto;
            font-size: 35px;
        }

        .form-control {
            padding: 12px;
            border-radius: 10px;
        }

        .login-btn {
            padding: 12px;
            border-radius: 10px;
            font-weight: bold;
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <div class="login-card">

        <div class="text-center mb-4">

            <div class="login-icon">🎓</div>

            <h3 class="mt-3 fw-bold">
                School Management
            </h3>

            <p class="text-muted">
                Login to your account
            </p>

        </div>

        <div class="mb-3">

            <label class="form-label">Username</label>

            <asp:TextBox ID="txtUsername"
                runat="server"
                CssClass="form-control"
                MaxLength="100"
                placeholder="Enter username" />

        </div>

        <div class="mb-3">

            <label class="form-label">Password</label>

            <asp:TextBox ID="txtPassword"
                runat="server"
                TextMode="Password"
                CssClass="form-control"
                placeholder="Enter password" />

        </div>

        <asp:Label ID="lblMessage"
            runat="server"
            CssClass="text-danger d-block mb-3"
            EnableViewState="false" />

        <asp:Button ID="btnLogin"
            runat="server"
            Text="Login"
            CssClass="btn btn-primary w-100 login-btn"
            OnClick="btnLogin_Click" />

        <p class="text-center text-muted mt-4 mb-0">
            School Management System
        </p>

    </div>

</form>
</body>
</html>
