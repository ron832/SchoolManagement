
<%@ Page Language="C#"
    AutoEventWireup="true"
    CodeBehind="SetupAdmin.aspx.cs"
    Inherits="SchoolManagementSystem.Account.SetupAdmin" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Create Initial Admin</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />
</head>
<body class="bg-light">
<form id="form1" runat="server">

    <div class="container mt-5">
        <div class="card shadow mx-auto p-4"
             style="max-width:450px">

            <h3 class="text-center mb-4">
                Initial Admin Setup
            </h3>

            <label>Username</label>
            <asp:TextBox ID="txtUsername"
                runat="server"
                CssClass="form-control mb-3"
                MaxLength="100" />

            <label>Password</label>
            <asp:TextBox ID="txtPassword"
                runat="server"
                TextMode="Password"
                CssClass="form-control mb-3" />

            <label>Confirm Password</label>
            <asp:TextBox ID="txtConfirmPassword"
                runat="server"
                TextMode="Password"
                CssClass="form-control mb-3" />

            <asp:Button ID="btnCreate"
                runat="server"
                Text="Create Admin Account"
                CssClass="btn btn-primary w-100"
                OnClick="btnCreate_Click" />

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="d-block mt-3" />

        </div>
    </div>

</form>
</body>
</html>
