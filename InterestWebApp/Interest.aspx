<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Interest.aspx.cs"
    Inherits="InterestWebApp.Interest" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Simple and Compound Interest</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <h2>Simple & Compound Interest Calculator</h2>

            <label>Principal:</label><br />
            <asp:TextBox ID="txtPrincipal" runat="server"></asp:TextBox>
            <br /><br />

            <label>Rate (%):</label><br />
            <asp:TextBox ID="txtRate" runat="server"></asp:TextBox>
            <br /><br />

            <label>Time (in years):</label><br />
            <asp:TextBox ID="txtTime" runat="server"></asp:TextBox>
            <br /><br />

            <asp:Button ID="btnCalculate"
                runat="server"
                Text="Calculate"
                OnClick="btnCalculate_Click" />
            <br /><br />

            <asp:Label ID="lblSimpleInterest" runat="server"></asp:Label>
            <br />
            <asp:Label ID="lblCompoundInterest" runat="server"></asp:Label>

        </div>
    </form>
</body>
</html>
