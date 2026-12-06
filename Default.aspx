
<%@ Page Title="Principal Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Default.aspx.cs"
    Inherits="SchoolManagementSystem._Default" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    /* Main Dashboard */

    .dashboard-container {
        padding: 25px;
        background: #f4f6ff;
        min-height: 85vh;
    }

    /* Welcome Banner */

    .welcome-banner {
        background: linear-gradient(120deg, #1e3a8a, #4f46e5, #7c3aed);
        padding: 32px;
        border-radius: 16px;
        color: white;
        margin-bottom: 28px;
        box-shadow: 0 8px 20px rgba(79,70,229,0.2);
        display: flex;
        justify-content: space-between;
        align-items: center;
        flex-wrap: wrap;
        gap: 15px;
    }

    .welcome-banner h2 {
        font-size: 27px;
        font-weight: 700;
        margin-bottom: 8px;
    }

    .welcome-banner p {
        margin: 0;
        color: #e0e7ff;
        font-size: 14px;
    }

    .welcome-icon {
        font-size: 65px;
    }

    /* Dashboard Cards */

    .dashboard-cards {
        display: grid;
        grid-template-columns: repeat(3, minmax(0, 1fr));
        gap: 20px;
        margin-bottom: 30px;
    }

    .dashboard-card {
        background: white;
        padding: 22px;
        border-radius: 13px;
        box-shadow: 0 4px 15px rgba(0,0,0,0.05);
        border-bottom: 4px solid #6366f1;
        transition: 0.3s;
    }

    .dashboard-card:hover {
        transform: translateY(-5px);
        box-shadow: 0 8px 20px rgba(0,0,0,0.1);
    }

    .dashboard-card.blue {
        border-bottom-color: #3b82f6;
    }

    .dashboard-card.purple {
        border-bottom-color: #8b5cf6;
    }

    .dashboard-card.green {
        border-bottom-color: #10b981;
    }

    .card-icon {
        font-size: 30px;
        margin-bottom: 12px;
    }

    .card-title {
        color: #64748b;
        font-size: 13px;
        font-weight: 600;
        margin-bottom: 8px;
    }

    .card-description {
        color: #334155;
        font-size: 17px;
        font-weight: 700;
    }

    /* Student Table Section */

    .student-panel {
        background: white;
        padding: 25px;
        border-radius: 15px;
        box-shadow: 0 4px 15px rgba(0,0,0,0.05);
    }

    .panel-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        flex-wrap: wrap;
        gap: 15px;
        margin-bottom: 22px;
    }

    .panel-header h3 {
        font-size: 21px;
        font-weight: 700;
        color: #1e293b;
        margin: 0;
    }

    .panel-header p {
        color: #94a3b8;
        font-size: 13px;
        margin: 5px 0 0;
    }

    /* Add Student Button */

    .btn-add-student {
        display: inline-block;
        background: linear-gradient(135deg, #4f46e5, #2563eb);
        color: white !important;
        padding: 11px 20px;
        border-radius: 8px;
        text-decoration: none !important;
        font-weight: 600;
        font-size: 13px;
        transition: 0.3s;
    }

    .btn-add-student:hover {
        background: #3730a3;
        transform: translateY(-2px);
    }

    /* Table Wrapper */

    .table-responsive-custom {
        width: 100%;
        overflow-x: auto;
        border-radius: 10px;
    }

    .student-grid {
        width: 100%;
        border-collapse: collapse;
        min-width: 750px;
        font-size: 13px;
    }

    .student-grid th {
        background: #eef2ff;
        color: #3730a3;
        padding: 15px 12px;
        text-align: left;
        font-weight: 700;
        border-bottom: 2px solid #c7d2fe;
        white-space: nowrap;
    }

    .student-grid td {
        padding: 14px 12px;
        color: #475569;
        border-bottom: 1px solid #e2e8f0;
        vertical-align: middle;
    }

    .student-grid tr:nth-child(even) {
        background: #f8faff;
    }

    .student-grid tr:hover td {
        background: #eef2ff;
    }

    /* Edit Button */

    .btn-edit {
        display: inline-block;
        background: #dbeafe;
        color: #1d4ed8 !important;
        padding: 7px 13px;
        border-radius: 6px;
        text-decoration: none !important;
        font-weight: 600;
        margin-right: 5px;
    }

    .btn-edit:hover {
        background: #2563eb;
        color: white !important;
    }

    /* Delete Button */

    .btn-delete {
        background: #fee2e2;
        color: #dc2626 !important;
        border: none;
        padding: 7px 13px;
        border-radius: 6px;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-delete:hover {
        background: #dc2626;
        color: white !important;
    }

    /* Error Message */

    .error-message {
        display: block;
        padding: 12px;
        margin-bottom: 15px;
        background: #fee2e2;
        color: #b91c1c;
        border-radius: 8px;
        font-size: 13px;
        font-weight: 600;
    }

    /* Empty Table */

    .empty-message {
        padding: 25px;
        text-align: center;
        color: #64748b;
        font-size: 14px;
    }

    /* Footer */

    .dashboard-footer {
        text-align: center;
        color: #94a3b8;
        font-size: 12px;
        padding: 20px 0 5px;
    }

    /* Responsive */

    @media(max-width: 768px) {

        .dashboard-container {
            padding: 15px;
        }

        .welcome-banner {
            padding: 23px;
        }

        .welcome-banner h2 {
            font-size: 22px;
        }

        .welcome-icon {
            font-size: 42px;
        }

        .dashboard-cards {
            grid-template-columns: 1fr;
            gap: 12px;
        }

        .student-panel {
            padding: 16px;
        }

        .panel-header {
            align-items: flex-start;
            flex-direction: column;
        }

    }

</style>


<main class="dashboard-container">

    <!-- Welcome Banner -->

    <div class="welcome-banner">

        <div>

            <h2>🎓 Welcome to Principal Dashboard</h2>

            <p>
                Manage students, admissions and academic records
                from one place.
            </p>

        </div>

        <div class="welcome-icon">
            🏫
        </div>

    </div>


    <!-- Dashboard Information Cards -->

    <div class="dashboard-cards">

        <div class="dashboard-card blue">

            <div class="card-icon">👨‍🎓</div>

            <div class="card-title">
                STUDENT MANAGEMENT
            </div>

            <div class="card-description">
                Manage Students
            </div>

        </div>


        <div class="dashboard-card purple">

            <div class="card-icon">📚</div>

            <div class="card-title">
                ACADEMIC MANAGEMENT
            </div>

            <div class="card-description">
                Classes & Divisions
            </div>

        </div>


        <div class="dashboard-card green">

            <div class="card-icon">📝</div>

            <div class="card-title">
                ADMISSION MANAGEMENT
            </div>

            <div class="card-description">
                New Admissions
            </div>

        </div>

    </div>


    <!-- Student Management Panel -->

    <div class="student-panel">

        <div class="panel-header">

            <div>

                <h3>👨‍🎓 Student Records</h3>

                <p>
                    View, manage, edit and delete student information.
                </p>

            </div>


            <asp:HyperLink
                ID="lnkAddStudent"
                runat="server"
                NavigateUrl="~/StudentAdd.aspx"
                CssClass="btn-add-student"
                Text="+ Add New Student">
            </asp:HyperLink>

        </div>


        <!-- Error Message -->

        <asp:Label
            ID="lblError"
            runat="server"
            CssClass="error-message">
        </asp:Label>


        <!-- Student Grid -->

        <div class="table-responsive-custom">

            <asp:GridView
                ID="gvStudents"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="student-grid"
                GridLines="None"
                CellPadding="0"
                Width="100%"
                EmptyDataText="No student records found. Add your first student!"
                EmptyDataRowStyle-CssClass="empty-message">

                <Columns>

                    <asp:BoundField
                        DataField="StudentId"
                        HeaderText="Student ID" />

                    <asp:BoundField
                        DataField="AdmissionNo"
                        HeaderText="Admission Number" />

                    <asp:BoundField
                        DataField="StudentName"
                        HeaderText="Student Name" />

                    <asp:BoundField
                        DataField="Class"
                        HeaderText="Class" />

                    <asp:BoundField
                        DataField="Division"
                        HeaderText="Division" />

                    <asp:BoundField
                        DataField="ContactNo"
                        HeaderText="Contact Number" />


                    <asp:TemplateField HeaderText="Actions">

                        <ItemTemplate>

                            <asp:HyperLink
                                ID="lnkEdit"
                                runat="server"
                                Text="✏ Edit"
                                CssClass="btn-edit"
                                NavigateUrl='<%# "~/StudentAdd.aspx?id=" + Eval("StudentId") %>'>
                            </asp:HyperLink>


                            <asp:LinkButton
                                ID="btnDelete"
                                runat="server"
                                Text="🗑 Delete"
                                CssClass="btn-delete"
                                CommandName="DeleteStudent"
                                CommandArgument='<%# Eval("StudentId") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this student?');"
                                OnClick="btnDelete_Click">
                            </asp:LinkButton>

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>


    <!-- Footer -->

    <div class="dashboard-footer">

        © 2026 School Management System | Principal Dashboard

    </div>

</main>

</asp:Content>
