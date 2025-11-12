<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Addproducts.aspx.cs" Inherits="Addproducts" %>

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
<body style="font-weight: 700">
    <form id="form2" runat="server">
    <div class="style1">
    
        <span class="style2">Add Products<br />
        <br />
        </span>
        <asp:HyperLink ID="HyperLink4" runat="server" 
            NavigateUrl="~/Addbasicphones.aspx">Basic Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink5" runat="server" 
            NavigateUrl="~/Addhiendphones.aspx">Hiend Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink6" runat="server" 
            NavigateUrl="~/Addsamrtphones.aspx">Smart Phones</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink7" runat="server" 
            NavigateUrl="~/Addsmartwatch.aspx">Smart Watches</asp:HyperLink>
&nbsp;&nbsp;&nbsp;
        &nbsp;&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink9" runat="server" NavigateUrl="~/AddTabs.aspx">Tabs</asp:HyperLink>
    
    &nbsp;&nbsp;
    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/AdminHomePage.aspx">Back</asp:HyperLink>
    
    </div>
    <p>
        &nbsp;</p>
    </form>
</body>
</html>
