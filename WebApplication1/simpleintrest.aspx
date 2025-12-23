<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="simpleintrest.aspx.cs" Inherits="InterestWebApp.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>simple and compound Interest </title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Simple & Compound Interest Calculator</h2>

            <label>Principal:</label><br />
            <asp:TextBox ID="txtPrincipal" runat="server"></asp:TextBox><br /><br />

            <label>Rate (%):</label><br />
            <asp:TextBox ID="txtRate" runat="server"></asp:TextBox><br /><br />

            <label>Time (in years):</label><br />
            <asp:TextBox ID="txtTime" runat="server"></asp:TextBox><br /><br />

            <asp:Button ID="tnCalculate1" runat="server" Text="Calculate" OnClick="btnCalculate1_Click" /><br /><br />

            <asp:Label ID="lblSimpleInterest" runat="server" Text=""></asp:Label><br />
            <asp:Label ID="lblCompoundInterest" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
