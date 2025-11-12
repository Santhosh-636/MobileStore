<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DeleteItem.aspx.cs" Inherits="DeleteItem" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">



        .style9
        {
            text-align: center;
        }
        .style8
        {
            font-size: xx-large;
        }
        
        .style1
        {
            width: 100%;
        }
        .style7
        {
            width: 137px;
        }
        </style>
</head>
<body>
    <form id="form2" runat="server">
    <div>
        <div class="style9">
            <br />
            <span class="style8"><strong>Delete Items</strong></span><br />
            <br />
        </div>
        <table class="style1">
            <tr>
                <td class="style7">
                    <asp:Label ID="Label16" runat="server" Text="Pid"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="Label17" runat="server" Text="Label"></asp:Label>
                </td>
                <td>
                    <asp:Button ID="Button3" runat="server" onclick="Button3_Click" Text="Search" />
                </td>
            </tr>
            <tr>
                <td class="style7">
                    <asp:Label ID="Label2" runat="server" Text="Description"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtdt0" runat="server"></asp:TextBox>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style7">
                    <asp:Label ID="Label3" runat="server" Text="Rate"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtdt" runat="server"></asp:TextBox>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style7">
                    <asp:Label ID="Label4" runat="server" Text="Pic"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style7">
                    <asp:LinkButton ID="LinkButton1" runat="server" onclick="LinkButton1_Click">DeleteThis Item</asp:LinkButton>
                </td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;&nbsp;
                    <asp:Label ID="Label18" runat="server"></asp:Label>
                    &nbsp;&nbsp;
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Showmycart.aspx">Back</asp:HyperLink>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
