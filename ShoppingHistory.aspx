<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ShoppingHistory.aspx.cs" Inherits="ShoppingHistory" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">

        .style2
        {
            text-align: center;
        }
        .style1
        {
            font-size: xx-large;
        }
        .style3
        {
            font-size: xx-large;
        }
        </style>
</head>
<body>
    <form id="form2" runat="server">
    <div>
        <div class="style2">
            <br />
            <span class="style1"><strong><span class="style3">Mobile Shopping</span><br />
            Shopping History</strong></span><br />
            <br />
        </div>
        <asp:GridView ID="GridView1" runat="server">
        </asp:GridView>
        <br />
                    <asp:HyperLink ID="HyperLink3" runat="server" 
            NavigateUrl="~/UserPage.aspx">Back</asp:HyperLink>
    </div>
    </form>
</body>
</html>
