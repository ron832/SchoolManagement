
<%@ Page Language="C#"
    AutoEventWireup="true"
    CodeBehind="UserManagement.aspx.cs"
    Inherits="SchoolManagementSystem.Admin.UserManagement"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="container mt-4">

    <h2 class="mb-4">User Management</h2>

    <div class="card shadow-sm mb-4">
        <div class="card-header bg-primary text-white">
            Create New User
        </div>

        <div class="card-body">

            <div class="row g-3">

                <div class="col-md-4">
                    <label>Username</label>
                    <asp:TextBox ID="txtUsername"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="100" />
                </div>

                <div class="col-md-4">
                    <label>Password</label>
                    <asp:TextBox ID="txtPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control" />
                </div>

                <div class="col-md-4">
                    <label>Role</label>
                    <asp:DropDownList ID="ddlRole"
                        runat="server"
                        CssClass="form-select" />
                </div>

            </div>

            <asp:Button ID="btnCreate"
                runat="server"
                Text="Create User"
                CssClass="btn btn-success mt-3"
                OnClick="btnCreate_Click" />

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="d-block mt-3" />

        </div>
    </div>

    <div class="card shadow-sm">

        <div class="card-header bg-dark text-white">
            Registered Users
        </div>

        <div class="card-body table-responsive">

            <asp:GridView ID="gvUsers"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover"
                EmptyDataText="No users found.">

                <Columns>
                    <asp:BoundField
                        DataField="UserId"
                        HeaderText="ID" />

                    <asp:BoundField
                        DataField="Username"
                        HeaderText="Username" />

                    <asp:BoundField
                        DataField="RoleName"
                        HeaderText="Role" />

                    <asp:BoundField
                        DataField="IsActive"
                        HeaderText="Active" />

                    <asp:BoundField
                        DataField="CreatedDate"
                        HeaderText="Created Date"
                        DataFormatString="{0:dd-MMM-yyyy}" />
                </Columns>

            </asp:GridView>

        </div>
    </div>

</div>

</asp:Content>
