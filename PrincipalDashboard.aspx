
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="PrincipalDashboard.aspx.cs"
    Inherits="SchoolManagementSystem.PrincipalDashboard"
    MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container-fluid mt-4">

        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h2>Principal Dashboard</h2>
                <p class="text-muted">School overview and management summary</p>
            </div>
            <asp:Label ID="lblDate" runat="server"
                CssClass="text-muted" />
        </div>

        <!-- Summary Cards -->
        <div class="row">

            <div class="col-md-4 col-lg-2 mb-3">
                <div class="card bg-primary text-white h-100">
                    <div class="card-body">
                        <h6>Total Students</h6>
                        <h3><asp:Label ID="lblTotalStudents" runat="server" Text="0" /></h3>
                    </div>
                </div>
            </div>

            <div class="col-md-4 col-lg-2 mb-3">
                <div class="card bg-info text-white h-100">
                    <div class="card-body">
                        <h6>Total Staff</h6>
                        <h3><asp:Label ID="lblTotalStaff" runat="server" Text="0" /></h3>
                    </div>
                </div>
            </div>

            <div class="col-md-4 col-lg-2 mb-3">
                <div class="card bg-success text-white h-100">
                    <div class="card-body">
                        <h6>Fees Collected</h6>
                        <h4><asp:Label ID="lblFeesCollected" runat="server" Text="₹0" /></h4>
                    </div>
                </div>
            </div>

            <div class="col-md-4 col-lg-2 mb-3">
                <div class="card bg-danger text-white h-100">
                    <div class="card-body">
                        <h6>Pending Fees</h6>
                        <h4><asp:Label ID="lblPendingFees" runat="server" Text="₹0" /></h4>
                    </div>
                </div>
            </div>

            <div class="col-md-4 col-lg-2 mb-3">
                <div class="card bg-secondary text-white h-100">
                    <div class="card-body">
                        <h6>Salary Paid</h6>
                        <h4><asp:Label ID="lblSalaryPaid" runat="server" Text="₹0" /></h4>
                    </div>
                </div>
            </div>

            <div class="col-md-4 col-lg-2 mb-3">
                <div class="card bg-warning text-dark h-100">
                    <div class="card-body">
                        <h6>Salary Pending</h6>
                        <h4><asp:Label ID="lblSalaryPending" runat="server" Text="₹0" /></h4>
                    </div>
                </div>
            </div>

        </div>

        <asp:Label ID="lblMessage" runat="server"
            CssClass="d-block mb-3 text-danger" />

        <!-- Charts -->
        <div class="row mb-4">

            <div class="col-md-6 mb-3">
                <div class="card h-100">
                    <div class="card-header">
                        <h5 class="mb-0">Monthly Fee Collection</h5>
                    </div>
                    <div class="card-body">
                        <canvas id="feeChart"></canvas>
                    </div>
                </div>
            </div>

            <div class="col-md-6 mb-3">
                <div class="card h-100">
                    <div class="card-header">
                        <h5 class="mb-0">Monthly Salary Expenditure</h5>
                    </div>
                    <div class="card-body">
                        <canvas id="salaryChart"></canvas>
                    </div>
                </div>
            </div>

        </div>

        <!-- Recent Fee Payments -->
        <div class="card mb-4">
            <div class="card-header">
                <h5 class="mb-0">Recent Fee Payments</h5>
            </div>

            <div class="card-body table-responsive">

                <asp:GridView ID="gvRecentPayments" runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-bordered table-hover"
                    EmptyDataText="No recent fee payments found.">

                    <Columns>
                        <asp:BoundField DataField="ReceiptNumber"
                            HeaderText="Receipt No." />

                        <asp:BoundField DataField="AdmissionNo"
                            HeaderText="Admission No." />

                        <asp:BoundField DataField="StudentName"
                            HeaderText="Student Name" />

                        <asp:BoundField DataField="Amount"
                            HeaderText="Amount"
                            DataFormatString="{0:N2}" />

                        <asp:BoundField DataField="PaymentMode"
                            HeaderText="Payment Mode" />

                        <asp:BoundField DataField="PaymentDate"
                            HeaderText="Payment Date"
                            DataFormatString="{0:dd-MMM-yyyy}" />
                    </Columns>

                </asp:GridView>

            </div>
        </div>

        <!-- Quick Navigation -->
        <div class="card mb-4">
            <div class="card-header">
                <h5 class="mb-0">Quick Management Links</h5>
            </div>

            <div class="card-body">
                <div class="row">

                    <div class="col-md-3 mb-2">
                        <asp:HyperLink ID="lnkStudents" runat="server"
                            NavigateUrl="~/Default.aspx"
                            CssClass="btn btn-outline-primary w-100">
                            Manage Students
                        </asp:HyperLink>
                    </div>

                    <div class="col-md-3 mb-2">
                        <asp:HyperLink ID="lnkStaff" runat="server"
                            NavigateUrl="~/Staff.aspx"
                            CssClass="btn btn-outline-primary w-100">
                            Manage Staff
                        </asp:HyperLink>
                    </div>

                    <div class="col-md-3 mb-2">
                        <asp:HyperLink ID="lnkFees" runat="server"
                            NavigateUrl="~/FeesDashboard.aspx"
                            CssClass="btn btn-outline-success w-100">
                            Fee Management
                        </asp:HyperLink>
                    </div>

                    <div class="col-md-3 mb-2">
                        <asp:HyperLink ID="lnkSalary" runat="server"
                            NavigateUrl="~/SalaryDashboard.aspx"
                            CssClass="btn btn-outline-success w-100">
                            Salary Management
                        </asp:HyperLink>
                    </div>

                </div>
            </div>
        </div>

    </div>

    <!-- Chart.js -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

    <script type="text/javascript">

        function loadPrincipalCharts() {

            var feeLabels = <%= FeeChartLabelsJson %>;
            var feeValues = <%= FeeChartValuesJson %>;

            var salaryLabels = <%= SalaryChartLabelsJson %>;
            var salaryValues = <%= SalaryChartValuesJson %>;

            var feeCanvas = document.getElementById('feeChart');

            if (feeCanvas) {
                new Chart(feeCanvas, {
                    type: 'bar',
                    data: {
                        labels: feeLabels,
                        datasets: [{
                            label: 'Fees Collected',
                            data: feeValues,
                            borderWidth: 1
                        }]
                    },
                    options: {
                        responsive: true,
                        scales: {
                            y: { beginAtZero: true }
                        }
                    }
                });
            }

            var salaryCanvas = document.getElementById('salaryChart');

            if (salaryCanvas) {
                new Chart(salaryCanvas, {
                    type: 'line',
                    data: {
                        labels: salaryLabels,
                        datasets: [{
                            label: 'Salary Paid',
                            data: salaryValues,
                            tension: 0.3,
                            borderWidth: 2
                        }]
                    },
                    options: {
                        responsive: true,
                        scales: {
                            y: { beginAtZero: true }
                        }
                    }
                });
            }
        }

        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', loadPrincipalCharts);
        } else {
            loadPrincipalCharts();
        }

    </script>

</asp:Content>
