<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Page2.aspx.cs" Inherits="Page2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div style="text-align: center">
    
        Page2<br />
        <table class="style1">
            <tr>
                <td>
                    <asp:Image ID="Image1" runat="server" Height="93px" 
                        ImageUrl="~/images/ISKCON Bangalore.JPG" Width="182px" />
                    <br />
                    <asp:LinkButton ID="LinkButton1" runat="server" onclick="LinkButton1_Click">Buy This</asp:LinkButton>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="Label1" runat="server" Text="Price=Rs.100"></asp:Label>
                </td>
                <td>
                    <asp:Image ID="Image2" runat="server" Height="127px" 
                        ImageUrl="~/images/Jellyfish.jpg" Width="173px" />
                    <br />
                    <asp:LinkButton ID="LinkButton2" runat="server" onclick="LinkButton2_Click">Buy This</asp:LinkButton>
&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="Label2" runat="server" Text="Price=Rs.200"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Image ID="Image3" runat="server" Height="127px" 
                        ImageUrl="~/images/kanada-rajyotsava.jpg" Width="194px" />
                    <br />
                    <asp:LinkButton ID="LinkButton3" runat="server" onclick="LinkButton3_Click">Buy This</asp:LinkButton>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="Label3" runat="server" Text="Price=Rs.300"></asp:Label>
                </td>
                <td>
                    <asp:Image ID="Image4" runat="server" Height="117px" 
                        ImageUrl="~/images/Penguins.jpg" Width="174px" />
                    <br />
                    <asp:LinkButton ID="LinkButton4" runat="server" onclick="LinkButton4_Click">Buy This</asp:LinkButton>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="Label4" runat="server" Text="Price=Rs.400"></asp:Label>
                </td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
