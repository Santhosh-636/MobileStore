<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Deleteproducts.aspx.cs" Inherits="Addproducts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

        .style2
        {
            font-size: x-large;
        }
        .style3
        {
            font-size: xx-large;
        }
        .style4
        {
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
    <div class="style4">
    
        <span class="style3"><strong>Delete Products</strong></span><span class="style2"><br />
        </span>
        <asp:HyperLink ID="HyperLink4" runat="server" 
            NavigateUrl="~/DeleteBasicphones.aspx">Basic Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink5" runat="server" 
            NavigateUrl="~/DeleteHiendphones.aspx">Hiend Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink6" runat="server" 
            NavigateUrl="~/Deletesmartwatchest.aspx">Smart Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink7" runat="server" 
            NavigateUrl="~/Deletesmartwatchest.aspx">Smart Watches</asp:HyperLink>
&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink8" runat="server" 
            NavigateUrl="~/Deletevedios.aspx">Vedios</asp:HyperLink>
&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink9" runat="server" NavigateUrl="~/DeleteTabs.aspx">Tabs</asp:HyperLink>
    
    </div>
    <p>
    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/AdminHomePage.aspx">Back</asp:HyperLink>
    </p>
    </form>
</body>
</html>
