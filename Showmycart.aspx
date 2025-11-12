<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Showmycart.aspx.cs" Inherits="Showmycart" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

    .style1
        {
            font-size: x-large;
            text-align: center;
        }
        .style2
        {
            font-size: xx-large;
        }
        .style3
        {
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form2" runat="server">
    <div class="style1">
        <div class="style3">
        <span class="style2"><strong>Mobile Sgopping<br />
            Show</strong></span><strong><span class="style2"> 
        Mycart<br />
        </span></strong>
        <br />
        </div>
        <asp:GridView ID="GridView1" runat="server" style="font-size: medium">
        </asp:GridView>
        <br />
        <br />
        &nbsp;&nbsp;&nbsp;<asp:LinkButton ID="LinkButton1" runat="server" 
            onclick="LinkButton1_Click">Clear mycart</asp:LinkButton>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="Label2" runat="server" Text="Total Items"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="Label3" runat="server" Text="Total Amount"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:HyperLink ID="HyperLink3" 
            runat="server" NavigateUrl="~/Deletecarttemp.aspx">Delete Cart Item</asp:HyperLink>
        &nbsp;&nbsp;
        <asp:LinkButton ID="LinkButton2" runat="server" onclick="LinkButton2_Click">Pay</asp:LinkButton>
        <br />
        <br />
        <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/UserPage.aspx" 
            style="font-size: medium">Back</asp:HyperLink>
    </div>
    </form>
</body>
</html>
