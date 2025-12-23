<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FormValidation.aspx.cs" Inherits="FormValidation" %>
<html><body>
<form id="form1" runat="server">
    Name: <asp:TextBox ID="txtName" runat="server" />
    <asp:RequiredFieldValidator ControlToValidate="txtName" ErrorMessage="Name required" ForeColor="Red" runat="server" /><br/>

    Email: <asp:TextBox ID="txtEmail" runat="server" />
    <asp:RequiredFieldValidator ControlToValidate="txtEmail" ErrorMessage="Email required" ForeColor="Red" runat="server" />
    <asp:RegularExpressionValidator ControlToValidate="txtEmail" ValidationExpression="\w+@\w+\.\w+" ErrorMessage="Invalid Email" ForeColor="Red" runat="server" /><br/>

    <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" /><br/>
    <asp:Label ID="lblOutput" runat="server" ForeColor="Green" />
</form>
</body></html>
 