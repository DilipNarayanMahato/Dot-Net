<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="WebApplication1.WebForm3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dropdown List</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DropDownList ID="ddlCountry" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">
    <asp:ListItem Text="Select Country" Value="" />
    <asp:ListItem Text="Nepal" Value="Nepal" />
    <asp:ListItem Text="India" Value="India" />
    <asp:ListItem Text="USA" Value="USA" />
</asp:DropDownList>
<br />
<asp:Label ID="lblCountry" runat="server" />

        </div>
    </form>
</body>
</html>
