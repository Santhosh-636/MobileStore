<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdminHomePage.aspx.cs" Inherits="AdminHomePage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            text-align: center;
        }
        .style2
        {
            font-size: x-large;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="style1">
    
        <span class="style2">AdminHomePage</span><br />
    
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Addproducts.aspx">Add Products</asp:HyperLink>
&nbsp;&nbsp;&nbsp;<asp:HyperLink ID="HyperLink4" runat="server" 
            NavigateUrl="~/Editproducts.aspx">Edit Products</asp:HyperLink>
        &nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink5" runat="server" 
            NavigateUrl="~/Deleteproducts.aspx">Delete Products</asp:HyperLink>
        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/ViewPayments.aspx">ViewPayments</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink3" runat="server" NavigateUrl="~/HomePage.aspx">Signout</asp:HyperLink>
    
    </div>
    </form>
    <p>
        &nbsp;</p>
</body>
</html>
