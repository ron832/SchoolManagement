
<%@ Page Title="Student Registration"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="StudentAdd.aspx.cs"
    Inherits="SchoolManagementSystem.StudentAdd" %>

<asp:Content ID="BodyContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    .registration-container {
        max-width: 1000px;
        margin: 30px auto;
        padding: 20px;
        background: #f4f6ff;
        border-radius: 15px;
    }

    .registration-header {
        background: linear-gradient(120deg,#1e3a8a,#4f46e5,#7c3aed);
        color: white;
        padding: 30px;
        border-radius: 15px 15px 0 0;
    }

    .registration-header h2 {
        font-weight: 700;
        margin: 0;
        font-size: 27px;
    }

    .registration-header p {
        color: #e0e7ff;
        margin: 8px 0 0;
    }

    .registration-card {
        background: white;
        padding: 30px;
        border-radius: 0 0 15px 15px;
        box-shadow: 0 5px 20px rgba(0,0,0,.06);
    }

    .form-section {
        padding: 22px;
        border: 1px solid #e2e8f0;
        border-left: 5px solid #6366f1;
        border-radius: 10px;
        margin-bottom: 25px;
    }

    .section-title {
        color: #3730a3;
        font-size: 18px;
        font-weight: 700;
        padding-bottom: 12px;
        border-bottom: 1px solid #e2e8f0;
        margin-bottom: 20px;
    }

    .form-grid {
        display: grid;
        grid-template-columns: repeat(2,minmax(0,1fr));
        gap: 20px;
    }

    .form-group {
        display: flex;
        flex-direction: column;
    }

    .full-width {
        grid-column: 1 / -1;
    }

    .form-group label {
        font-weight: 600;
        color: #334155;
        margin-bottom: 8px;
        font-size: 14px;
    }

    .form-control {
        width: 100%;
        padding: 12px;
        border: 1px solid #cbd5e1;
        border-radius: 8px;
        background: #f8fafc;
        font-size: 14px;
        outline: none;
        box-sizing: border-box;
    }

    .form-control:focus {
        border-color: #6366f1;
        background: white;
        box-shadow: 0 0 0 3px rgba(99,102,241,.12);
    }

    textarea.form-control {
        min-height: 100px;
        resize: vertical;
    }

    .button-container {
        display: flex;
        justify-content: flex-end;
        gap: 12px;
        margin-top: 25px;
    }

    .btn-save {
        background: linear-gradient(135deg,#4f46e5,#2563eb);
        color: white;
        border: none;
        padding: 13px 28px;
        border-radius: 8px;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-save:hover {
        background: #3730a3;
    }

    .btn-reset {
        background: #64748b;
        color: white;
        border: none;
        padding: 13px 28px;
        border-radius: 8px;
        font-weight: 600;
        cursor: pointer;
    }

    .message {
        display: block;
        margin-bottom: 15px;
        font-weight: 600;
    }

    @media(max-width:650px) {

        .registration-container {
            padding: 10px;
            margin: 15px auto;
        }

        .registration-card {
            padding: 15px;
        }

        .form-grid {
            grid-template-columns: 1fr;
        }

        .button-container {
            flex-direction: column;
        }

        .button-container input {
            width: 100%;
        }
    }

</style>


<div class="registration-container">

    <!-- Registration Header -->

    <div class="registration-header">

        <h2>🎓 Student Registration</h2>

        <p>School Management System | Add New Student</p>

    </div>


    <div class="registration-card">

        <asp:Label ID="lblMessage"
            runat="server"
            CssClass="message">
        </asp:Label>


        <!-- Student Information -->

        <div class="form-section">

            <h3 class="section-title">
                👨‍🎓 Student Information
            </h3>

            <div class="form-grid">

                <div class="form-group">

                    <label>Admission Number</label>

                    <asp:TextBox ID="txtAdmissionNo"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter admission number">
                    </asp:TextBox>

                </div>

                <div class="form-group">

                    <label>Student Name</label>

                    <asp:TextBox ID="txtStudentName"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter student name">
                    </asp:TextBox>

                </div>

                <div class="form-group">

                    <label>Class</label>

                    <asp:DropDownList ID="ddlClass"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem Text="Select Class" Value="" />
                        <asp:ListItem Text="Class 1" Value="1" />
                        <asp:ListItem Text="Class 2" Value="2" />
                        <asp:ListItem Text="Class 3" Value="3" />
                        <asp:ListItem Text="Class 4" Value="4" />
                        <asp:ListItem Text="Class 5" Value="5" />
                        <asp:ListItem Text="Class 6" Value="6" />
                        <asp:ListItem Text="Class 7" Value="7" />
                        <asp:ListItem Text="Class 8" Value="8" />
                        <asp:ListItem Text="Class 9" Value="9" />
                        <asp:ListItem Text="Class 10" Value="10" />

                    </asp:DropDownList>

                </div>

                <div class="form-group">

                    <label>Division</label>

                    <asp:DropDownList ID="ddlDivision"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem Text="Select Division" Value="" />
                        <asp:ListItem Text="Division A" Value="A" />
                        <asp:ListItem Text="Division B" Value="B" />
                        <asp:ListItem Text="Division C" Value="C" />

                    </asp:DropDownList>

                </div>

                <div class="form-group">

                    <label>Date Of Birth</label>

                    <asp:TextBox ID="txtDOB"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control">
                    </asp:TextBox>

                </div>

            </div>

        </div>


        <!-- Parent Information -->

        <div class="form-section">

            <h3 class="section-title">
                👨‍👩‍👦 Parent / Guardian Information
            </h3>

            <div class="form-grid">

                <div class="form-group">

                    <label>Parent Name</label>

                    <asp:TextBox ID="txtParentName"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter parent name">
                    </asp:TextBox>

                </div>

                <div class="form-group">

                    <label>Contact Number</label>

                    <asp:TextBox ID="txtContactNo"
                        runat="server"
                        MaxLength="15"
                        CssClass="form-control"
                        placeholder="Enter contact number">
                    </asp:TextBox>

                </div>

            </div>

        </div>


        <!-- Address Information -->

        <div class="form-section">

            <h3 class="section-title">
                📍 Address Information
            </h3>

            <div class="form-grid">

                <div class="form-group full-width">

                    <label>Residential Address</label>

                    <asp:TextBox ID="txtAddress"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="4"
                        CssClass="form-control"
                        placeholder="Enter complete address">
                    </asp:TextBox>

                </div>

            </div>

        </div>


        <!-- Buttons -->

        <div class="button-container">

            <asp:Button ID="btnReset"
                runat="server"
                Text="↺ Reset"
                CssClass="btn-reset"
                CausesValidation="false"
                OnClientClick="this.form.reset(); return false;" />

            <asp:Button ID="btnSave"
                runat="server"
                Text="✓ Save Student"
                CssClass="btn-save"
                OnClick="btnSave_Click" />

        </div>

    </div>

</div>

</asp:Content>
