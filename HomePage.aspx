<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HomePage.aspx.cs" Inherits="HomePage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
            font-weight: 700;
        }
        .style2
        {
            width: 308px;
        }
    </style>
</head>
<body>
    <p style="text-align: center">
        <br />
        <strong>Online Shopping</strong></p>
    <form id="form1" runat="server">
    <div style="text-align: center; font-weight: 700;">
    
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/SignUpPage.aspx">SignUp</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/SignIn.aspx">SignIn</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/AboutUs.aspx">AboutUs</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink4" runat="server" NavigateUrl="~/ContactUs.aspx">ContactUs</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink5" runat="server" NavigateUrl="~/FAQ.aspx">FAQ</asp:HyperLink>
    
    </div>
    <table class="style1">
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink6" runat="server" NavigateUrl="~/Hiendphones.aspx">Hiend Phones</asp:HyperLink>
            </td>
            <td rowspan="9">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink7" runat="server" NavigateUrl="~/Smartphones.aspx">Smart Phones</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink8" runat="server" 
                    NavigateUrl="~/Smartwatches.aspx">Smart Watches</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink9" runat="server" 
                    NavigateUrl="~/Tabs.aspx"> Tabs</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style2">
                <asp:HyperLink ID="HyperLink11" runat="server" 
                    NavigateUrl="~/Basicphones.aspx"> Basic Phones</asp:HyperLink>
            </td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
        </tr>
    </table>
    </form>
</body>
</html>
