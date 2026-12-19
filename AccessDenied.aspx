
<%@ Page Language="C#"
    AutoEventWireup="true"
    MasterPageFile="~/Site.Master"
    CodeBehind="AccessDenied.aspx.cs"
    Inherits="SchoolManagementSystem.AccessDenied" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container text-center mt-5">

        <h1 class="display-1 text-danger">403</h1>

        <h2>Access Denied</h2>

        <p class="text-muted">
            You don't have permission to access this page.
        </p>

        <a href="~/Default.aspx"
           runat="server"
           class="btn btn-primary">
            Go to Home
        </a>

    </div>

</asp:Content>
