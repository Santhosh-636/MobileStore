<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UserPage.aspx.cs" Inherits="UserPage" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
        }
        .style2
        {
            text-align: center;
        }
    </style>
</head>
<body style="font-weight: 700">
    <form id="form1" runat="server">
    <div class="style2">
    
        <strong>
    
        <asp:Label ID="Label1" runat="server" Text="Label" CssClass="style1"></asp:Label>
        <br class="style1" />
        <br class="style1" />
    
        <asp:HyperLink ID="HyperLink4" runat="server" NavigateUrl="~/Uchangepwd.aspx">Changepassword</asp:HyperLink>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        </strong>
    
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Showmycart.aspx" 
            CssClass="style1">Show Mycart</asp:HyperLink>
        <span class="style1"><strong>&nbsp;&nbsp;&nbsp;&nbsp;
        </strong></span><strong>
        <asp:HyperLink ID="HyperLink2" runat="server" NavigateUrl="~/HomePage.aspx" 
            CssClass="style1">Signout</asp:HyperLink>
        </strong><span class="style1"><strong>&nbsp;&nbsp;</strong></span>&nbsp;&nbsp;
        <asp:HyperLink ID="HyperLink3" runat="server" 
            NavigateUrl="~/ShoppingHistory.aspx">Shoping History</asp:HyperLink>
            
    </div>
    </form>
</body>
</html>
