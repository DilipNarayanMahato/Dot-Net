<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SessionPage1.aspx.cs" Inherits="session.SessionPage1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Session Page 1</title>
</head>
<body>
    <form id="form1" runat="server">
        Name: <asp:TextBox ID="txtName" runat="server" /><br />
        Age: <asp:TextBox ID="txtAge" runat="server" /><br />
        <asp:Button ID="btnNext" runat="server" Text="Go to Page 2" OnClick="btnNext_Click" />
    </form>
</body>
</html>
