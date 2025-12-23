<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication.LabelButtonDemo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Label and Button Demo</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblMessage" runat="server" Text="Click the button to change this text"></asp:Label>
            <br />
            <asp:Button ID="btnChangeText" runat="server" Text="Change Text" OnClick="btnChangeText_Click" />
        </div>
    </form>
</body>
</html>