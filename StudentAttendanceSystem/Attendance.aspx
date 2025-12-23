<%@ Page Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Attendance.aspx.cs"
    Inherits="StudentAttendanceSystem.Attendance" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <div class="card">

        <h3>Mark Attendance</h3>

        <asp:TextBox ID="txtName" runat="server" placeholder="Student Name" />

        <asp:RequiredFieldValidator
            ID="rfvName"
            runat="server"
            ControlToValidate="txtName"
            ErrorMessage="Student name is required"
            ForeColor="Red" />

        <br /><br />

        <asp:DropDownList ID="ddlStatus" runat="server">
            <asp:ListItem>Present</asp:ListItem>
            <asp:ListItem>Absent</asp:ListItem>
        </asp:DropDownList>

        <br /><br />

        <asp:Label ID="lblMsg" runat="server" CssClass="success-msg"></asp:Label>

        <br />

        <div class="btn-center">
            <asp:Button ID="btnSave"
                runat="server"
                Text="Save Attendance"
                CssClass="btn"
                OnClick="btnSave_Click" />
        </div>

    </div>

</asp:Content>
