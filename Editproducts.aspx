<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Editproducts.aspx.cs" Inherits="Addproducts" %>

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
    
        <span class="style3"><strong>Edit Products</strong></span><span class="style2"><br />
        </span>
        <asp:HyperLink ID="HyperLink4" runat="server" 
            NavigateUrl="~/Editbasicphones.aspx">Basic Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink5" runat="server" 
            NavigateUrl="~/Edithiendphones.aspx">Hiend Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink6" runat="server" 
            NavigateUrl="~/Editsamrtphones.aspx">Smart Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink7" runat="server" 
            NavigateUrl="~/Editsmartwatch.aspx">Smart Watches</asp:HyperLink>
&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink8" runat="server" 
            NavigateUrl="~/Editvideo.aspx">Vedios</asp:HyperLink>
&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink9" runat="server" NavigateUrl="~/EditTabs.aspx">Tabs</asp:HyperLink>
    
    </div>
    <p>
    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/AdminHomePage.aspx">Back</asp:HyperLink>
    </p>
    </form>
</body>
</html>
