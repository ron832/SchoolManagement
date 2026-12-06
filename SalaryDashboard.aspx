
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="SalaryDashboard.aspx.cs"
    Inherits="SchoolManagementSystem.SalaryDashboard"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container-fluid mt-4">

        <h2 class="mb-4">Salary Management Dashboard</h2>

        <!-- Filters -->
        <div class="row mb-4">

            <div class="col-md-3">
                <label>Month</label>
                <asp:DropDownList ID="ddlMonth" runat="server"
                    CssClass="form-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="FilterChanged">
                </asp:DropDownList>
            </div>

            <div class="col-md-3">
                <label>Year</label>
                <asp:DropDownList ID="ddlYear" runat="server"
                    CssClass="form-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="FilterChanged">
                </asp:DropDownList>
            </div>

            <div class="col-md-4">
                <label>Search Employee</label>
                <asp:TextBox ID="txtSearch" runat="server"
                    CssClass="form-control"
                    placeholder="Enter employee name">
                </asp:TextBox>
            </div>

            <div class="col-md-2 mt-4">
                <asp:Button ID="btnSearch" runat="server"
                    Text="Search"
                    CssClass="btn btn-primary w-100"
                    OnClick="btnSearch_Click" />
            </div>

        </div>

        <!-- Dashboard Cards -->
        <div class="row mb-4">

            <div class="col-md-3 mb-3">
                <div class="card bg-primary text-white">
                    <div class="card-body">
                        <h6>Total Employees</h6>
                        <h3>
                            <asp:Label ID="lblTotalEmployees"
                                runat="server" Text="0" />
                        </h3>
                    </div>
                </div>
            </div>

            <div class="col-md-3 mb-3">
                <div class="card bg-info text-white">
                    <div class="card-body">
                        <h6>Total Salary</h6>
                        <h3>
                            <asp:Label ID="lblTotalSalary"
                                runat="server" Text="₹0" />
                        </h3>
                    </div>
                </div>
            </div>

            <div class="col-md-3 mb-3">
                <div class="card bg-success text-white">
                    <div class="card-body">
                        <h6>Paid Salary</h6>
                        <h3>
                            <asp:Label ID="lblPaidSalary"
                                runat="server" Text="₹0" />
                        </h3>
                    </div>
                </div>
            </div>

            <div class="col-md-3 mb-3">
                <div class="card bg-danger text-white">
                    <div class="card-body">
                        <h6>Pending Salary</h6>
                        <h3>
                            <asp:Label ID="lblPendingSalary"
                                runat="server" Text="₹0" />
                        </h3>
                    </div>
                </div>
            </div>

        </div>

        <!-- Message -->
        <asp:Label ID="lblMessage" runat="server"
            CssClass="d-block mb-3">
        </asp:Label>

        <!-- Salary Grid -->
        <div class="card">

            <div class="card-header">
                <h5 class="mb-0">Employee Salary Details</h5>
            </div>

            <div class="card-body table-responsive">

                <asp:GridView ID="gvSalary" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="StaffId"
                    CssClass="table table-bordered table-hover"
                    EmptyDataText="No employee records found."
                    OnRowCommand="gvSalary_RowCommand">

                    <Columns>

                        <asp:BoundField
                            DataField="StaffId"
                            HeaderText="Staff ID" />

                        <asp:BoundField
                            DataField="StaffName"
                            HeaderText="Employee Name" />

                        <asp:BoundField
                            DataField="Designation"
                            HeaderText="Designation" />

                        <asp:BoundField
                            DataField="BasicSalary"
                            HeaderText="Monthly Salary"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField
                            DataField="PaidAmount"
                            HeaderText="Paid Amount"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField
                            DataField="PendingAmount"
                            HeaderText="Pending Amount"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField
                            DataField="PaymentStatus"
                            HeaderText="Status" />

                        <asp:BoundField
                            DataField="LastPaymentDate"
                            HeaderText="Last Payment"
                            DataFormatString="{0:dd-MMM-yyyy}"
                            NullDisplayText="Not Paid" />

                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>

                                <asp:Button ID="btnPay" runat="server"
                                    Text="Pay Salary"
                                    CssClass="btn btn-success btn-sm"
                                    CommandName="PaySalary"
                                    CommandArgument='<%# Eval("StaffId") %>'
                                    OnClientClick="return confirm('Confirm salary payment?');"
                                    Visible='<%# Convert.ToDecimal(Eval("PendingAmount")) > 0 %>' />

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>
        </div>

    </div>

</asp:Content>
